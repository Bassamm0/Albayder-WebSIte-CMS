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
    $('#description').summernote({
        height:300,
    })
    // validation 
    $('#SaveserviceCategory').click(function (e) {



        if ($("#serviceCategoryForm").valid()) {
            uploadImages()
           
        }
    })


    $('#serviceCategoryForm').validate({
        rules: {
            serviceCategoryName: {
                required: true,
                maxlength: 50,
            },
            
            description: {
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
            if ($(validationElem).next('a').attr("href") != '' && $('#headerfielUploadValidationHolder').next('a').attr("href") != '') {
                $('#serviceCategoryForm').submit();

            } else {

                $('#uploadError').html("Please select image");
                $('#uploadErrorHeader').html("Please select image");
            }
            return;
        } else {
            
            if ($('#headerfielUploadValidationHolder').next('a').attr("href") != '') {
              
                $('#uploadError').html("");
                $('#uploadErrorHeader').html("");
            } else {
               
               
                var filesheader = document.getElementById('HeaderPictures').files
                if (filesheader.length == 0) {
        
                    $('#uploadError').html("");
                    $('#uploadErrorHeader').html("Please select image");
                    return;
                }              
            }


   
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
        
                    $('#fileName').val(data);
               
                   toastr["success"]("Picture uploaded successfuly.")
                uploadHeaderImages();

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

    function uploadHeaderImages() {

        var validationElem = '#headerfielUploadValidationHolder';
        var InputElmentid = 'HeaderPictures';

        var files = document.getElementById(InputElmentid).files
        var formData = new FormData();
        if (files.length == 0) {
            if ($(validationElem).next('a').attr("href") != '') {

                $('#serviceCategoryForm').submit();

            } else {

                $('#uploadErrorHeader').html("Please select image");
            }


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



              
                $('#headerfileName').val(data);

                toastr["success"]("Picture uploaded successfuly.")
                $('#serviceCategoryForm').submit();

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




})