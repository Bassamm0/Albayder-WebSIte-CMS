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
                required: "Please enter a email address",
                email: "Please enter a valid email address"
            },
            LoginPasswordName: {
                required: "Please provide a password",
                minlength: "Your password must be at least 8 characters long"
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