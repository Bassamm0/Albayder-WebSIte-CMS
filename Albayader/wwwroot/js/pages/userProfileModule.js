// userProfileModule.js
import {
   
    getCountries,
    getPositions
} from '../services/userformservice.js';

$(document).ready(() => {
    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();

    $('#reservationdate').datetimepicker({ format: 'L' });

    // Upload image change event
    $(".custom-file-input").on("change", function () {
        const fileName = $(this).val().split("\\").pop();
        $(this).siblings(".custom-file-label").addClass("selected").html(fileName);
        $('#RemoveLogobtn, #UploadLogobtn').toggle(!!fileName);
    });

    // Upload button click
    $("body").on("click", "#UploadLogobtn", function () {
        if (!$("#logoFile")[0].files[0]) {
            $('#uploadError').html('Please select a file to upload.');
            return;
        }

        const formData = new FormData();
        formData.append("files", $("#logoFile")[0].files[0]);

        $.ajax({
            url: `${APIURL}fileupload/upload`,
            type: 'POST',
            data: formData,
            cache: false,
            contentType: false,
            processData: false,
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${jtoken}`
            },
            success(data) {
                $("#fileProgress").hide();
                $("#lblMessage").html(`<b>${data}</b> has been uploaded.`);
                $("#uploadedfile").val(data);
                $('#uploadError').html('');
                $('#logoFile').val('');
                $('#RemoveLogobtn, #UploadLogobtn').hide();
            },
            xhr() {
                const xhr = $.ajaxSettings.xhr();
                if (xhr.upload) {
                    $("progress").show();
                    xhr.upload.addEventListener("progress", e => {
                        if (e.lengthComputable) {
                            $("#fileProgress").attr({
                                value: e.loaded,
                                max: e.total
                            });
                        }
                    });
                }
                return xhr;
            }
        });
    });

    // Remove file
    $("body").on("click", "#RemoveLogobtn", function () {
        $('#logoFile').next('label').html('Select a file');
        $('#logoFile').val('');
        $('#RemoveLogobtn, #UploadLogobtn').hide();
    });

    // Form validation
    $('#UserForm').validate({
        rules: {
            ddBranch: { required: true },
            ddTitle: { required: true },
            firstname: { required: true },
            email: { required: true, email: true },
            birthday: { required: true },
            mobile: { required: true, digits: true, minlength: 10, maxlength: 15 },
            tel: { digits: true, minlength: 10, maxlength: 15 },
            ddNationality: { required: true },
            ddCountry: { required: true },
            city: { maxlength: 50 },
            ddPosition: { required: true }
        },
        errorElement: 'span',
        errorPlacement(error, element) {
            error.addClass('invalid-feedback');
            element.closest('.form-group').append(error);
        },
        highlight(element) {
            $(element).addClass('is-invalid');
        },
        unhighlight(element) {
            $(element).removeClass('is-invalid');
        }
    });

    // Save button
    $('#SaveUser').click(function (e) {
        $('#uploadError').html('');

        if ($('#UserForm').valid()) {
            const logoFile = $("#logoFile")[0].files[0];
            if (logoFile) {
                $('#uploadError').html('Please upload or remove the selected file before save');
                e.preventDefault();
                return;
            }

            $('#UserForm').submit();
        }
    });

    // Load dropdowns
    getCountries(APIURL, jtoken);
    getPositions(APIURL);
});
