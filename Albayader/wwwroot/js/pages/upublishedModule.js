


document.addEventListener('DOMContentLoaded', () => {

    const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;
    const jtoken = document.getElementById('utoken').value;
    const arole = document.getElementById('Arole').value;
    const APIURL = document.getElementById('APIURI').value;
    let datefilterval = false;
    let changeServiceId = null;
    let obj = null;

    // Initialize date pickers
    $('#newDateChange').datetimepicker({
        format: 'DD-MM-yyyy'
    });

    // Initialize select2
    $('.select2').select2();

    // Utility functions
    const getUrlParameter = (sParam) => {
        const sPageURL = window.location.search.substring(1);
        const sURLVariables = sPageURL.split('&');
        
        for (let i = 0; i < sURLVariables.length; i++) {
            const sParameterName = sURLVariables[i].split('=');
            if (sParameterName[0] === sParam) {
                return sParameterName[1] === undefined ? true : decodeURIComponent(sParameterName[1]);
            }
        }
        return false;
    };

    // const convertUtcToTimeZone = (utcDate) => {
    //     return moment.utc(utcDate).tz(timezone).format('DD-MM-YYYY hh:mm:ss a');
    // };
    const convertUtcToTimeZone = (utcDate) => {
    // Get the user's timezone (fallback to a default like 'UTC' if not available)
    const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone || 'UTC';
    
    // Ensure the input is treated as UTC, then convert to the desired timezone
    return moment.utc(utcDate).tz(timezone).format('DD-MM-YYYY hh:mm:ss a');
};

    const populate = (text, val, controlId) => {
        $(controlId).append(`<option value="${val}">${text}</option>`);
    };

    // DataTable functions
    const loadDataTable = () => {
        $("#DrasftTbl").DataTable().clear().destroy();
        
        const _startDate = moment($("#startDate").val(), 'DD-MM-YYYY').format('MM-DD-YYYY');
        const _endDate = moment($("#endDate").val(), 'DD-MM-YYYY').format('MM-DD-YYYY');
        const fullUrl = `${APIURL}service/unpublished`;

        const table = $("#DrasftTbl").DataTable({
          
            ajax: {
                url: fullUrl,
                type: "POST",
                data: (d) => ({
                    ...d,
                    sType: $('#ddServiceType').find("option:selected").val(),
                    visitType: $('#ddVistType').find("option:selected").val(),
                    branch: $('#ddBranch').find("option:selected").val(),
                    startDate: _startDate,
                    endDate: _endDate
                }),
                headers: {
                    RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val(),
                    Authorization: `Bearer ${jtoken}`,
                },
            },
            processing: true,
            serverSide: true,
            filter: true,
            responsive: true,
            lengthChange: false,
            autoWidth: false,
            ordering: false,
            buttons: ["copy", "csv", "excel", "pdf", "print"],
            columns: [
                { data: "serviceId", name: "serviceId" },
                { data: "createrNameReport", name: "createrNameReport" },
                { data: "branchName", name: "branchName" },
                { data: "serviceTypeName", name: "serviceTypeName" },
                { data: "vistTypeName", name: "vistTypeName" },
                // { data: "completionDate", name: "completionDate" },
                { 
                    data: "completionDate", 
                    render: (data) => `<div>${convertUtcToTimeZone(data.completionDate)}</div>`
                },
                { 
                    data: "remark", 
                    render: (data) => `<span class="Remak">${data}</span>`
                },
                { 
                    data: null,
                    render: (data) => {
                        const viewData = data.serviceTypeId == 1 
                            ? `<a target="_blank" class="dropdown-item" href="PreventiveViewaws?ServiceId=${data.serviceId}">View Details</a>`
                            : `<a target="_blank" class="dropdown-item" href="correctiveViewawsnew?ServiceId=${data.serviceId}">View Details</a>`;
                        
                        let editData = '';
                        if (arole === "Administrator") {
                            editData = `
                                <li class="changeDatecss" serviceid="${data.serviceId}">
                                    <a class="dropdown-item" href="#" data-toggle="modal" data-target="#modal-ChangeDate">Change Date</a>
                                </li>
                                <li class="editDatecss" serviceid="${data.serviceId}">
                                    <a target="_blank" class="dropdown-item" href="${data.serviceTypeId == 1 ? 'preventiveaws' : 'correctivenew'}?ServiceId=${data.serviceId}&sMode=Edit">Edit</a>
                                </li>
                                <li class="changeBranchcss" serviceid="${data.serviceId}" companyId="${data.companyId}">
                                    <a class="dropdown-item" href="#" data-toggle="modal" data-target="#modal-updateBranch">Change Branch</a>
                                </li>
                                <li class="publishcss" serviceid="${data.serviceId}">
                                    <a class="dropdown-item" href="#" data-toggle="modal" data-target="#modal-publish">Publish Service</a>
                                </li>`;
                        }

                        return `
                            <td>
                                <div class="dropdown">
                                    <button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton1" data-bs-toggle="dropdown" aria-expanded="false">
                                        Action
                                    </button>
                                    <ul class="dropdown-menu" aria-labelledby="dropdownMenuButton1">
                                        <li>${viewData}</li>
                                        ${editData}
                                        <li class="deleteBtn" serviceid="${data.serviceId}">
                                            <a class="dropdown-item text-danger" href="#" data-toggle="modal" data-target="#modal-delete">Delete</a>
                                        </li>
                                    </ul>
                                </div>
                            </td>`;
                    }
                }
            ]
        }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');
    };

    // Filter functions
    const filterColumn = (text, val, column) => {
        $('#DrasftTbl').DataTable().column(column).search(val ? text : '').draw();
    };

    

    // AJAX functions
    const getBranches = async () => {
        const branchSelect = $('#ddBranch');
        branchSelect.html('');

        try {
            const response = await $.ajax({
                type: "GET",
                url: `${APIURL}branch/all`,
                contentType: "application/json; charset=utf-8",
                headers: {
                    RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val(),
                    Authorization: `Bearer ${jtoken}`,
                }
            });

            const branches = typeof response === 'string' ? JSON.parse(response) : response;
            branchSelect.append('<option value="">All Branch</option>');
            
            branches.forEach(branch => {
                populate(branch.branchName, branch.branchName, '#ddBranch');
            });
        } catch (error) {
            branchSelect.append('<option value="">Data Not Loaded...</option>');
            console.error('Error loading branches:', error);
            if (error.status === 401) {
                window.location.href = 'Index';
            }
        }
    };

    const getCompanyBranch = async (_companyId) => {
        const branchSelect = $('#ddchangeBranch');
        branchSelect.html('');

        try {
            const response = await $.ajax({
                type: "GET",
                url: `${APIURL}branch/all`,
                contentType: "application/json; charset=utf-8",
                headers: {
                    RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val(),
                    Authorization: `Bearer ${jtoken}`,
                }
            });

            const branches = typeof response === 'string' ? JSON.parse(response) : response;
            branchSelect.append('<option value="">Select Branch...</option>');
            
            branches.forEach(branch => {
                populate(branch.branchName, branch.branchId, '#ddchangeBranch');
            });
        } catch (error) {
            branchSelect.append('<option value="">Data Not Loaded...</option>');
            console.error('Error loading company branches:', error);
        }
    };

    const changeDate = async () => {
        const serviceId = $('#serviceDateId').val();
        const newDate = moment($("#newDateChange").val(), 'DD-MM-YYYY').format('MM-DD-YYYY');

        if (!newDate) {
            alert('Please select Date');
            return;
        }

        try {
            await $.ajax({
                type: "POST",
                url: `publish?handler=changeDate&serviceId=${serviceId}&newDate=${newDate}`,
                contentType: "application/json; charset=utf-8",
                headers: {
                    RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
                }
            });

            $('#closedate').click();
            loadDataTable();
            $("#newDateChange").val('');
            toastr.success("Date changed successfully.");
        } catch (error) {
            console.error('Error changing date:', error);
            if (error.status === 401) {
                window.location.href = 'Index';
            }
            alert('Error: something went wrong please try again later');
        }
    };

    const deleteService = async () => {
        const ServiceId = $("#deletedServiceId").val();

        try {
            await $.ajax({
                type: "POST",
                url: `publish?handler=DeleteService&id=${ServiceId}`,
                contentType: "application/json; charset=utf-8",
                headers: {
                    RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
                }
            });

            $('#closeDelete').click();
            loadDataTable();
            toastr.success("Service deleted successfully.");
        } catch (error) {
            console.error('Error deleting service:', error);
            if (error.status === 401) {
                window.location.href = 'Index';
            }
            alert('Error: something went wrong please try again later');
        }
    };

    const changebranch = async () => {
        const serviceId = $('#servicebranchId').val();
        const branchId = $('#ddchangeBranch').val();

        if (!branchId) {
            alert('Please select a branch');
            return;
        }

        try {
            await $.ajax({
                type: "POST",
                url: `publish?handler=ChangeBranch&serviceId=${serviceId}&branchId=${branchId}`,
                contentType: "application/json; charset=utf-8",
                headers: {
                    RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
                }
            });

            $('#closeBranch').click();
            loadDataTable();
            toastr.success("Branch changed successfully.");
        } catch (error) {
            console.error('Error changing branch:', error);
            if (error.status === 401) {
                window.location.href = 'Index';
            }
            alert('Error: something went wrong please try again later');
        }
    };

    const publishService = async () => {
        const ServiceId = $("#publishedServiceId").val();

        try {
            await $.ajax({
                type: "POST",
                url: `publish?handler=PublishService&id=${ServiceId}`,
                contentType: "application/json; charset=utf-8",
                headers: {
                    RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
                }
            });

            $('#closepublish').click();
            loadDataTable();
            toastr.success("Service published successfully.");
        } catch (error) {
            console.error('Error publishing service:', error);
            if (error.status === 401) {
                window.location.href = 'Index';
            }
            alert('Error: something went wrong please try again later');
        }
    };

    // Form validation
    $('#FilterDate').validate({
        rules: {
            endDate: { greaterThan: "#startDate" }
        },
        errorElement: 'span',
        errorPlacement: (error, element) => {
            error.addClass('invalid-feedback');
            $(element).closest('.form-group').append(error);
        },
        highlight: (element, errorClass, validClass) => {
            $(element).addClass('is-invalid');
        },
        unhighlight: (element, errorClass, validClass) => {
            $(element).removeClass('is-invalid');
        }
    });

    // Event handlers
    $(document)
        .on("change", "#ddBranch", (e) => {
            const selectedOption = e.currentTarget.options[e.currentTarget.selectedIndex];
            filterColumn(selectedOption.text, e.currentTarget.value, 1);
        })
        .on("change", "#ddServiceType", (e) => {
            const selectedOption = e.currentTarget.options[e.currentTarget.selectedIndex];
            filterColumn(selectedOption.text, e.currentTarget.value, 2);
        })
        .on("change", "#ddVistType", (e) => {
            const selectedOption = e.currentTarget.options[e.currentTarget.selectedIndex];
            filterColumn(selectedOption.text, e.currentTarget.value, 3);
        })
        .on('click', '.changeDatecss', function() {
            changeServiceId = $(this).attr('serviceid');
            $('#serviceDateId').val(changeServiceId);
        })
        .on('click', '#chnageDate', changeDate)
        .on('click', '.deleteBtn', function() {
            const ServiceId = $(this).attr('ServiceId');
            $('#ServiceToDeleteName').html(`#${ServiceId}`);
            $('#deletedServiceId').val(ServiceId);
            obj = $(this).closest('tr');
        })
        .on('click', '#DeleteService', deleteService)
        .on('click', '.changeBranchcss', function() {
            const ServiceId = $(this).attr('ServiceId');
            const comapnyid = $(this).attr('companyId');
            $('#servicebranchId').val(ServiceId);
            getCompanyBranch(comapnyid);
        })
        .on('click', '#chnageBranch', changebranch)
        .on('click', '.publishcss', function() {
            const ServiceId = $(this).attr('ServiceId');
            $('#ServiceToPublishName').html(`#${ServiceId}`);
            $('#publishedServiceId').val(ServiceId);
            obj = $(this).closest('tr');
        })
        .on('click', '#publishService', publishService);
    // Initial load
    loadDataTable();
    getBranches();
});