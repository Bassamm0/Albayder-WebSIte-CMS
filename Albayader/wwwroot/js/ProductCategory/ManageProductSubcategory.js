$(document).ready(function () {



    $('.select2').select2();

    // validation 
    $('#SaveProductSubcategory').click(function (e) {

        if ($("#ProductSubcategoryForm").valid()) {

            $('#ProductSubcategoryForm').submit();
        }
    })

    //service render recomendation


    $('#ProductSubcategoryForm').validate({
        rules: {
            ProductSubcategoryName: {
                required: true,
                maxlength: 250,
            },

        },

        errorElement: 'span',
        errorPlacement: function (error, element) {
            error.addClass('invalid-feedback');
            element.closest('.form-group').append(error);
        },
        highlight: function (element, errorClass, validClass) {
            $(element).addClass('is-invalid');
        },
        unhighlight: function (element, errorClass, validClass) {
            $(element).removeClass('is-invalid');
        }
    });

})