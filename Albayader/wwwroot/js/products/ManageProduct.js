$(document).ready(function () {
    const APIURL = $('#APIURI').val();

    const jtoken = $('#utoken').val();
    //var getUrlParameter = function getUrlParameter(sParam) {
    //    var sPageURL = window.location.search.substring(1),
    //        sURLVariables = sPageURL.split('&'),
    //        sParameterName,
    //        i;

    //    for (i = 0; i < sURLVariables.length; i++) {
    //        sParameterName = sURLVariables[i].split('=');

    //        if (sParameterName[0] === sParam) {
    //            return sParameterName[1] === undefined ? true : decodeURIComponent(sParameterName[1]);
    //        }
    //    }
    //    return false;
    //};
    //var proId = getUrlParameter('id');
 
    //if (proId != 0) {
    //    getSubCategory(proId)
    //}
  
    $('#productDescription').summernote()
    $('.select2').select2();

    // validation 
    $('#SaveProduct').click(function (e) {

        if ($("#ProductForm").valid()) {

            $('#ProductForm').submit();
        }
    })

    //service render recomendation


    $('#ProductForm').validate({
        rules: {
            ProductName: {
                required: true,
                maxlength: 50,
            },
            productCode: {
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

            productDescription: {

                maxlength: 2250,
            },
            ddcategory: {
                required: true,
            },
            ddsupplier:{
                required: true,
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


    getCategory()
    function getCategory() {

        $("#ddcategory").html()
        $.ajax({
            type: "GET",
            url: APIURL + "productcategory/all",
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
                    text = $.trim(arrUpdates[i].productCategoryName);
                    val = arrUpdates[i].productCategoryId;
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


    $('body').on("change", "#ddcategory", function () {
        categoryId = $('#ddcategory').val()
        getSubCategory(categoryId)
    });

    function getSubCategory(categoryId) {

        $("#ddsubcategory").html('')
        $.ajax({
            type: "POST",
            url: APIURL + "productSubcategory/getCategoryProductSubcategory",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ 'id': parseInt(categoryId) }),
            async: false,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, textStatus, xhr) {
                var arrUpdates = (typeof data) == 'string' ? eval('(' + data + ')') : data;
                console.log(arrUpdates)
                $('#ddsubcategory').append('<option value="">Select  Sub category  ...</option>')
                for (var i = 0; i < arrUpdates.length; i++) {
                    text = $.trim(arrUpdates[i].productSubcategoryName);
                    val = arrUpdates[i].productSubcategoryId;
                    populate(text, val, '#ddsubcategory');

                }
            },
            error: function (xhr, textStatus, errorThrown) {
                $('#ddsubcategory').append('<option value="">Data Not Loaded  ...</option>')
                console.log('Error in Operation');
            }
        });

    }

    function populate(text, val, controlId) {
        $(controlId).append('<option value=' + val + '>' + text + '</option>');

    }
})