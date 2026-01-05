$(document).ready(() => {
    const API_URL = $('#APIURI').val();
    const TOKEN = $('#utoken').val();
    const $form = $('#qrcodeForm');
    const $equipmentSelect = $('#ddequipment');
    const $uploadField = $('#Pictures');
    const $uploadedFile = $('#uploadedfile');
    const $fileInputProgress = $('#fielUploadValidationHolder');

    initSelect2();
    initFileInput();
    initValidation();
    loadEquipments();
    bindSaveEvent();

    function initSelect2() {
        $('.select2').select2();
    }

    function initFileInput() {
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
    }

    function bindSaveEvent() {
        $('#Saveqrcode').on('click', (e) => {
            $('#uploadError').text('');

            const files = $uploadField[0].files;
            if (!files.length) {
                toastr.warning("No picture selected.");
                $('#uploadError').text('Please choose image to upload');
                return;
            }

            if ($form.valid()) {
                uploadImages('Pictures', '#fielUploadValidationHolder');
            }
        });
    }

    function uploadImages(inputId, progressHolderSelector) {
        const files = document.getElementById(inputId).files;
        const formData = new FormData();

        if (!files.length) return;

        for (const file of files) {
            formData.append("files", file);
        }

        $.ajax({
            url: `${API_URL}aws/uploadimage`,
            type: 'POST',
            data: formData,
            cache: false,
            contentType: false,
            processData: false,
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${TOKEN}`
            },
            success: (data) => {
                console.log(data);
                $uploadedFile.val(data.fileName);
                $form.submit();
            },
            xhr: () => {
                const xhr = $.ajaxSettings.xhr();
                if (xhr.upload) {
                    $(progressHolderSelector).children(".progress").show();
                    xhr.upload.addEventListener("progress", (e) => {
                        if (e.lengthComputable) {
                            $(progressHolderSelector).children("progress").attr({
                                value: e.loaded,
                                max: e.total
                            });
                        }
                    });
                }
                return xhr;
            }
        });
    }

    function loadEquipments() {
        $equipmentSelect.empty();

        $.ajax({
            type: "GET",
            url: `${API_URL}data/getEquipments`,
            contentType: "application/json; charset=utf-8",
            async: false,
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${TOKEN}`
            },
            success: (data) => {
                const equipments = typeof data === 'string' ? JSON.parse(data) : data;
                console.log('equipments',equipments);

                $equipmentSelect.append('<option value="">Select Equipment ...</option>');
                equipments.forEach(({ name, equipmentId }) => {
                    populateOption(name, equipmentId, $equipmentSelect);
                });

                // Set selected value if available
                const selectedId = $('#selectedEquipmentId').val();
                if (selectedId) {
                    $equipmentSelect.val(selectedId).trigger('change');
                }
            },
            error: (xhr) => {
                if (xhr.status === 401) {
                    window.location.href = 'Index';
                }
                $equipmentSelect.append('<option value="">Data Not Loaded ...</option>');
                console.error('Error loading equipment data');
            }
        });
    }

    function populateOption(text, value, $control) {
        $control.append(`<option value="${value}">${$.trim(text)}</option>`);
    }

    function initValidation() {
        $form.validate({
            rules: {
                searialno: {
                    required: true,
                    maxlength: 50
                },
                ddequipment: {
                    required: true
                },
                model: {
                    maxlength: 150
                }
            },
            errorElement: 'span',
            errorPlacement: (error, element) => {
                error.addClass('invalid-feedback');
                element.closest('.form-group').append(error);
            },
            highlight: (element) => {
                $(element).addClass('is-invalid');
            },
            unhighlight: (element) => {
                $(element).removeClass('is-invalid');
            }
        });
    }
});
