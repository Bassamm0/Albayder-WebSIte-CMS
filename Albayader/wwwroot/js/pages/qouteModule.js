// quote.js (Refactored with ES6 syntax)

;

$(document).ready(() => {
    const jtoken = $('#utoken').val();
    const APIURL = $('#APIURI').val();
    const uploadurl = $('#UPLOADURL').val();
    const userRole = $('#role').val();
    const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;
    let obj = null;

    $('#startDate, #endDate').datetimepicker({ format: 'DD-MM-yyyy' });
    $('.select2').select2();

    const toTimeZone = (DateTime) => {
        const format = 'DD-MM-YYYY hh:mm:ss a';
        return moment.utc(DateTime, format).tz(timezone).format(format);
    };

    const table = $("#DrasftTbl").DataTable({
        responsive: true,
        lengthChange: false,
        autoWidth: false,
        ordering: false,
        buttons: ["copy", "csv", "excel", "pdf", "print"]
    });
    table.buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');

    $(document).on("change", "#ddBranch", (e) => {
        const selectedText = $(e.currentTarget).find("option:selected").text();
        const val = $(e.currentTarget).val();
        filterColumn(selectedText, val, 2);
    });

    const filterColumn = (text, val, column) => {
        $('#DrasftTbl').DataTable().column(column).search(val ? text : '').draw();
    };

    const populate = (text, val, controlId) => {
        $(controlId).append(`<option value="${val}">${text}</option>`);
    };

    const getBranches = () => {
        $("#ddBranch").html('');
        $.ajax({
            type: "GET",
            url: `${APIURL}branch/all`,
            contentType: "application/json; charset=utf-8",
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${jtoken}`,
            },
            success: (data) => {
                const arrUpdates = typeof data === 'string' ? JSON.parse(data) : data;
                $('#ddBranch').append(`<option value="">${window.i18n?._ALL_Branches}</option>`);
                arrUpdates.forEach(({ branchName, branchId }) => {
                    populate($.trim(branchName), branchId, '#ddBranch');
                });
            },
            error: () => {
                $('#ddBranch').append('<option value="">Data Not Loaded  ...</option>');
                console.error('Error in Operation');
            }
        });
    };

    const loadTable = (url, sendData = {}, method = 'GET') => {
        $.ajax({
            type: method,
            url,
            contentType: "application/json; charset=utf-8",
            data: method === 'POST' ? JSON.stringify(sendData) : {},
            async: false,
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${jtoken}`,
            },
            success: (data) => {
                table.clear().draw();
                data.forEach(item => {
                    let dataload = `
            <td><div class="dropdown">
              <button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton1" data-bs-toggle="dropdown" aria-expanded="false">${window.i18n?._Action}</button>
              <ul class="dropdown-menu" aria-labelledby="dropdownMenuButton1">
                ${item.serviceQuoteFile ? `<li class="ViewPDF" serviceQuoteId="${item.serviceQuoteId}"><a class="dropdown-item" target="_blank" href="${uploadurl}${item.serviceQuoteFile}">${window.i18n?._View_PDF}</a></li>` : ''}
                ${userRole !== 'Client Manager' ? `
                  <li class="ViewQ" serviceQuoteId="${item.serviceQuoteId}"><a class="dropdown-item" href="#" data-toggle="modal" data-target="#modal-view">${window.i18n?._View}</a></li>
                  <li class="EditQ" serviceQuoteId="${item.serviceQuoteId}"><a class="dropdown-item" href="ManageQuote?Smode=Edit&qid=${item.serviceQuoteId}">${window.i18n?._Edit}</a></li>
                  <li class="DeleteQ" serviceQuoteId="${item.serviceQuoteId}"><a class="dropdown-item DeleteLinkQ" href="#" data-toggle="modal" data-target="#modal-delete">${window.i18n?._Delete}</a></li>` : ''}
              </ul>
            </div></td>`;

                    table.row.add([
                        item.referenceId,
                        item.quotationStatus,
                        item.branchName,
                        item.companyName,
                        toTimeZone(moment(moment(item.serviceQuoteDate, 'MM/DD/YYYY hh:mm:ss a')).format('DD-MM-YYYY hh:mm:ss a')),
                        dataload
                    ]).draw();
                });
            },
            error: (jqXhr) => {
                if (jqXhr.status === 401) {
                    window.location.href = 'Index';
                    alert('Your login session expired, Please login again.');
                } else {
                    alert('Error: something went wrong, please try again later.');
                }
            }
        }).done(() => {
            $('#startDate, #endDate').val('');
            console.log('done');
        });
    };

    const validateDateForm = () => {
        $('#FilterDate').validate({
            rules: { endDate: { greaterThan: "#startDate" } },
            errorElement: 'span',
            errorPlacement: (error, element) => {
                error.addClass('invalid-feedback');
                element.closest('.form-group').append(error);
            },
            highlight: (element) => $(element).addClass('is-invalid'),
            unhighlight: (element) => $(element).removeClass('is-invalid')
        });
    };

    const handleQuoteView = (id) => {
        const url = `${APIURL}servicequote/getservicequotebyid`;
        $.ajax({
            type: "POST",
            url,
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ id: parseInt(id) }),
            async: false,
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${jtoken}`,
            },
            success: (data) => {
                let html = `
          <div class="col-md-12">
            <div class="form-group">
              <div class="row" style="padding-left:20px;">
                <div class="col-md-12"><span class="labelsView">Company: </span>${data.companyName}</div>
                <div class="col-md-12"><span class="labelsView">Branch: </span>${data.branchName}</div>
                <div class="col-md-12"><span class="labelsView">Quote #Ref: </span>${data.serviceQuoteId}</div>
                <div class="col-md-12"><span class="labelsView">Service #Ref: </span>${data.serviceId}</div>
                <div class="col-md-12"><span class="labelsView">Quote Date: </span>${toTimeZone(moment(moment(data.serviceQuoteDate, 'MM/DD/YYYY hh:mm:ss a')).format('DD-MM-YYYY hh:mm:ss a'))}</div>
                <label class="ServiceViewHeaders">Quote Details</label>
                ${data.qouteDetails.map(detail => `
                  <div class="col-md-12"><span class="labelsView">Material: </span>${detail.materialName}</div>
                  <div class="col-md-12"><span class="labelsView">Price: </span>${detail.quotationPrice}</div>
                  <div class="col-md-12"><span class="labelsView">Qty: </span>${detail.qty}</div>
                  <div class="col-md-12"><span class="labelsView">Description: </span>${detail.description}</div>`).join('')}
                ${data.serviceQuoteFile ? `<div class="col-md-12"><a target="_blank" href="${uploadurl}${data.serviceQuoteFile}">View PDF</a></div>` : ''}
              </div>
            </div>
          </div>`;

                $('#QuoteHolder').html(html);
            },
            error: (jqXhr) => {
                if (jqXhr.status === 401) {
                    window.location.href = 'Index';
                    alert('Your login session expired, Please login again.');
                } else {
                    alert('Error: something went wrong, please try again later.');
                }
            }
        });
    };

    $('body').on('click', '#DateSearch', () => {
        if (!$('#FilterDate').valid()) return;

        const _startDate = moment(moment($('#startDate').val(), 'DD-MM-YYYY')).format('MM-DD-YYYY');
        const _endDate = moment(moment($('#endDate').val(), 'DD-MM-YYYY')).format('MM-DD-YYYY');
        loadTable(`${APIURL}servicequote/allbydate`, { startDate: _startDate, endDate: _endDate }, 'POST');
    });

    $('body').on('click', '#DateReset', () => loadTable(`${APIURL}servicequote/all`));

    $('body').on('click', '.DeleteQ', function () {
        const quoteId = $(this).attr('serviceQuoteId');
        $('#deletedQoute').val(quoteId);
        $('#QuoteToDeleteName').text(`#${quoteId}`);
        obj = $(this).closest('tr');
    });

    $('body').on('click', '#DeleteQuote', () => {
        const quoteId = $('#deletedQoute').val();
        $.ajax({
            type: "POST",
            url: `${APIURL}servicequote/remove`,
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ id: parseInt(quoteId) }),
            async: false,
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${jtoken}`,
            },
            success: () => {
                $('#closedelete').click();
                obj.remove();
            },
            error: (jqXhr) => {
                if (jqXhr.status === 401) {
                    window.location.href = 'Index';
                    alert('Your login session expired, Please login again.');
                } else {
                    alert('Error: something went wrong, please try again later.');
                }
            }
        });
    });

    $('body').on('click', '.ViewQ', function () {
        handleQuoteView($(this).attr('serviceQuoteId'));
    });

    validateDateForm();
    getBranches();
    loadTable(`${APIURL}servicequote/all`);
});
