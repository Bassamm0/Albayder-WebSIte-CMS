export const configureLoginValidation = () => {
    return {
        rules: {
            LoginEmailName: {
                required: true,
                email: true,
            },
            LoginPasswordName: {
                required: true,
                minlength: 8
            },
        },
        messages: {
            LoginEmailName: {
                required: window.i18n._Please_enter_a_email_address,
                email: window.i18n._Please_enter_a_valid_email_address
            },
            LoginPasswordName: {
                required: window.i18n._Please_provide_a_password,
                minlength: window.i18n._Your_password_must_be_at_least
            },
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
    };
};