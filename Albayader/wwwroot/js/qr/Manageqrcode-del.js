$(document).ready(function () {
    const APIURL = $('#APIURI').val();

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
        maxFileCount: 5,
    });

  

    $('.select2').select2();

    // validation 
    $('#Saveqrcode').click(function (e) {

        $('#uploadError').text('')

        var ufiles = document.getElementById('Pictures').files

        if (ufiles.length == 0) {
            toastr["warning"]("no picture selected.")
            $('#uploadError').text('Please choose image to upload')
            return;
        }


        if ($("#qrcodeForm").valid()) {

            var validationElem = '#fielUploadValidationHolder';

            var InputElmentid = 'Pictures';

            uploadImages(InputElmentid, validationElem);

           // $('#qrcodeForm').submit();
        }
    })

    //service render recomendation
    function uploadImages(InputElmentid, validationElem) {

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

                console.log(data)
                $('#uploadedfile').val(data.fileName)
                $('#qrcodeForm').submit();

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

    $('#qrcodeForm').validate({
        rules: {
            searialno: {
                required: true,
                maxlength: 50,
            },
            ddequipment: {
                required: true,
              
            },
            model: {
            
                maxlength: 150,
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


    

    getEquipments()
    function getEquipments() {

        $("#ddequipment").html()
        $.ajax({
            type: "GET",
            url: APIURL + "data/getEquipments",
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
                $('#ddequipment').append('<option value="">Select Equipment  ...</option>')
                for (var i = 0; i < arrUpdates.length; i++) {
                    text = $.trim(arrUpdates[i].name);
                    val = arrUpdates[i].equipmentId;
                    populate(text, val, '#ddequipment');
                  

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


    
    

    function populate(text, val, controlId) {
        $(controlId).append('<option value=' + val + '>' + text + '</option>');

    }
})