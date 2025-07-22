$(document).ready(function () {

    const APIURL = $('#APIURI').val();
    const UploadUrl = $('#Uploadlocation').val();
    const _ServiceId = $('#serviceid').val()
    const jtoken = $('#utoken').val();

    const retreiveStatusId = $('#retreiveStatusId').val()

    $(".fileImage").fileinput({
        initialPreviewAsData: true,
        allowedFileExtensions: ['jpg', 'png', 'gif', 'jpeg','pdf'],
        showUpload: true,
        showCaption: false,
        maxFileSize: 4000,
        browseClass: "btn btn-primary btn-lg",
        previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
        showUploadedThumbs: false,
        showRemove: true,
        maxFileCount: 5,
    });


    $('#ddStatusAfter').select2();
    $('#Equipments1').select2();
    $('#MaterialUsed1').select2({
        placeholder: 'Select  Materials Used  ...'
    });

    $('#ddCondition1').select2({
        placeholder: 'Select Current  Condition Required  ...'
    });

    $('#ddType1').select2({
        placeholder: 'Select the Equipment Typ  ...'
    });

    $('#ddAMCType1').select2({
        placeholder: 'Select Current  AMC Required  ...'
    });

    $('#reportedDate1').datetimepicker({
        format: 'DD-MM-yyyy'

    });
    let cn = 1;
    $('body').on('click', '#AddAnotherForm', function () {
        addAnotherFormSer();
    })

    // load draft
    getServiceDetails(_ServiceId)
    function getServiceDetails(serivceId) {

        var Sdata = '{"id":' + serivceId + '}'
        $.ajax({
            type: "POST",
            url: APIURL + "service/getcorrectiveservicebyid",
            contentType: "application/json; charset=utf-8",
            data: Sdata,
            // async: false,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, status, xhr) {   // success callback function
                constract(data)
               //console.log(data)
            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                if (jqXhr.status == 401) {
                    window.location.href = 'Index';
                }
                console.log('Error: something went wronge please try again later');
            }

        }).done(function () {

            console.log('done')

        });

    }


    function constract(ServiceObject) {

        console.log("service", ServiceObject)
        for (var i = 0; i < ServiceObject.serviceDetails.length; i++) {
            if (i > 0) {
               addAnotherFormSer()
            }
           
            $("#Equipments" + (i + 1)).val(ServiceObject.serviceDetails[i].equipmentId).trigger('change');
            $("#Serial" + (i + 1)).val(ServiceObject.serviceDetails[i].serialNo);
            $("#Model" + (i + 1)).val(ServiceObject.serviceDetails[i].model);
           

           

            console.log('date', moment(moment(ServiceObject.serviceDetails[i].reportedDate, 'MM-D-YYYY')).format('DD-MM-yyyy'))
       

            IntuploadedFilesBefore = "";
            IntuploadedFilesAfter = "";

            for (var p = 0; p < ServiceObject.serviceDetails[i].servicePictures.length; p++) {

                if (ServiceObject.serviceDetails[i].servicePictures[p].pictureTypeId == 1) {
                    IntuploadedFilesBefore += "<div>"
                    IntuploadedFilesBefore += "<div class='file-preview-frame krajee-default  kv-preview-thumb'>"
                    IntuploadedFilesBefore += "<div><a href='" + UploadUrl + ServiceObject.serviceDetails[i].servicePictures[p].fileName + "' target='_blank'><image src='" + UploadUrl + ServiceObject.serviceDetails[i].servicePictures[p].fileName + "' style='width:100px;height:100px' /></a></div>"
                    IntuploadedFilesBefore += "<div><button type='button' class='btn btn-block btn-info deletImage' filename='" + ServiceObject.serviceDetails[i].servicePictures[p].fileName + "'  data-toggle='modal' data-target='#modal-delete'>Delete</button></div>"
                    IntuploadedFilesBefore += "</div>"
                    IntuploadedFilesBefore += "</div>"
                }

                if (ServiceObject.serviceDetails[i].servicePictures[p].pictureTypeId == 2) {
                    IntuploadedFilesAfter += "<div>"
                    IntuploadedFilesAfter += "<div class='file-preview-frame krajee-default  kv-preview-thumb'>"
                    IntuploadedFilesAfter += "<div><a href='" + UploadUrl + ServiceObject.serviceDetails[i].servicePictures[p].fileName + "' target='_blank'><image src='" + UploadUrl + ServiceObject.serviceDetails[i].servicePictures[p].fileName + "' style='width:100px;height:100px' /></a></div>"
                    IntuploadedFilesAfter += "<div><button type='button' class='btn btn-block btn-info deletImage' filename='" + ServiceObject.serviceDetails[i].servicePictures[p].fileName + "'  data-toggle='modal' data-target='#modal-delete'>Delete</button></div>"
                    IntuploadedFilesAfter += "</div>"
                    IntuploadedFilesAfter += "</div>"
                }

                //append
            }
            $("#PicturesBeforeFix" + (i + 1)).parent('div').parent('span').parent('div').next('div').children('div').append(IntuploadedFilesBefore)
            $("#PicturesAfterFix" + (i + 1)).parent('div').parent('span').parent('div').next('div').children('div').append(IntuploadedFilesAfter)

            var arrayused = []
            for (var u = 0; u < ServiceObject.serviceDetails[i].materialsUsed.length; u++) {
                arrayused[u] = ServiceObject.serviceDetails[i].materialsUsed[u].materialId
            }            
            console.log(i, arrayused)
            $('#MaterialUsed' + (i + 1)).val(arrayused);
            $('#MaterialUsed' + (i + 1)).trigger('change');
            $('#ServiceDetailsid' + (i + 1)).val(ServiceObject.serviceDetails[i].correctiveServiceDetailsId)

            $("#ddCondition" + (i + 1)).val(ServiceObject.serviceDetails[i].conditionId)
            $("#ddCondition" + (i + 1)).trigger('change');

            $("#ddAMCType" + (i + 1)).val(ServiceObject.serviceDetails[i].amcTypeId)
            $("#ddAMCType" + (i + 1)).trigger('change');

            $("#ddType" + (i + 1)).val(ServiceObject.serviceDetails[i].equipmentTypeId)
            $("#ddType" + (i + 1)).trigger('change');
            if (i == 0) {
                $("#problemReported" + (i + 1)).val((ServiceObject.serviceDetails[0].problemReported)?.replaceAll('<br>', '\n'));
                $("#reportedDate" + (i + 1)).val(moment(ServiceObject.serviceDetails[0].reportedDate, 'MM-DD-YYYY').format('DD-MM-yyyy'));
               
                $("#reportedBy" + (i + 1)).val((ServiceObject.serviceDetails[0].reportedBy)?.replaceAll('<br>', '\n'));
            }
          
          //  $("#servicerender").val((ServiceObject.serviceDetails[0].serviceRendered)?.replaceAll('<br>', '\n'));

        }

        $("#ddVistType").val(ServiceObject.siteVistTypeId)
        $("#ddVistType").trigger('change');       
      
        $("#ddStatusAfter").val(ServiceObject.statusAfterId)
        $("#ddStatusAfter").trigger('change');
        $("#serviceRemark").val((ServiceObject.remark)?.replaceAll('<br>', '\n'));
        $("#serviceRecommendation").val((ServiceObject.recommendation)?.replaceAll('<br>', '\n'));
        $("#rootofcuase").val((ServiceObject.rootOfCause)?.replaceAll('<br>', '\n'));
        $("#servicerender").val((ServiceObject.serviceRender)?.replaceAll('<br>', '\n'));

    

        //ServiceDetailsid1
        toastr["success"]("Service loaded successfuly.");
    }

    function addAnotherFormSer() {
       // validator.resetForm();

        var fielUploadValidationHolder = '<div class="fielUploadValidationHolder">'
            + ' <span id="uploadError" class="errorMessage uploadError"></span>'
            + ' <progress id="fileProgress" style="display: none" class="progress"></progress>'
            + ' <span id="lblMessage" class="uploadSccessMessage lblMessage"></span>'
            + '  <div id="thumbHolder" class="thumbHolder"></div>'
            + ' </div>'

        cn++;

        console.log('add', cn)      

        $('#Equipments1').select2('destroy');
        $('#MaterialUsed1').select2('destroy');
        $('#ddCondition1').select2('destroy');
        $('#ddAMCType1').select2('destroy');
        $('#ddType1').select2('destroy');

        let clone = $("#Equipment1").clone()

        clone.find('.removeForm').attr("EquId", cn)

        clone.find('#Equipments1').attr("aria-describedby", '#Equipments' + cn + '-error')

        clone.find('#Serial1').val('')
        clone.find('#MaterialUsed1').val('')
        clone.find('#ddCondition1').val('')
        clone.find('#ddAMCType1').val('')
        clone.find('#ddType1').val('')

        clone.find('#Equipment1').attr("EquId", cn)
        clone.find('#Equipment1').attr("id", "Equipment" + cn)

        clone.find('#Equipments1').attr("name", "Equipments" + cn)
        clone.find('#Equipments1').attr("id", "Equipments" + cn)

        clone.find('#Serial1').attr("name", "Serial" + cn)
        clone.find('#Serial1').attr("id", "Serial" + cn)

        clone.find('#Model1').attr("name", "Model" + cn)
        clone.find('#Model1').attr("id", "Model" + cn)

        clone.find('#scanbtn1').attr("name", "scanbtn" + cn)
        clone.find('#scanbtn1').attr("controlId", cn)
        clone.find('#scanbtn1').attr("id", "scanbtn" + cn)


        clone.find('#MaterialUsed1').attr("name", "MaterialUsed" + cn)
        clone.find('#MaterialUsed1').attr("id", "MaterialUsed" + cn)

        clone.find('#ddCondition1').attr("name", "ddCondition" + cn)
        clone.find('#ddCondition1').attr("id", "ddCondition" + cn)

        clone.find('#ddAMCType1').attr("name", "ddAMCType" + cn)
        clone.find('#ddAMCType1').attr("id", "ddAMCType" + cn)

        clone.find('#ddType1').attr("name", "ddType" + cn)
        clone.find('#ddType1').attr("id", "ddType" + cn)

        clone.find('#PicturesBeforeFix1').attr("id", "PicturesBeforeFix" + cn)
        clone.find('#PicturesAfterFix1').attr("id", "PicturesAfterFix" + cn)

        clone.find('#uploadBeforeHolder').html(' <input id="PicturesBeforeFix' + cn + '" name="PicturesBeforeFix" class="file fa-2x fileImage " type="file" multiple="true" style="height:50px;">' + fielUploadValidationHolder)
        clone.find('#uploadAftereHolder').html(' <input id="PicturesAfterFix' + cn + '" name="PicturesBeforeFix" class="file fa-2x fileImage " type="file" multiple="true" style="height:50px;">' + fielUploadValidationHolder)

       // clone.find('#ServiceDetailsid').attr("value", "")
        clone.find('#ServiceDetailsid1').attr("name", "ServiceDetailsid" + cn)
        clone.find('#ServiceDetailsid1').attr("id", "ServiceDetailsid" + cn)


        clone.appendTo('#mainEquHolder');

        // initailaize the uploader
        initFileInput("PicturesBeforeFix" + cn, 1);
        initFileInput("PicturesAfterFix" + cn, 2);


        $("#Equipments1").select2();
        $("#MaterialUsed1").select2();
        $("#ddCondition1").select2();
        $("#ddAMCType1").select2();
        $("#ddType1").select2();
       
        // $('#Equipments1').trigger('change');
        $('#Equipments' + cn).attr("required");

        $('#Equipments' + cn).select2();
        $('#MaterialUsed' + cn).select2({
            placeholder: 'Select  Materials Used  ...'
        });
        $('#MaterialUsed' + cn).val(null).trigger('change');

        $('#ddCondition' + cn).select2({
            placeholder: 'Select  Materials Used  ...'
        });

        $('#ddCondition' + cn).val(null).trigger('change');
        $('#ddAMCType' + cn).select2({
            placeholder: 'Select  Condition  ...'
        });

        $('#ddAMCType' + cn).val(null).trigger('change');
        $('#ddType' + cn).select2({
            placeholder: 'Select Equipment Type ...'
        });
        $('#ddType' + cn).val(null).trigger('change');

    }

    function initFileInput(element, type) {

        $('#' + element).fileinput('refresh',
            {
                initialPreviewAsData: true,
                allowedFileExtensions: ['jpg', 'png', 'gif', 'jpeg'],
                showUpload: true,
                showCaption: false,
                maxFileSize: 4000,
                browseClass: "btn btn-primary btn-lg",
                previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
                showUploadedThumbs: false,
                showRemove: true,
                maxFileCount: 5,

            });
        $('#' + element).attr("EquId", cn)
        $('#' + element).attr("pictureType", type)

    }



    $('body').on('click', '.removeForm', function (e) {

        deletedform = $(this);
        var EquId = $(this).attr('EquId')

        if (EquId == "1") {
            return;
        }
        // remove all form
        $('#deletedItemName').html('full form details')

        var ServiceDetailsId = $('body').find('#ServiceDetailsid' + EquId).val();
        console.log(ServiceDetailsId)
        if (ServiceDetailsId == '') {
            deletedform.parent('div').parent('div').parent('div').remove();
            cn--;
            return;
        }
        $('#deletedServiceDetailsId').val(ServiceDetailsId)
        $('#modal-details').modal('show')
        //deleteServiceDetails($(this),ServiceDetailsId)

    });

    //upload

    $('body').on('click', '#deleteServiceDetailsbtn', function () {

        deleteServiceDetails();
        //cn--;
        console.log('remove', cn)

    })


    function deleteServiceDetails() {


        ServiceDetailsId = $('#deletedServiceDetailsId').val()

        var url = APIURL + 'servicedetails/deletecorrectiveservicedetails';
        var data = '{"serviceDetailsId":' + ServiceDetailsId + '}'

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
                toastr["success"]("Equipment deleted successfuly.")

            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                alert('Error: something went wronge please try again later');
            }

        }).done(function () {
            $('#modal-details').modal('hide');
            deletedform.parent('div').parent('div').parent('div').remove()
            cn--;

        });


    }

    $('body').on('click', '.fileinput-upload-button', function () {

        $("#correctiveForm").submit(function (e) {
            return false;
        });


        if (!$('#correctiveForm').valid()) { 
            toastr["warning"]("Please select the required fields.")
            return false;

        }

        var EquId = $(this).next('div').children('input').attr('EquId')
        if ($('#Equipments' + EquId).val() == '') {
            alert('Please select Equipment before uploading any image')
            return;
        }

        var pictureType = $(this).next('div').children('input').attr('picturetype')
        var validationElem = $(this).next('div').parent('span').parent('div').next('div');
        var InputElmentid = $(this).next('div').children('input').attr('id');
            saveDetailsOnUpload(InputElmentid, validationElem, pictureType, true, EquId);


    })



    function saveDetailsOnUpload(InputElmentid, validationElem, pictureType, WithUpload, EquId) {
       
       
        
        var obj = $('body').find('#ServiceDetailsid' + EquId);

        console.log("Equid",EquId)
        console.log(obj)
       
        var Operation = ""
        if ($(obj).val() == '') {
            Operation = "addcorrective"
            ServiceDetailsId = 0;

        } else {
            // update 
            ServiceDetailsId = $(obj).val();
            console.log('id', ServiceDetailsId)
            Operation = "updatecorrective"

        }
 
        var url = APIURL + 'servicedetails/' + Operation

        // create new
        var serviceId = _ServiceId;
        var equipmentId = $("#Equipments" + EquId ).val();
        var AMCTypeId = $("#ddAMCType" + EquId).val();
        var conditionId = $("#ddCondition" + EquId).val();
        var equipmentTypeId = $("#ddType" + EquId).val();
       // var reportedDate = moment($("#reportedDate1").data('date'), 'DD-MM-yyyy').format('yyyy-mm-D');
       
        var reportedDate = moment($("#reportedDate1").val(), 'D-mm-yyyy').format('yyyy-mm-D');

        var reportedBy = $("#reportedBy1").val();
        var problemReported = $("#problemReported1").val()?.replace(/\n/g, '<br>');

        var model = $("#Model" + EquId ).val();
       // var serviceRendered = $("#servicerender").val()?.replace(/\n/g, '<br>');
        var serialNo = $("#Serial" + EquId).val();
        
        var senddata = '{"serviceId":' + serviceId + ',"correctiveServiceDetailsId":' + ServiceDetailsId + ',"equipmentId":' + equipmentId + ',"problemReported":"' + problemReported + '","conditionId":' + conditionId + ' ,"equipmentTypeId": ' + equipmentTypeId + ', "reportedDate": "' + reportedDate + '", "reportedBy": "' + reportedBy + '", "model": "' + model + '", "serialNo": "' + serialNo + '", "AMCTypeId": "' + AMCTypeId + '"} '
        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            data: senddata,
            async: false,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, status, xhr) {   // success callback function
                if (Operation == "addcorrective") {
                    $(obj).val(data.correctiveServiceDetailsId);
                    addMaterials(EquId, data.correctiveServiceDetailsId);
                    if (WithUpload) {
                        if (document.getElementById(InputElmentid).files.length > 0) {
                            uploadImages(InputElmentid, validationElem, data.correctiveServiceDetailsId, pictureType);
                        }

                    }
                } else {
                    correctiveServiceDetailsId = $(obj).val()
                    addMaterials(EquId, correctiveServiceDetailsId);
                    if (WithUpload) {
                        if (document.getElementById(InputElmentid).files.length > 0) {
                            uploadImages(InputElmentid, validationElem, correctiveServiceDetailsId, pictureType);
                        }
                    }
                }

            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                if (jqXhr.status == 401) {
                    window.location.href = 'Index';
                    alert(' Your login session expired, Please login again.');
                    return;
                }
                alert('Error: something went wronge please try again later');
            }

        }).done(function () {

            console.log('done')

        });

    }


    function uploadImages(InputElmentid, validationElem, ServiceDetailsId, pictureTypeId) {

        var files = document.getElementById(InputElmentid).files
        var formData = new FormData();

        // Loop through files
        for (var i = 0; i < files.length; i++) {
            var file = files[i];
            formData.append("files", file);

        }
        $('#SaveDraft').attr('disabled', true);
        $('#SaveAndContinue').attr('disabled', true);

        formData.append("correctiveServiceDetailsId", ServiceDetailsId);
        formData.append("pictureTypeId", pictureTypeId);
        console.log(formData)
        console.log('type', pictureTypeId)
        $.ajax({
            url: APIURL + 'fileupload/uploadserviceimagescorrective',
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

                    let uploadedFiles = "";
                    for (var i = 0; i < arrUpdates.length; i++) {
                        uploadedFiles += "<div>"
                        uploadedFiles += "<div class='file-preview-frame krajee-default  kv-preview-thumb'>"
                        uploadedFiles += "<div><a href='" + UploadUrl + arrUpdates[i] + "' target='_blank'><image src='" + UploadUrl + arrUpdates[i] + "' style='width:100px;height:100px' /></a></div>"
                        uploadedFiles += "<div><button type='button' class='btn btn-block btn-info deletImage' filename='" + arrUpdates[i] + "'  data-toggle='modal' data-target='#modal-delete'>Delete</button></div>"
                        uploadedFiles += "</div>"
                        uploadedFiles += "</div>"

                    }

                    $(validationElem).children(".thumbHolder").append(uploadedFiles)
                    console.log(uploadedFiles)
                    toastr["success"]("Picture uploaded successfuly.")
                } else {

                    $(validationElem).children('.uploadError').html('Some Thing went wrong, please contact the administrator')
                }
                $('#SaveDraft').attr('disabled', false);
                $('#SaveAndContinue').attr('disabled', false);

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




    function addMaterials(EquId, ServiceDetailsId) {

        var url = APIURL + 'servicedetails/addCorrectiveMaterial';

      
        var selectedMaterialUsed = $('#MaterialUsed' + EquId).select2('data')
        var MaterialUsed = []
        if (selectedMaterialUsed.length > 0) {
            for (var i = 0; i < selectedMaterialUsed.length; i++) {
                MaterialUsed[i] = parseInt(selectedMaterialUsed[i].id);
            }
        }

       
        var sendReqData = '{"serviceDetailsId":' + ServiceDetailsId + ',"materialUsed":' + JSON.stringify(MaterialUsed) + '}'

        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            data: sendReqData,
            async: false,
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
                }
                alert('Error: something went wronge please try again later');
            }
        }).done(function () {
            console.log('done')
        });

    }



    //



    // delete 
    $('body').on('click', '.deletImage', function () {
        var image = $(this).attr('filename')
        $('#DeleteImageBtn').attr('fileName', image)
        $('#deletedItemName').html('')
    })

    $('body').on('click', '#DeleteImageBtn', function () {
        var image = $(this).attr('filename');
        deleteImage(image);
    })
    function deleteImage(image) {

        var url = APIURL + 'servicedetails/deleteimage';
        var data = '{"image":"' + image + '"}'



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
                    alert(' Your login session expired, Please login again.');
                    return;
                }
                alert('Error: something went wronge please try again later');
            }

        }).done(function () {
            $('#Closedelete').click();
            $(".deletImage[filename='" + image + "']").parent('div').parent('div').remove();
            toastr["success"]("Image deleted successfuly.")


        });
    }


    $("#ddStatusAfter").on('change', function () {
        if (!$("#ddStatusAfter").val()) {

            $('#stsAfter').text('This field is required.')

        } else {
            $('#stsAfter').text('')

        }

    })


    $('#SaveDraft').click(function () {

        var validation = true;
        if ($("#correctiveForm").valid()) {

            for (i = 1; i <= cn; i++) {
                if ($("#PicturesAfterFix" + i)[0].files[0] != null || $("#PicturesBeforeFix" + i)[0].files[0] != null) {

                    alert('Please upload or remove the selected picture before save')
                    validation = false;
                    e.preventDefault();
                    return;
                }
            }

            if (validation) {
                for (i = 1; i <= cn; i++) {
                    SaveService(i)
                }
                updateStatus(retreiveStatusId)
                //toastr["success"]("Service saved successfuly as Draft.")
            }

        }

    })

    function SaveService(EquId) {

        var obj = $('body').find('#ServiceDetailsid' + EquId);

        var Operation = ""
        if ($(obj).val() == '') {
            Operation = "addcorrective"
            ServiceDetailsId = 0;

        } else {
            // update 
            ServiceDetailsId = $(obj).val();
            console.log('id', ServiceDetailsId)
            Operation = "updatecorrective"

        }

        var url = APIURL + 'servicedetails/' + Operation

        // create new
        var serviceId = _ServiceId;
        var equipmentId = $("#Equipments" + EquId).val();
        var AMCTypeId = $("#ddAMCType" + EquId).val();
        var conditionId = $("#ddCondition" + EquId).val();
        var equipmentTypeId = $("#ddType" + EquId).val();
        var reportedDate = moment($("#reportedDate1").val(), 'D-mm-yyyy').format('yyyy-mm-D');

        var reportedBy = $("#reportedBy1").val();
        var problemReported = $("#problemReported1").val()?.replace(/\n/g, '<br>');

        var model = $("#Model" + EquId).val();
      //  var serviceRendered = $("#servicerender").val()?.replace(/\n/g, '<br>');
        var serialNo = $("#Serial" + EquId).val();

        var senddata = '{"serviceId":' + serviceId + ',"correctiveServiceDetailsId":' + ServiceDetailsId + ',"equipmentId":' + equipmentId + ',"problemReported":"' + problemReported + '","conditionId":' + conditionId + ' ,"equipmentTypeId": ' + equipmentTypeId + ', "reportedDate": "' + reportedDate + '", "reportedBy": "' + reportedBy + '", "model": "' + model + '", "serialNo": "' + serialNo + '", "AMCTypeId": "' + AMCTypeId + '"} '
        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            data: senddata,
            async: false,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, status, xhr) {   // success callback function
                if (Operation == "addcorrective") {
                    $(obj).val(data.correctiveServiceDetailsId);
                    addMaterials(EquId, data.correctiveServiceDetailsId);
                   
                } else {
                    correctiveServiceDetailsId = $(obj).val()
                    addMaterials(EquId, correctiveServiceDetailsId);
                   
                }

            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                if (jqXhr.status == 401) {
                    window.location.href = 'Index';
                    alert(' Your login session expired, Please login again.');
                    return;
                }
                alert('Error: something went wronge please try again later');
            }

        }).done(function () {

            console.log('done')

        });

    }


    $('#SaveAndContinue').click(function () {

        var validation = true;
        if ($("#correctiveForm").valid()) {

            for (i = 1; i <= cn; i++) {
                if ($("#PicturesAfterFix" + i)[0].files[0] != null || $("#PicturesBeforeFix" + i)[0].files[0] != null) {

                    alert('Please upload or remove the selected picture before save')
                    validation = false;
                    e.preventDefault();
                    return;
                }
            }

            if (validation) {
                for (i = 1; i <= cn; i++) {
                    SaveService(i)
                }
                updateStatus(4)
            }

        }

    })


    function updateStatus(statusId) {

       
        var remark = $('#serviceRemark').val()?.replace(/\n/g, '<br>')
        var recomendation = $('#serviceRecommendation').val()?.replace(/\n/g, '<br>');
        var rootOfCause = $('#rootofcuase').val()?.replace(/\n/g, '<br>');

        var url = APIURL + 'service/updatestatus'
        var statusAfterId = $('#ddStatusAfter').val()
        var siteVistTypeId = $('#ddVistType').val()
        var serviceRender = $("#servicerender").val()?.replace(/\n/g, '<br>');
        var serviceType = 2;

        var senddata = '{"serviceId":' + _ServiceId + ',"serviceType":' + serviceType + ',"statusId":' + statusId + ',"remark":"' + remark + '","recommendation":"' + recomendation + '","rootOfCause":"' + rootOfCause + '","statusAfterId":' + statusAfterId + ',"siteVistTypeId":' + siteVistTypeId + ',"serviceRender":"' + serviceRender +'"}'

        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            data: senddata,
            async: false,
            headers: {

                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, status, xhr) {   // success callback function

                if (retreiveStatusId == '5') {
                    window.location.href = "Reports";
                } else {
                    window.location.href = "publish";
                }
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
            toastr["success"]("Service saved successfuly.")
            console.log('done')

        });
    }


    $('#cancelbtn').click(function () {
        if (retreiveStatusId == '5') {
            window.location.href = "Reports";
        } else {
            window.location.href = "publish";
        }

    })


    $('#correctiveForm').validate({
        rules: {
            ddVistType: {
                required: true,
      
            },
         
         
            reportedBy1: {
                required: true,
                maxlength: 50,
            },
            reportedDate1: {
                required: true,
            },
           
            Model: {
                maxlength: 50,
            },
            Serial: {
                maxlength: 50,
            },
            tel: {
                digits: true,
                minlength: 10,
                maxlength: 15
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



});
