$(document).ready(function () {
    const APIURL = $('#APIURI').val();

    const jtoken = $('#utoken').val();
    
  
    $('#sparepartDescription').summernote()
    $('.select2').select2();

    // validation 
    $('#SaveSparePart').click(function (e) {

        if ($("#SparePartForm").valid()) {

            $('#SparePartForm').submit();
        }
    })

    //service render recomendation


    $('#SparePartForm').validate({
        rules: {
            sparepartName: {
                required: true,
                maxlength: 50,
            },
            sparepartCode: {
                required: true,
                maxlength: 50,
            },
            txtbrief: {
                required: true,
                maxlength: 150,
            },
            Price: {
                decimal: true,
                required: true,

            },
            ddcategory: {
     
                required: true,

            },
            ddsupplier: {
       
                required: true,

            },

            sparepartDescription: {

                maxlength: 2250,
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


    

    getSupplier()
    function getSupplier() {

        $("#ddsupplier").html()
        $.ajax({
            type: "GET",
            url: APIURL + "supplier/all",
            contentType: "application/json; charset=utf-8",
            data: {},
            async: false,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, textStatus, xhr) {
                var arrUpdates = (typeof data) == 'string' ? eval('(' + data + ')') : data;
                console.log(arrUpdates)
                $('#ddsupplier').append('<option value="">Select Supplier  ...</option>')
                for (var i = 0; i < arrUpdates.length; i++) {
                    text = $.trim(arrUpdates[i].supplierName);
                    val = arrUpdates[i].supplierId;
                    populate(text, val, '#ddsupplier');
                  

                }
            },
            error: function (xhr, textStatus, errorThrown) {
                if (xhr.status == 401) {
                    window.location.href = 'Index';
                }
                $('#ddsupplier').append('<option value="">Data Not Loaded  ...</option>')
                console.log('Error in Operation');
            }
        });

    }



    getCategory()
    function getCategory()
    {

        $("#ddcategory").html()
        $.ajax({
            type: "GET",
            url: APIURL + "SparepartCategory/all",
            contentType: "application/json; charset=utf-8",
            data: {},
            async: false,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, textStatus, xhr) {
                var arrUpdates = (typeof data) == 'string' ? eval('(' + data + ')') : data;
                console.log(arrUpdates)
                $('#ddcategory').append('<option value="">Select Category  ...</option>')
                for (var i = 0; i < arrUpdates.length; i++) {
                    text = $.trim(arrUpdates[i].spareparteCategoryName);
                    val = arrUpdates[i].spareparteCategoryId;
                    populate(text, val, '#ddcategory');


                }
            },
            error: function (xhr, textStatus, errorThrown) {
                if (xhr.status == 401) {
                    window.location.href = 'Index';
                }
                $('#ddcategory').append('<option value="">Data Not Loaded  ...</option>')
                console.log('Error in Operation');
            }
        });

    }
    

    function populate(text, val, controlId) {
        $(controlId).append('<option value=' + val + '>' + text + '</option>');

    }
})