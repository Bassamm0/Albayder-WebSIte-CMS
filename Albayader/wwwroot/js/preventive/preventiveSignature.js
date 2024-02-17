$(document).ready(function () {
    const APIURL = $('#APIURI').val();
    const UploadUrl = $('#Uploadlocation').val();
    const _ServiceId = $('#serviceid').val()
    const jtoken = $('#utoken').val();
    var validationElem = '#fielUploadValidationHolder';

    var InputElmentid = 'Pictures';

    for (var i = 1; i < parseInt($('#galleryCount').val())+1; i++) {
        var elemId = 'gallery{' + i + '}';
        touchTouch(document.getElementById(elemId).querySelectorAll('.magnifier'));
       

    }
    //light box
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
        maxFileCount: 5,
    });


    $('#SaveAndComplete').attr('disabled', true);
    $('.js-signature').jqSignature({width: 400,height:250});
    $('#CleanSignature').click(function () {

        $('.js-signature').jqSignature('clearCanvas');
        $('#SaveAndComplete').attr('disabled', true);

    })

    $('#SaveAndComplete').click(function () {
        if ($("#ClientSignatureForm").valid()) {

            $('#uploadError').text('')

            var ufiles = document.getElementById('Pictures').files

            if (ufiles.length == 0) {
                toastr["warning"]("no picture id selected.")
                $('#uploadError').text('Please choose id picture to upload')
                return;
            }


            var signatureB64 = $('.js-signature').jqSignature('getDataURL');
           
            uploadImages(InputElmentid, validationElem, signatureB64)

            
        }
    })
    $('.js-signature').on('jq.signature.changed', function () {
        $('#SaveAndComplete').attr('disabled', false);
    });

    function uploadImages(InputElmentid, validationElem, signatureB64) {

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


        $.ajax({
            url: APIURL + 'aws/uploadimage',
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


                $('#uploadedfile').val(data.fileName)
               
                completeService(signatureB64, data.fileName)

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


    function completeService(signatureB64,fileName) {


        var clientName = $('#ClientName').val();
        var clientFeedback = $('#clientFeedback').val().replace(/\n/g, '<br>');;
        var SupervisourMobile = $('#ClientMobile').val();
        var SupervisourDesignation = $('#ClientDesignation').val();
        var SupervisourIdCopy = fileName
        var url = APIURL + 'service/clientsignature';
        var data = '{"serviceId":' + _ServiceId + ',"supervisourSignature":"' + signatureB64 + '","supervisourName":"' + clientName + '","supervisourFeedback":"' + clientFeedback + '","SupervisourMobile":"' + SupervisourMobile + '","SupervisourDesignation":"' + SupervisourDesignation + '","SupervisourIdCopy":"' + SupervisourIdCopy + '"}'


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
               

              
            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                if (jqXhr.status == 401) {
                    window.location.href = 'Index';
                    alert(' Your login session expired, Please login again.');
                    return;
                } else {
                    alert('Error: something went wronge please try again later');

                }
            }

        }).done(function () {
            //$('#modal-delete').modal('hide');
            //$(".deletImage[filename='" + image + "']").parent('div').parent('div').remove();
            toastr["success"]("Service signed by client successfuly.")
   
            window.location.href = " serviceComplet?ServiceId=" + _ServiceId;
        });

    }

   



    $('#ClientSignatureForm').validate({
        rules: {
            ClientName: {
                required: true,
                maxlength: 50,
                minlength: 3,
            },
            clientFeedback: {
               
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