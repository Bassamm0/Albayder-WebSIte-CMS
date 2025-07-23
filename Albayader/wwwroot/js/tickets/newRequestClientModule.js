document.addEventListener('DOMContentLoaded', () => {
    // Constants and DOM elements
    const APIURL = $('#APIURI').val();
    const UploadUrl = $('#Uploadlocation').val();
    const jtoken = $('#utoken').val();

    // Initialize UI components
    const initUI = () => {
        // Summernote editor
        $('#details').summernote({
            height: 250,
            codemirror: { theme: 'monokai' }
        });

        // File input
        $(".fileImage").fileinput({
            initialPreviewAsData: true,
            allowedFileExtensions: ['jpg', 'png', 'gif', 'jpeg', 'pdf', 'mov', 'mp4'],
            showUpload: false,
            showCaption: false,
            maxFileSize: 4000,
            browseClass: "btn btn-primary btn-lg",
            previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
            showUploadedThumbs: false,
            showRemove: true,
            maxFileCount: 5
        });

        // Select2 dropdowns
        $('.select2').select2();

        // Clear error messages
        $('#replyTxt-error')
            .html('')
            .css('display', 'none');
    };

    // Form validation setup
    const setupValidation = () => {
        $('#newRequestForm').validate({
            rules: {
                subject: { required: true, maxlength: 150 },
                details: { required: true, maxlength: 1500 },
                ddSeverity: { required: true },
                ddCategory: { required: true },
                ddCompanies: { required: true },
                ddusers: { required: true }
            },
            errorElement: 'span',
            errorPlacement: (error, element) => {
                error.addClass('invalid-feedback');
                element.closest('.form-group').append(error);
            },
            highlight: (element) => $(element).addClass('is-invalid'),
            unhighlight: (element) => $(element).removeClass('is-invalid')
        });
    };

    // AJAX helper function
    const ajaxRequest = async (url, method = 'GET', data = null) => {
        try {
            const response = await $.ajax({
                type: method,
                url: APIURL + url,
                contentType: "application/json; charset=utf-8",
                data: data ? JSON.stringify(data) : {},
                headers: {
                    RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                    Authorization: 'Bearer ' + jtoken
                }
            });
            return typeof response === 'string' ? JSON.parse(response) : response;
        } catch (error) {
            if (error.status === 401) {
                window.location.href = 'Index';
                alert('Your login session expired, please login again.');
            } else {
                alert('Error: something went wrong please try again later');
            }
            throw error;
        }
    };

    // Populate dropdown helper
    const populateDropdown = async (selector, endpoint, defaultText, transformFn, method = 'GET', data = null) => {
        try {
            const response = await ajaxRequest(endpoint, method, data);
            const $select = $(selector).html(`<option value="">${defaultText}</option>`);
            
            response.forEach(item => {
                const { text, value } = transformFn(item);
                $select.append(`<option value="${value}">${text}</option>`);
            });
        } catch (error) {
            $(selector).html(`<option value="">Data Not Loaded...</option>`);
        }
    };

    // Data fetching functions
    const getCompanies = async () => {
        await populateDropdown(
            '#ddCompanies',
            'company/all',
            'Select Client Company...',
            item => ({ text: item.name, value: item.companyID })
        );
    };

    const getCompanyUsers = async (companyId) => {
        await populateDropdown(
            '#ddusers',
            'user/getCompanyUsers',
            'Select User...',
            item => ({ text: `${item.firstName} ${item.lastName}`, value: item.userId }),
            'POST',
            { companyid: parseInt(companyId) }
        );
    };

    // Event handlers
    const setupEventHandlers = () => {
        // Company change handler
        $('body').on('change', '#ddCompanies', function() {
            getCompanyUsers($(this).val());
        });

        // Create ticket handler
        $('#createTicket').click(async (e) => {
            e.preventDefault();
            $('#uploadError').text('');
            
            // Validate high severity tickets
            if (['3', '4'].includes($("#ddSeverity").val())) {
                const files = document.getElementById('Pictures').files;
                if (files.length === 0) {
                    toastr.warning("As your problem severity is higher than medium, kindly provide some photos for the issue.");
                    $('#uploadError').text('Please choose image to upload');
                    return;
                }
            }

            if ($("#newRequestForm").valid()) {
                await saveDetailsOnUpload('Pictures', '#fielUploadValidationHolder');
            }
        });
    };

    // Save ticket details and upload images
    const saveDetailsOnUpload = async (inputElementId, validationElem) => {
        $('#replyTxt-error')
            .html('')
            .css('display', 'none');

        const ticketDetails = $("#details").val();
        if (!ticketDetails) {
            $('#replyTxt-error')
                .html('This field is required.')
                .css('display', 'block');
            return;
        }

        const ticketData = {
            subject: $("#subject").val(),
            ticketDetails,
            severityId: $("#ddSeverity").val(),
            ticketCategoryId: $("#ddCategory").val(),
            createdBy: $("#ddusers").val()
        };

        try {
            const data = await ajaxRequest('tickets/addticketclient', 'POST', ticketData);
            await uploadImages(inputElementId, validationElem, data.ticketId);
            window.location.href = 'tickets';
        } catch (error) {
            console.error('Error creating ticket:', error);
        }
    };

    // Upload images to AWS
    const uploadImages = async (inputElementId, validationElem, ticketId) => {
        const files = document.getElementById(inputElementId).files;
        if (files.length === 0) return;

        const formData = new FormData();
        Array.from(files).forEach(file => formData.append("files", file));
        formData.append("ticketId", ticketId);

        $('#createTicket').attr('disabled', true);

        try {
            await $.ajax({
                url: `${APIURL}aws/uploadticketimages`,
                type: 'POST',
                data: formData,
                cache: false,
                contentType: false,
                processData: false,
                headers: {
                    RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                    Authorization: `Bearer ${jtoken}`
                },
                xhr: () => {
                    const fileXhr = $.ajaxSettings.xhr();
                    if (fileXhr.upload) {
                        $(validationElem).children(".progress").show();
                        fileXhr.upload.addEventListener("progress", (e) => {
                            if (e.lengthComputable) {
                                $(validationElem).children("progress").attr({
                                    value: e.loaded,
                                    max: e.total
                                });
                            }
                        }, false);
                    }
                    return fileXhr;
                }
            });
        } catch (error) {
            console.error('Error uploading images:', error);
            toastr.error('Error uploading images');
        } finally {
            $('#createTicket').attr('disabled', false);
        }
    };

    // Initialize everything
    const init = async () => {
        initUI();
        setupValidation();
        setupEventHandlers();
        await getCompanies();
    };

    init();
});