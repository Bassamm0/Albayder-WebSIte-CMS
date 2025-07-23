document.addEventListener('DOMContentLoaded', () => {
    // Constants and DOM elements
    const arole = $('#Arole').val();
    const jtoken = $('#utoken').val();
    const APIURL = $('#APIURI').val();
    const ticketId = $("#ticketid").val();

    // Initialize UI components
    const initUI = () => {
        // Summernote editor
        $('#replyTxt').summernote({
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
        $('#replyform').validate({
            rules: {
                replyTxt: { required: true, maxlength: 1500 }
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
    const ajaxRequest = async (url, method = 'POST', data = null, isFormData = false) => {
        try {
            const config = {
                type: method,
                url: APIURL + url,
                headers: {
                    RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                    Authorization: 'Bearer ' + jtoken
                }
            };

            if (isFormData) {
                config.contentType = false;
                config.processData = false;
                config.data = data;
                config.cache = false;
            } else {
                config.contentType = "application/json; charset=utf-8";
                config.data = JSON.stringify(data);
            }

            const response = await $.ajax(config);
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

    // Change ticket status
    const changeStatus = async () => {
        const statusData = {
            ticketId: ticketId,
            ticketStatusId: $("#ddStatus").val()
        };

        try {
            await ajaxRequest('tickets/changestatus', 'POST', statusData);
        } catch (error) {
            console.error('Error changing status:', error);
        }
    };

    // Upload images
    const uploadImages = async (inputElementId, validationElem, ticketLogId) => {
        const files = document.getElementById(inputElementId).files;
        if (files.length === 0) return;

        const formData = new FormData();
        Array.from(files).forEach(file => formData.append("files", file));
        formData.append("ticketLogId", ticketLogId);

        $('#submitreply').attr('disabled', true);

        try {
            await ajaxRequest('aws/uploadticketLogimages', 'POST', formData, true);
            window.location.href = `ticketdetails?ticketId=${ticketId}`;
        } catch (error) {
            console.error('Error uploading images:', error);
        } finally {
            $('#submitreply').attr('disabled', false);
        }
    };

    // Save ticket log
    const saveDetailsOnUpload = async (inputElementId, validationElem) => {
        $('#replyTxt-error')
            .html('')
            .css('display', 'none');

        const message = $("#replyTxt").val();
        if (!message) {
            $('#replyTxt-error')
                .html('This field is required.')
                .css('display', 'block');
            return;
        }

        const logData = {
            Message: message,
            ticketId: ticketId
        };

        try {
            const response = await ajaxRequest('tickets/addlog', 'POST', logData);
            
            if ($('#companyId').val() == 2 && $("#ddStatus").val() != '') {
                await changeStatus();
            }

            await uploadImages(inputElementId, validationElem, response.ticketLogId);
            $("#replyTxt").val('');
            
            const files = document.getElementById(inputElementId).files;
            if (files.length === 0) {
                window.location.href = `ticketdetails?ticketId=${ticketId}`;
            }
        } catch (error) {
            console.error('Error saving ticket log:', error);
        }
    };

    // Event handlers
    const setupEventHandlers = () => {
        $('#submitreply').click(async (e) => {
            e.preventDefault();
            if ($("#replyform").valid()) {
                await saveDetailsOnUpload('Pictures', '#fielUploadValidationHolder');
            }
        });

        $('body').on('click', '#cancel', () => {
            window.location.href = 'tickets';
        });
    };

    // Initialize everything
    const init = () => {
        initUI();
        setupValidation();
        setupEventHandlers();
    };

    init();
});