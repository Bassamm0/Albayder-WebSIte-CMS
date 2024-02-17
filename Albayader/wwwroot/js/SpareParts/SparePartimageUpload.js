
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
        SparePartId = $(this).attr("sparepartId")
       
        $('#imagesparepartId').val(SparePartId)
      
        getSparePartImages(SparePartId)
    })
    var validationElem = '#fielUploadValidationHolder';
    var InputElmentid = 'Pictures';

    $('body').on('click', '#uploadimg', function () {
        
       
       
       
        uploadImages(InputElmentid, validationElem, $('#imagesparepartId').val())
    })
    function uploadImages(InputElmentid, validationElem, SparePartId) {
       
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




        formData.append("sparePartId", SparePartId);

        $.ajax({
            url: APIURL + 'fileupload/uploadsparepartimages',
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
                    //    uploadedFiles += "<div><button type='button'  class='btn btn-block btn-info deletImage' SparePartMediaId='" + arrUpdates[i].SparePartMediaId + "'  >Delete</button></div>"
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



    function getSparePartImages(SparePartId) {
       
        $(".thumbHolder").html('')
        $(validationElem).children(".lblMessage").html('')
        $.ajax({
            type: "POST",
            url: APIURL + "SparePartmedia/getSparePartMedia",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ 'id': parseInt(SparePartId) }),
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
                    uploadedFiles += "<div><a href='" + UploadUrl + arrUpdates[i].thumbFileName + "' target='_blank'><image src='" + UploadUrl + arrUpdates[i].thumbFileName + "' style='width:100px;height:100px' /></a></div>"
                    uploadedFiles += "<div><button type='button'  class='btn btn-block btn-info deletImage' SparePartMediaId='" + arrUpdates[i].sparepartMediaId + "'  >Delete</button></div>"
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
 
        var SparePartMediaId = $(this).attr('SparePartMediaId')
       
        deleteImage(SparePartMediaId)
    })
    
    function deleteImage(SparePartMediaId) {
       
        var url = APIURL + 'SparePartmedia/remove';
        var data = '{"id":' + SparePartMediaId + '}'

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
            
            $(".deletImage[SparePartMediaId='" + SparePartMediaId + "']").parent('div').parent('div').remove();
            toastr["success"]("Image deleted successfuly.")


        });
    }

});