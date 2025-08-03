// manageUsersModule.js
import { initPasswordValidation, isPasswordValid } from '../validation/passwordvalidator.js';
import {  getCountries, getPositions, getCompanyBranch, emailValidation } from '../services/userformservice.js';

$(document).ready(() => {
    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const sMode = $('#uMode').val();

    $('#reservationdate').datetimepicker({ format: 'DD/MM/yyyy' });

    initPasswordValidation();

    $('#SaveUser').click(function (e) {
        if (!isPasswordValid() && $('#passwordHolder').length) {
            $('#pswd_info').css({
                top: $('#passwordHolder').position().top + 80,
                right: 40
            }).show();
            return;
        }

        $('#uploadError').html('');
        if ($("#UserForm").valid()) {
            const logoFile = $("#logoFile")[0].files[0];
            if (logoFile) {
                $('#uploadError').html(window.i18n?._Please_upload_or_remove_the_selected_picture_before_save);
                e.preventDefault();
                return;
            }

            if (sMode === 'value') {
                $('#UserForm').submit();
            } else {
                emailValidation(APIURL, jtoken, $('#email').val(), () => {
                    $('#UserForm').submit();
                });
            }
        }
    });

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
            ddPosition: { required: true },
            password: { required: true },
            password1: { required: true, equalTo: "#password" },
            ddAuth: { required: true }
        },
        errorElement: 'span',
        errorPlacement: (error, element) => {
            error.addClass('invalid-feedback');
            element.closest('.form-group').append(error);
        },
        highlight: el => $(el).addClass('is-invalid'),
        unhighlight: el => $(el).removeClass('is-invalid')
    });

    $(".custom-file-input").on("change", function () {
        const fileName = $(this).val().split("\\").pop();
        $(this).siblings(".custom-file-label").addClass("selected").html(fileName);
        $('#RemoveLogobtn, #UploadLogobtn').toggle(!!fileName);
    });

    $("body").on("click", "#UploadLogobtn", function () {
        if (!$("#logoFile")[0].files[0]) {
            $('#uploadError').html(window.i18n?._Please_select_a_file_to_upload);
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
                $("#lblMessage").html(`<b>${data}</b>${window.i18n?._has_been_uploaded}`);
                $("#uploadedfile").val(data);
                $('#uploadError').html('');
                $('#logoFile').val('');
                $('#RemoveLogobtn, #UploadLogobtn').hide();
            },
            xhr: function () {
                const xhr = $.ajaxSettings.xhr();
                if (xhr.upload) {
                    $("progress").show();
                    xhr.upload.addEventListener("progress", e => {
                        if (e.lengthComputable) {
                            $("#fileProgress").attr({ value: e.loaded, max: e.total });
                        }
                    });
                }
                return xhr;
            }
        });
    });

    $("body").on("click", "#RemoveLogobtn", function () {
        $('#logoFile').next('label').html(window.i18n?._Select_a_file);
        $('#logoFile').val('');
        $('#RemoveLogobtn, #UploadLogobtn').hide();
    });

    getCountries(APIURL);
    getPositions(APIURL);
    getCompanyBranch(APIURL, jtoken, parseInt($('#hdCompanyId').val()));
});
