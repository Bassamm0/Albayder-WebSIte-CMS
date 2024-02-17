$(document).ready(function () {
    const APIURL = $('#APIURI').val();
    const UploadUrl = $('#Uploadlocation').val();
    const jtoken = $('#utoken').val();


    $(".fileImage").fileinput({
        initialPreviewAsData: true,
        allowedFileExtensions: ['jpg', 'png', 'gif', 'jpeg', 'pdf', 'mov', 'mp4'],
        showUpload: false,
        showCaption: false,
        maxFileSize: 4000,
        browseClass: "btn btn-primary btn-lg",
        previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
        showUploadedThumbs: false,
        showRemove: true,
        maxFileCount: 2,
    });


    $('.select2').select2();
    $('#offerServiceContent').summernote({
        height:300,
    })
    // validation 
    $('#SaveofferService').click(function (e) {



        if ($("#offerServiceForm").valid()) {
            uploadImages()
           
        }
    })


    $('#offerServiceForm').validate({
        rules: {
            offerServiceName: {
                required: true,
                maxlength: 50,
            },
            ddcategory: {
                required: true,
            },
            
            offerServiceContent: {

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






    function uploadImages() {
        var validationElem = '#fielUploadValidationHolder';
        var InputElmentid = 'Pictures';

        var files = document.getElementById(InputElmentid).files
        var formData = new FormData();
        if (files.length == 0) {

            $('#offerServiceForm').submit();
            return;
        }
        // Loop through files
        for (var i = 0; i < files.length; i++) {
            var file = files[i];
            formData.append("files", file);

        }

        $.ajax({
            url: APIURL + 'fileupload/upload',
            type: 'POST',
            data: formData,
            cache: false,
            contentType: false,
            processData: false,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,

            },
            success: function (data) {
              

                
                    console.log(data)
                    $('#fileName').val(data);
                
                   toastr["success"]("Picture uploaded successfuly.")
                $('#offerServiceForm').submit();

            },
            xhr: function () {
                var fileXhr = $.ajaxSettings.xhr();
                if (fileXhr.upload) {
                    $(validationElem).children(".progress").show();
                    fileXhr.upload.addEventListener("progress", function (e) {
                        if (e.lengthComputable) {
                            $(validationElem).children("progress").attr({
                                value: e.loaded,
                                max: e.total
                            });
                        }
                    }, false);
                }
                return fileXhr;
            }
        });

    }


    getCategory()
    function getCategory() {

        $("#ddcategory").html()
        $.ajax({
            type: "GET",
            url: APIURL + "offerservice/allcategory",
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
                    text = $.trim(arrUpdates[i].serviceCategoryName);
                    val = arrUpdates[i].serviceCategoryId;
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