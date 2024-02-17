
$(document).ready(function () {
   
    const APIURL = $('#APIURI').val();
    const UploadUrl = $('#Uploadlocation').val();
    const jtoken = $('#utoken').val();

    $(".fileImage").fileinput({
        initialPreviewAsData: false,
        allowedFileExtensions: ['jpg', 'png', 'gif', 'jpeg', 'pdf', 'mov', 'mp4'],
        showUpload: false,
        showCaption: false,
        maxFileSize: 4000,
        browseClass: "btn btn-primary btn-lg",
        previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
        showUploadedThumbs: false,
        showRemove: true,
        maxFileCount: 1,
    });
    $('body').on('click', '.uploadproimage', function () {
        productId = $(this).attr("productId")
        $('#imageproductId').val(productId)
        getProductImages(productId)
    })
    var validationElem = '#fielUploadValidationHolder';
    var InputElmentid = 'Pictures';
    $('body').on('click', '#uploadimg', function () {

       
        productId = $('#imageproductId').val()
        uploadImages(InputElmentid, validationElem, productId)
    })
    function uploadImages(InputElmentid, validationElem, productId) {

        var files = document.getElementById(InputElmentid).files
        var formData = new FormData();
        if (files.length == 0) {
            return;
        }
        // Loop through files
        for (var i = 0; i < files.length; i++) {
            var file = files[i];
            formData.append("files", file);

        }




        formData.append("productId", productId);
        formData.append("pictureTypeId", "1");

        $.ajax({
            url: APIURL + 'aws/uploadproimages',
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
                var arrUpdates = (typeof data) == 'string' ? eval('(' + data + ')') : data;
                if (arrUpdates.length > 0) {

                    $(validationElem).children(".progress").hide();
                    $(validationElem).children(".lblMessage").html("<b>" + files.length + "</b>  files has been uploaded successfuly.");
                    $(validationElem).children(".uploadError").html('')
                    $('.fileImage').fileinput('clear');

                    //let uploadedFiles = "";
                    //for (var i = 0; i < arrUpdates.length; i++) {
                    //    uploadedFiles += "<div>"
                    //    uploadedFiles += "<div class='file-preview-frame krajee-default  kv-preview-thumb'>"
                    //    uploadedFiles += "<div><a href='" + UploadUrl + arrUpdates[i] + "' target='_blank'><image src='" + UploadUrl + arrUpdates[i] + "' style='width:100px;height:100px' /></a></div>"
                    //    uploadedFiles += "<div><button type='button'  class='btn btn-block btn-info deletImage' productMediaId='" + arrUpdates[i].productMediaId + "'  >Delete</button></div>"
                    //    uploadedFiles += "</div>"
                    //    uploadedFiles += "</div>"

                    //}

                    //$(validationElem).children(".thumbHolder").append(uploadedFiles)
                    $('#imageUploadClose').click();
                    toastr["success"]("Picture uploaded successfuly.")
                } else {

                    $(validationElem).children('.uploadError').html('Some Thing went wrong, please contact the administrator')
                }
      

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



    function getProductImages(productId) {
       
        $(".thumbHolder").html('')
        $(validationElem).children(".lblMessage").html('')
        $.ajax({
            type: "POST",
            url: APIURL + "aws/getProductMedia",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ 'id': parseInt(productId) }),
            async: false,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, textStatus, xhr) {
                var arrUpdates = (typeof data) == 'string' ? eval('(' + data + ')') : data;
                console.log(arrUpdates)
               

                let uploadedFiles = "";
                for (var i = 0; i < arrUpdates.length; i++) {
                    uploadedFiles += "<div>"
                    uploadedFiles += "<div class='file-preview-frame krajee-default  kv-preview-thumb'>"
                    uploadedFiles += "<div><a href='" +arrUpdates[i].thumbFileName + "' target='_blank'><image src='" +  arrUpdates[i].thumbFileName + "' style='width:100px;height:100px' /></a></div>"
                    uploadedFiles += "<div><button type='button'  class='btn btn-block btn-info deletImage' productMediaId='" + arrUpdates[i].productMediaId + "'  >Delete</button></div>"
                    uploadedFiles += "</div>"
                    uploadedFiles += "</div>"

                }
                $(validationElem).children(".thumbHolder").append(uploadedFiles)

            },
            error: function (xhr, textStatus, errorThrown) {
              
                console.log('Error in Operation');
            }
        });

    }



    var imgObj;
    $('body').on('click', '.deletImage', function () {
 
        var productMediaId = $(this).attr('productMediaId')
       
        deleteImage(productMediaId)
    })
    
    function deleteImage(productMediaId) {

        var url = APIURL + 'aws/deleteProimage';
        var data = '{"id":' + productMediaId + '}'

        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            data: data,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, status, xhr) {   // success callback function
                console.log('deleted')


            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                if (jqXhr.status == 401) {
                    window.location.href = 'Index';
                }
                console.log('Error: something went wronge please try again later');
            }

        }).done(function () {
            
            $(".deletImage[productMediaId='" + productMediaId + "']").parent('div').parent('div').remove();
            toastr["success"]("Image deleted successfuly.")


        });
    }

});