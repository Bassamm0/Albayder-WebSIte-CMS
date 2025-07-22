// import { APIURL, jtoken } from '../config.js';

// export const getServiceDetails = async (serviceId) => {
//     const Sdata = JSON.stringify({ id: parseInt(serviceId) });
//     $.ajax({
//         type: "POST",
//         url: `${APIURL}aws/getservicebyid`,
//         contentType: "application/json; charset=utf-8",
//         data: Sdata,
//         headers: {
//             RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
//             Authorization: `Bearer ${jtoken}`,
//         },
//         success: (data) => {
//             construct(data);
//         },
//         error: (jqXhr) => {
//             if (jqXhr.status == 401) {
//                 window.location.href = "Index";
//             }
//             console.log("Error: something went wrong please try again later");
//         },
//     });
// };

// const construct = (ServiceObject) => {
//     console.log("service", ServiceObject);

//     ServiceObject.serviceDetails.forEach((detail, i) => {
//         if (i > 0) {
//             addAnotherFormSer();
//         }
        
//         $(`#Equipments${i + 1}`).val(detail.equipmentId).trigger("change");
//         $(`#Serial${i + 1}`).val(detail.serialNo);
//         $(`#Model${i + 1}`).val(detail.model);
//         $(`#Elect${i + 1}`).prop("checked", detail.elect).change();
//         $(`#Moving${i + 1}`).prop("checked", detail.moving).change();
//         $(`#Bearings${i + 1}`).prop("checked", detail.bearings).change();
//         $(`#Bells${i + 1}`).prop("checked", detail.bells).change();
//         $(`#Motor${i + 1}`).prop("checked", detail.motor).change();
//         $(`#Heater${i + 1}`).prop("checked", detail.heater).change();
//         $(`#Safety${i + 1}`).prop("checked", detail.safetySwitch).change();
//         $(`#Control${i + 1}`).prop("checked", detail.controlBoard).change();
//         $(`#Compressor${i + 1}`).prop("checked", detail.compressor).change();
//         $(`#Tmp${i + 1}`).prop("checked", detail.tmpControl).change();

//         let IntuploadedFilesBefore = "";
//         let IntuploadedFilesAfter = "";
     
//         detail.servicePictures.forEach(picture => {
//             if (picture.pictureTypeId == 1) {
//                 IntuploadedFilesBefore += `
//                     <div class='file-preview-frame krajee-default kv-preview-thumb'>
//                         <div>
//                             <a href='${picture.url}' target='_blank'>
//                                 <img src='${picture.url}' style='width:100px;height:100px' />
//                             </a>
//                         </div>
//                         <div>
//                             <button type='button' class='btn btn-block btn-info deletImage' filename='${picture.fileName}' data-toggle='modal' data-target='#modal-delete'>
//                                 Delete
//                             </button>
//                         </div>
//                     </div>`;
//             } else if (picture.pictureTypeId == 2) {
//                 IntuploadedFilesAfter += `
//                     <div class='file-preview-frame krajee-default kv-preview-thumb'>
//                         <div>
//                             <a href='${picture.url}' target='_blank'>
//                                 <img src='${picture.url}' style='width:100px;height:100px' />
//                             </a>
//                         </div>
//                         <div>
//                             <button type='button' class='btn btn-block btn-info deletImage' filename='${picture.fileName}' data-toggle='modal' data-target='#modal-delete'>
//                                 Delete
//                             </button>
//                         </div>
//                     </div>`;
//             }
//         });
//         // Clear existing content before appending
//         const $beforeContainer = $(`#PicturesBeforeFix${i + 1}`).parent().parent().parent().next().find('.thumbHolder');
//         const $afterContainer = $(`#PicturesAfterFix${i + 1}`).parent().parent().parent().next().find('.thumbHolder');
        
//         $beforeContainer.empty().append(IntuploadedFilesBefore);
//         $afterContainer.empty().append(IntuploadedFilesAfter);

//         const arrayused = detail.materialsUsed.map(material => material.materialId);
//         const arrayReq = detail.requiredMaterials.map(material => material.materialId);
        
//         $(`#MaterialUsed${i + 1}`).val(arrayused).trigger("change");
//         $(`#Rquiredmaterials${i + 1}`).val(arrayReq).trigger("change");
//         $(`#ServiceDetailsid${i + 1}`).val(detail.serviceDetailId);
//         $(`#ddType${i + 1}`).val(detail.equipmentTypeId).trigger("change");
//     });

//     $("#ddStatusAfter").val(ServiceObject.statusAfterId).trigger("change");

//     const remark = ServiceObject.remark ? ServiceObject.remark.replaceAll("<br>", "\n") : "";
//     const recommendation = ServiceObject.recomendation ? ServiceObject.recomendation.replaceAll("<br>", "\n") : "";
//     const serviceRender = ServiceObject.serviceRender ? ServiceObject.serviceRender.replaceAll("<br>", "\n") : "";

//     $("#serviceRemark").val(remark);
//     $("#serviceRecommendation").val(recommendation);
//     $("#servicerender").val(serviceRender);
    
//     toastr.success("Service loaded successfully.");
// };
