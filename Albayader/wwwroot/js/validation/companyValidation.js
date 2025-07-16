export const configureCompanyValidation = () => {
    return {
        rules: {
            CompanyName: {
                required: true,
                maxlength: 50
            },
            street: {
                maxlength: 50
            },
            streetno: {
                maxlength: 50
            },
            tel: {
                digits: true,
                minlength: 10,
                maxlength: 15
            },
            fax: {
                digits: true,
                minlength: 10,
                maxlength: 15
            },
            latitude: {
                decimal: true
            },
            longitude: {
                decimal: true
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
    };
};
