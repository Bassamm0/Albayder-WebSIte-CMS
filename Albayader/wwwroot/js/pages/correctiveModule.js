document.addEventListener('DOMContentLoaded', () => {
    const _VerificationToken=$('input:hidden[name="__RequestVerificationToken"]').val()
    const APIURL = document.getElementById('APIURI').value;
    const _ServiceId =parseInt(document.getElementById('serviceid').value) ;
    const jtoken = document.getElementById('utoken').value;
    const _sMode = document.getElementById('sMode').value;
    const retreiveStatusId = document.getElementById('retreiveStatusId').value;
    const Uploadlocation = document.getElementById('Uploadlocation').value;
     
    let cn = 1;
    // Initialize file inputs
    $(".fileImage").fileinput({
        initialPreviewAsData: true,
        allowedFileExtensions: ['jpg', 'png', 'gif', 'jpeg', 'pdf'],
        showUpload: true,
        showCaption: false,
        maxFileSize: 4000,
        browseClass: "btn btn-primary btn-lg",
        previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
        showUploadedThumbs: false,
        showRemove: true,
        maxFileCount: 5,
    });

    // Initialize select2 elements
    $('#ddStatusAfter').select2();
    $('#Equipments1').select2();
    $('#MaterialUsed1').select2({
        placeholder: window.i18n?._Select_Materials_Used
    });

    $('#ddCondition1').select2({
        placeholder:  window.i18n?._Select_Condition
    });

    $('#ddType1').select2({
        placeholder: window.i18n?._Select_Equipment_Type
    });

    $('#ddAMCType1').select2({
        placeholder: window.i18n?._Select_AMC_Type
    });

    $('#reportedDate1').datetimepicker({
        format: 'DD-MM-yyyy'
    });

    

    // Event listeners
    $(document)
        .on('click', '#AddAnotherForm', addAnotherFormSer)
        .on('click', '.removeForm', handleRemoveForm)
        .on('click', '#deleteServiceDetailsbtn', deleteServiceDetails)
        .on('click', '.fileinput-upload-button', handleFileUpload)
        .on('click', '.deletImage', handleDeleteImage)
        .on('click', '#DeleteImageBtn', deleteImage);
    $('#ddStatusAfter').on('change', handleStatusChange);
    $('#SaveDraft').on('click', saveDraft);
    $('#SaveAndContinue').on('click', saveAndContinue);

    // Load draft
    getServiceDetails(_ServiceId);

    async function getServiceDetails(serviceId) {
        const Sdata = JSON.stringify({ id:parseInt(serviceId) });
        try {
            const response = await $.ajax({
                type: "POST",
                url: `${APIURL}aws/getcorrectiveservicebyid`,
                contentType: "application/json; charset=utf-8",
                data: Sdata,
                headers: {
                     RequestVerificationToken:
                    _VerificationToken,
                    Authorization: `Bearer ${jtoken}`,
                }
            });
           
            construct(response);
        } catch (error) {
            if (error.status === 401) {
                window.location.href = 'Index';
            }
             alert(error);
            
            console.error('Error: something went wrong please try again later');
        }
    }

    function construct(ServiceObject) {
        console.log("service", ServiceObject);
        
        ServiceObject.serviceDetails.forEach((detail, i) => {
            if (i > 0) {
                addAnotherFormSer();
            }
            
            $(`#Equipments${i+1}`).val(detail.equipmentId).trigger('change');
            $(`#Serial${i+1}`).val(detail.serialNo);
            $(`#Model${i+1}`).val(detail.model);

            let IntuploadedFilesBefore = "";
            let IntuploadedFilesAfter = "";

            detail.servicePictures.forEach(picture => {
                if (picture.pictureTypeId === 1) {
                    IntuploadedFilesBefore += `
                        <div>
                            <div class='file-preview-frame krajee-default kv-preview-thumb'>
                                <div>
                                    <a href='${Uploadlocation}${picture.fileName}' target='_blank'>
                                        <img src='${Uploadlocation}${picture.fileName}' style='width:100px;height:100px' />
                                    </a>
                                </div>
                                <div>
                                    <button type='button' class='btn btn-block btn-info deletImage' filename='${picture.fileName}' data-toggle='modal' data-target='#modal-delete'>
                                        ${window.i18n?._Delete}
                                    </button>
                                </div>
                            </div>
                        </div>`;
                }

                if (picture.pictureTypeId === 2) {
                    IntuploadedFilesAfter += `
                        <div>
                            <div class='file-preview-frame krajee-default kv-preview-thumb'>
                                <div>
                                    <a href='${Uploadlocation}${picture.fileName}' target='_blank'>
                                        <img src='${Uploadlocation}${picture.fileName}' style='width:100px;height:100px' />
                                    </a>
                                </div>
                                <div>
                                    <button type='button' class='btn btn-block btn-info deletImage' filename='${picture.fileName}' data-toggle='modal' data-target='#modal-delete'>
                                        ${window.i18n?._Delete}
                                    </button>
                                </div>
                            </div>
                        </div>`;
                }
            });

            $(`#PicturesBeforeFix${i+1}`).parent('div').parent('span').parent('div').next('div').children('div').append(IntuploadedFilesBefore);
            $(`#PicturesAfterFix${i+1}`).parent('div').parent('span').parent('div').next('div').children('div').append(IntuploadedFilesAfter);

            const arrayused = detail.materialsUsed.map(material => material.materialId);
            $(`#MaterialUsed${i+1}`).val(arrayused).trigger('change');
            $(`#ServiceDetailsid${i+1}`).val(detail.correctiveServiceDetailsId);

            $(`#ddCondition${i+1}`).val(detail.conditionId).trigger('change');
            $(`#ddAMCType${i+1}`).val(detail.amcTypeId).trigger('change');
            $(`#ddType${i+1}`).val(detail.equipmentTypeId).trigger('change');

            if (i === 0) {
                $(`#problemReported${i+1}`).val(detail.problemReported?.replaceAll('<br>', '\n'));
                $(`#reportedDate${i+1}`).val(moment(detail.reportedDate, 'MM-DD-YYYY').format('DD-MM-yyyy'));
                $(`#reportedBy${i+1}`).val(detail.reportedBy?.replaceAll('<br>', '\n'));
            }
        });

        $("#ddVistType").val(ServiceObject.siteVistTypeId).trigger('change');
        $("#ddStatusAfter").val(ServiceObject.statusAfterId).trigger('change');
        $("#serviceRemark").val(ServiceObject.remark?.replaceAll('<br>', '\n'));
        $("#serviceRecommendation").val(ServiceObject.recommendation?.replaceAll('<br>', '\n'));
        $("#rootofcuase").val(ServiceObject.rootOfCause?.replaceAll('<br>', '\n'));
        $("#servicerender").val(ServiceObject.serviceRender?.replaceAll('<br>', '\n'));

       toastr.success(window.i18n?._Service_loaded_successfully);
    }

    function addAnotherFormSer() {
        cn++;
        $('#Equipments1, #MaterialUsed1, #ddCondition1, #ddAMCType1, #ddType1').select2('destroy');

        const fielUploadValidationHolder = `
            <div class="fielUploadValidationHolder">
                <span id="uploadError" class="errorMessage uploadError"></span>
                <progress id="fileProgress" style="display: none" class="progress"></progress>
                <span id="lblMessage" class="uploadSccessMessage lblMessage"></span>
                <div id="thumbHolder" class="thumbHolder"></div>
            </div>`;

        const clone = $("#Equipment1").clone();

        clone.find('.removeForm').attr("EquId", cn);
        clone.find('#Equipments1').attr("aria-describedby", `#Equipments${cn}-error`);
        
        ['Model', 'Serial', 'MaterialUsed', 'ddCondition', 'ddAMCType', 'ddType'].forEach(field => {
            clone.find(`#${field}1`).val('');
        });

        clone.find('#Equipment1').attr("EquId", cn).attr("id", `Equipment${cn}`);
        
        const fields = [
            { old: 'Equipments1', new: `Equipments${cn}` },
            { old: 'Serial1', new: `Serial${cn}` },
            { old: 'Model1', new: `Model${cn}` },
            { old: 'scanbtn1', new: `scanbtn${cn}` },
            { old: 'MaterialUsed1', new: `MaterialUsed${cn}` },
            { old: 'ddCondition1', new: `ddCondition${cn}` },
            { old: 'ddAMCType1', new: `ddAMCType${cn}` },
            { old: 'ddType1', new: `ddType${cn}` },
            { old: 'ServiceDetailsid1', new: `ServiceDetailsid${cn}` }
        ];

        fields.forEach(field => {
            clone.find(`#${field.old}`)
                .attr("name", field.new)
                .attr("id", field.new);
        });

        clone.find('#uploadBeforeHolder').html(`
            <input id="PicturesBeforeFix${cn}" name="PicturesBeforeFix" class="file fa-2x fileImage" type="file" multiple="true" style="height:50px;">
            ${fielUploadValidationHolder}`);
            
        clone.find('#uploadAftereHolder').html(`
            <input id="PicturesAfterFix${cn}" name="PicturesBeforeFix" class="file fa-2x fileImage" type="file" multiple="true" style="height:50px;">
            ${fielUploadValidationHolder}`);

        clone.find('#ServiceDetailsid'+ cn).attr("value", "")
        clone.find('#ServiceDetailsid1').attr("value", "")
        clone.find('#ServiceDetailsid1').attr("name", "ServiceDetailsid" + cn)
        clone.find('#ServiceDetailsid1').attr("id", "ServiceDetailsid" + cn)

        //clone.find('#ServiceDetailsid1').attr("value", "").attr("name", `ServiceDetailsid${cn}`).attr("id", `ServiceDetailsid${cn}`);
        clone.appendTo('#mainEquHolder');

        // Initialize file inputs
        initFileInput(`PicturesBeforeFix${cn}`, 1);
        initFileInput(`PicturesAfterFix${cn}`, 2);

        // Reinitialize select2 elements
        $('#Equipments1, #MaterialUsed1, #ddCondition1, #ddAMCType1, #ddType1').select2();
        $(`#Equipments${cn}`).attr("required", true).select2();
        
        $(`#MaterialUsed${cn}`).select2({
            placeholder: window.i18n?._Select_Materials_Used
        }).val(null).trigger('change');
        
        $(`#ddCondition${cn}`).select2({
             placeholder: window.i18n?._Select_Condition
        }).val(null).trigger('change');
        
        $(`#ddAMCType${cn}`).select2({
            placeholder: window.i18n?._Select_AMC_Type
        }).val(null).trigger('change');
        
        $(`#ddType${cn}`).select2({
            placeholder: window.i18n?._Select_Equipment_Type
        }).val(null).trigger('change');
    }

    function initFileInput(element, type) {
        $(`#${element}`).fileinput('refresh', {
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
        }).attr("EquId", cn).attr("pictureType", type);
    }
 let $deletedform;
    function handleRemoveForm(e) {
        e.preventDefault();
         $deletedform = $(this);
        const EquId = $deletedform.attr('EquId');

        if (EquId === "1") {
            return;
        }

        const ServiceDetailsId = document.getElementById(`ServiceDetailsid${EquId}`).value;
        if (!ServiceDetailsId) {
            $deletedform.parent('div').parent('div').parent('div').remove();
           
            cn--;
            return;
        }

        document.getElementById('deletedItemName').textContent = 'full form details';
        document.getElementById('deletedServiceDetailsId').value = ServiceDetailsId;
        $('#modal-details').modal('show');
    }

    async function deleteServiceDetails() {
        const ServiceDetailsId = document.getElementById('deletedServiceDetailsId').value;
        const url = `${APIURL}servicedetails/deletecorrectiveservicedetails`;
        const data = JSON.stringify({ serviceDetailsId:parseInt(ServiceDetailsId) });

        try {
            await $.ajax({
                type: "POST",
                url: url,
                contentType: "application/json; charset=utf-8",
                data: data,
                headers: {
                    RequestVerificationToken: _VerificationToken,
                    Authorization: `Bearer ${jtoken}`,
                }
            });
            
            toastr.success(window.i18n?._Equipment_deleted_successfully);
            $('#modal-details').modal('hide');
            $deletedform.parent('div').parent('div').parent('div').remove()
           
            cn--;
        } catch (error) {
            alert('error tray again later');
        }
    }

    function handleFileUpload(e) {
        $("#correctiveForm").submit(e => false);

        if (!$('#correctiveForm').valid()) {
            toastr.warning(window.i18n?._Please_select_the_required_fields);
            return false;
        }

        const EquId = e.currentTarget.nextElementSibling.querySelector('input').getAttribute('EquId');
        if (!document.getElementById(`Equipments${EquId}`).value) {
            alert(window.i18n?._Please_select_equipment_before_image_upload);
            return;
        }

        const pictureType = e.currentTarget.nextElementSibling.querySelector('input').getAttribute('picturetype');
        const validationElem = e.currentTarget.nextElementSibling.parentElement.parentElement.nextElementSibling;
        const InputElmentid = e.currentTarget.nextElementSibling.querySelector('input').id;
        
        saveDetailsOnUpload(InputElmentid, validationElem, pictureType, true, EquId);
    }

    async function saveDetailsOnUpload(InputElmentid, validationElem, pictureType, WithUpload, EquId) {
        const obj = document.getElementById(`ServiceDetailsid${EquId}`);
        let Operation = "";
        let ServiceDetailsId = 0;

        if (!obj.value) {
            Operation = "addcorrective";
        } else {
            Operation = "updatecorrective";
            ServiceDetailsId = obj.value;
        }

        const url = `${APIURL}servicedetails/${Operation}`;
        const serviceId = _ServiceId;
        const equipmentId = document.getElementById(`Equipments${EquId}`).value;
        const AMCTypeId = document.getElementById(`ddAMCType${EquId}`).value;
        const conditionId = document.getElementById(`ddCondition${EquId}`).value;
        const equipmentTypeId = document.getElementById(`ddType${EquId}`).value;
        const reportedDate = moment(document.getElementById('reportedDate1').value, 'D-mm-yyyy').format('yyyy-mm-D');
        const reportedBy = document.getElementById('reportedBy1').value;
        const problemReported = document.getElementById('problemReported1').value?.replace(/\n/g, '<br>');
        const model = document.getElementById(`Model${EquId}`).value;
        const serialNo = document.getElementById(`Serial${EquId}`).value;

        const senddata = JSON.stringify({
            serviceId,
            correctiveServiceDetailsId: ServiceDetailsId,
            equipmentId,
            problemReported,
            conditionId,
            equipmentTypeId,
            reportedDate,
            reportedBy,
            model,
            serialNo,
            AMCTypeId
        });

        try {
            const data = await $.ajax({
                type: "POST",
                url: url,
                contentType: "application/json; charset=utf-8",
                data: senddata,
                async: false,
                headers: {
                    RequestVerificationToken: _VerificationToken,
                    Authorization: `Bearer ${jtoken}`,
                }
            });

            if (Operation === "addcorrective") {
                obj.value = data.correctiveServiceDetailsId;
                addMaterials(EquId, data.correctiveServiceDetailsId);
                if (WithUpload && document.getElementById(InputElmentid).files.length > 0) {
                    uploadImages(InputElmentid, validationElem, data.correctiveServiceDetailsId, pictureType);
                }
            } else {
                const correctiveServiceDetailsId = obj.value;
                addMaterials(EquId, correctiveServiceDetailsId);
                if (WithUpload && document.getElementById(InputElmentid).files.length > 0) {
                    uploadImages(InputElmentid, validationElem, correctiveServiceDetailsId, pictureType);
                }
            }
        } catch (error) {
            if (error.status === 401) {
                window.location.href = 'Index';
                alert('Your login session expired, Please login again.');
                return;
            }
            alert('Error: something went wrong please try again later');
        }
    }

    async function uploadImages(InputElmentid, validationElem, ServiceDetailsId, pictureTypeId) {
        const files = document.getElementById(InputElmentid).files;
        const formData = new FormData();

        for (let i = 0; i < files.length; i++) {
            formData.append("files", files[i]);
        }

        formData.append("correctiveServiceDetailsId", ServiceDetailsId);
        formData.append("pictureTypeId", pictureTypeId);

        $('#SaveDraft, #SaveAndContinue').attr('disabled', true);

        try {
            const data = await $.ajax({
                url: `${APIURL}aws/uploadserviceimagescorrective`,
                type: 'POST',
                data: formData,
                cache: false,
                contentType: false,
                processData: false,
                headers: {
                    RequestVerificationToken: _VerificationToken,
                    Authorization: `Bearer ${jtoken}`,
                },
                xhr: function() {
                    const fileXhr = $.ajaxSettings.xhr();
                    if (fileXhr.upload) {
                        $(validationElem).find(".progress").show();
                        fileXhr.upload.addEventListener("progress", function(e) {
                            if (e.lengthComputable) {
                                $(validationElem).find("progress").attr({
                                    value: e.loaded,
                                    max: e.total
                                });
                            }
                        }, false);
                    }
                    return fileXhr;
                }
            });

            const arrUpdates = typeof data === 'string' ? JSON.parse(data) : data;
            if (arrUpdates.length > 0) {
                $(validationElem).find(".progress").hide();
                $(validationElem).find(".lblMessage").html(`<b>${files.length}</b> files has been uploaded successfully.`);
                $(validationElem).find(".uploadError").html('');
                $('.fileImage').fileinput('clear');

                let uploadedFiles = "";
                arrUpdates.forEach(file => {
                    uploadedFiles += `
                        <div>
                            <div class='file-preview-frame krajee-default kv-preview-thumb'>
                                <div>
                                    <a href='${file.url}' target='_blank'>
                                        <img src='${file.url}' style='width:100px;height:100px' />
                                    </a>
                                </div>
                                <div>
                                    <button type='button' class='btn btn-block btn-info deletImage' filename='${file.fileName}' data-toggle='modal' data-target='#modal-delete'>
                                        Delete
                                    </button>
                                </div>
                            </div>
                        </div>`;
                });

                $(validationElem).find(".thumbHolder").append(uploadedFiles);
                 toastr.success(window.i18n?._Picture_has_been_uploaded_successfully);
            } else {
                $(validationElem).find('.uploadError').html('Something went wrong, please contact the administrator');
            }
        } catch (error) {
            console.error(error);
        } finally {
            $('#SaveDraft, #SaveAndContinue').attr('disabled', false);
        }
    }

    async function addMaterials(EquId, ServiceDetailsId) {
        const url = `${APIURL}servicedetails/addCorrectiveMaterial`;
        const selectedMaterialUsed = $(`#MaterialUsed${EquId}`).select2('data');
        const MaterialUsed = selectedMaterialUsed.map(material => parseInt(material.id));
        const sendReqData = JSON.stringify({ serviceDetailsId: ServiceDetailsId, materialUsed: MaterialUsed });

        try {
            await $.ajax({
                type: "POST",
                url: url,
                contentType: "application/json; charset=utf-8",
                data: sendReqData,
                async: false,
                headers: {
                    RequestVerificationToken: _VerificationToken,
                    Authorization: `Bearer ${jtoken}`,
                }
            });
        } catch (error) {
            if (error.status === 401) {
                window.location.href = 'Index';
                alert('Your login session expired, Please login again.');
                return;
            }
            alert('Error: something went wrong please try again later');
        }
    }

    function handleDeleteImage(e) {
        const image = e.currentTarget.getAttribute('filename');
        document.getElementById('DeleteImageBtn').setAttribute('fileName', image);
        document.getElementById('deletedItemName').textContent = '';
    }

    async function deleteImage() {
        const image = document.getElementById('DeleteImageBtn').getAttribute('filename');
        const url = `${APIURL}aws/deleteimage`;
        const data = JSON.stringify({ image });

        try {
            await $.ajax({
                type: "POST",
                url: url,
                contentType: "application/json; charset=utf-8",
                data: data,
                headers: {
                    RequestVerificationToken: _VerificationToken,
                    Authorization: `Bearer ${jtoken}`,
                }
            });

            $('#Closedelete').click();
            document.querySelector(`.deletImage[filename="${image}"]`).parentElement.parentElement.remove();
             toastr.success(window.i18n._Image_deleted_successfully);
        } catch (error) {
            if (error.status === 401) {
                window.location.href = 'Index';
                alert('Your login session expired, Please login again.');
                return;
            }
            alert('Error: something went wrong please try again later');
        }
    }

    function handleStatusChange() {
        if (!this.value) {
            document.getElementById('stsAfter').textContent = 'This field is required.';
        } else {
            document.getElementById('stsAfter').textContent = '';
        }
    }

    function saveDraft() {
        if ($("#correctiveForm").valid()) {
            for (let i = 1; i <= cn; i++) {
                if ($(`#PicturesAfterFix${i}`)[0].files[0] || $(`#PicturesBeforeFix${i}`)[0].files[0]) {
                   toastr.warning(window.i18n?._Please_upload_or_remove_the_selected_picture_before_save);
                    return;
                }
            }

            for (let i = 1; i <= cn; i++) {
                SaveService(i);
            }
            if(_sMode === "Update") {
                 updateStatus(parseInt(retreiveStatusId))
            }else{
                 updateStatus(3);

            }
        }
    }

    async function SaveService(EquId) {
        const obj = document.getElementById(`ServiceDetailsid${EquId}`);
        let Operation = "";
        let ServiceDetailsId = 0;

        if (!obj.value) {
            Operation = "addcorrective";
        } else {
            Operation = "updatecorrective";
            ServiceDetailsId = obj.value;
        }

        const url = `${APIURL}servicedetails/${Operation}`;
        const serviceId = _ServiceId;
        const equipmentId = document.getElementById(`Equipments${EquId}`).value;
        const AMCTypeId = document.getElementById(`ddAMCType${EquId}`).value;
        const conditionId = document.getElementById(`ddCondition${EquId}`).value;
        const equipmentTypeId = document.getElementById(`ddType${EquId}`).value;
        const reportedDate = moment(document.getElementById('reportedDate1').value, 'D-mm-yyyy').format('yyyy-mm-D');
        const reportedBy = document.getElementById('reportedBy1').value;
        const problemReported = document.getElementById('problemReported1').value?.replace(/\n/g, '<br>');
        const model = document.getElementById(`Model${EquId}`).value;
        const serialNo = document.getElementById(`Serial${EquId}`).value;

        const senddata = JSON.stringify({
            serviceId,
            correctiveServiceDetailsId: ServiceDetailsId,
            equipmentId,
            problemReported,
            conditionId,
            equipmentTypeId,
            reportedDate,
            reportedBy,
            model,
            serialNo,
            AMCTypeId
        });

        try {
            const data = await $.ajax({
                type: "POST",
                url: url,
                contentType: "application/json; charset=utf-8",
                data: senddata,
                async: false,
                headers: {
                    RequestVerificationToken: _VerificationToken,
                    Authorization: `Bearer ${jtoken}`,
                }
            });

            if (Operation === "addcorrective") {
                obj.value = data.correctiveServiceDetailsId;
                addMaterials(EquId, data.correctiveServiceDetailsId);
            } else {
                const correctiveServiceDetailsId = obj.value;
                addMaterials(EquId, correctiveServiceDetailsId);
            }
        } catch (error) {
            if (error.status === 401) {
                window.location.href = 'Index';
                alert('Your login session expired, Please login again.');
                return;
            }
            alert('Error: something went wrong please try again later');
        }
    }

    function saveAndContinue() {
        if ($("#correctiveForm").valid()) {
            for (let i = 1; i <= cn; i++) {
                if ($(`#PicturesAfterFix${i}`)[0].files[0] || $(`#PicturesBeforeFix${i}`)[0].files[0]) {
                     alert(window.i18n?._Please_upload_or_remove_the_selected_picture_before_save);
                    return;
                }
            }

            for (let i = 1; i <= cn; i++) {
                SaveService(i);
            }
            updateStatus(4);
        }
    }

    async function updateStatus(statusId) {
        const remark = document.getElementById('serviceRemark').value?.replace(/\n/g, '<br>');
        const recomendation = document.getElementById('serviceRecommendation').value?.replace(/\n/g, '<br>');
        const rootOfCause = document.getElementById('rootofcuase').value?.replace(/\n/g, '<br>');
        const url = `${APIURL}service/updatestatus`;
        const statusAfterId = parseInt(document.getElementById('ddStatusAfter').value);
        const siteVistTypeId = parseInt(document.getElementById('ddVistType').value);
        const serviceRender = document.getElementById('servicerender').value?.replace(/\n/g, '<br>');
        const serviceType = 2;

        const senddata = JSON.stringify({
            serviceId: _ServiceId,
            serviceType,
            statusId,
            remark,
            recommendation: recomendation,
            rootOfCause,
            statusAfterId,
            siteVistTypeId,
            serviceRender
        });

        try {
            await $.ajax({
                type: "POST",
                url: url,
                contentType: "application/json; charset=utf-8",
                data: senddata,
                async: false,
                headers: {
                    RequestVerificationToken: _VerificationToken,
                    Authorization: `Bearer ${jtoken}`,
                }
            });

           
            if (_sMode === "Update" && retreiveStatusId === '5') {
                    window.location.href = "Reports";
                } else if (_sMode === "Update" && retreiveStatusId === '7') {
                    window.location.href = "publish";
                }else if (statusId === 4) {
                window.location.href = `CorrectiveSignatureawsNew?ServiceId=${_ServiceId}`;
                }

             toastr.success(window.i18n?._Service_loaded_successfully);
        } catch (error) {
            if (error.status === 401) {
                window.location.href = 'Index';
                alert('Your login session expired, Please login again.');
                return;
            } else {
                alert('Error: something went wrong please try again later');
            }
        }
    }

    // Form validation
    $('#correctiveForm').validate({
        rules: {
            ddVistType: { required: true },
            reportedBy1: { required: true, maxlength: 50 },
            reportedDate1: { required: true },
            Model1: { maxlength: 50 },
            Serial1: { maxlength: 50 },
            tel: { digits: true, minlength: 10, maxlength: 15 }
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

    $('#cancelbtn').click(function () {
        if (retreiveStatusId == '5') {
            window.location.href = "Reports";
        } else {
            window.location.href = "publish";
        }

    })
});