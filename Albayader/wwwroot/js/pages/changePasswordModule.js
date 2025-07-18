import { initPasswordValidation, isPasswordValid } from '../validation/passwordValidator.js';
initChangePasswordPage();

export function initChangePasswordPage() {
    initPasswordValidation();

    $('#ChangePasswordForm').validate({
        rules: {
            oldpassword: {
                required: true,
                minlength: 8,
                maxlength: 30
            },
            password: {
                required: true
            },
            passwordconf: {
                required: true,
                equalTo: "#password"
            }
        },
        errorElement: 'span',
        errorPlacement: function (error, element) {
            error.addClass('invalid-feedback');
            element.closest('.form-group').append(error);
        },
        highlight: function (element) {
            $(element).addClass('is-invalid');
        },
        unhighlight: function (element) {
            $(element).removeClass('is-invalid');
        }
    });

    $('#changepassword').on('click', function (e) {
        const isFormValid = $("#ChangePasswordForm").valid();
        const isPwdValid = isPasswordValid();

        if (!isFormValid || !isPwdValid) {
            e.preventDefault();
            if (!isPwdValid) {
                $('#pswd_info').show();

            }
        } else {
          
            $('#ChangePasswordForm').submit();
        }
    });
}
