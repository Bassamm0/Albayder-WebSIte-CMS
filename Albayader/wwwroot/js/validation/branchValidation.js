// /wwwroot/js/modules/validation/branchValidation.js

export const configureBranchValidation = () => {
    return {
        rules: {
            BranchName: {
                required: true,
                maxlength: 50
            },
            ddEmirates: {
                required: true
            },
            District: {
                maxlength: 150
            },
            latitude: {
                decimal: true
            },
            longitude: {
                decimal: true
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
    };
};
