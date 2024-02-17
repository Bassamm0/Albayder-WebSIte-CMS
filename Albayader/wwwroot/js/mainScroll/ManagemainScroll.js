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
    //$('#mainScrollContent').summernote({
    //    height:300,
    //})
    // validation 
    $('#SavemainScroll').click(function (e) {



        if ($("#mainScrollForm").valid()) {
            console.log($('#mainScrollContent').val())
            if ($('#mainScrollContent').val() != '') {
                uploadImages()
            } else {
                $('#contentError').text('The content text is required!');
            }
           
           
        }
    })


    $('#mainScrollForm').validate({
        rules: {   
            mainScrollContent: {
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






    function uploadImages() {
        var validationElem = '#fielUploadValidationHolder';
        var InputElmentid = 'Pictures';

        var files = document.getElementById(InputElmentid).files
        var formData = new FormData();
        if (files.length == 0) {
            if ($(validationElem).next('a').attr("href") != '') {

                $('#mainScrollForm').submit();

            } else {

                $('#uploadError').html("Please select  image");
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
              

                
                    console.log(data)
                    $('#mainScrollImage').val(data);
                
                   toastr["success"]("Picture uploaded successfuly.")
                $('#mainScrollForm').submit();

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