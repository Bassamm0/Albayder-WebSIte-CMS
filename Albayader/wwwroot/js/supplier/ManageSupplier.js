$(document).ready(function () {



    $('.select2').select2();

    // validation 
    $('#Savesupplier').click(function (e) {

        if ($("#supplierForm").valid()) {

            $('#supplierForm').submit();
        }
    })


    $('#supplierForm').validate({
        rules: {
            supplierName: {
                required: true,
                maxlength: 50,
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