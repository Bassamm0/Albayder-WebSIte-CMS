import { setupMultiFileInputWithUpload } from "../ui/fileInputSetup.js";
//import {getServiceDetails} from '../services/PreventiveLoadServiceAPI.js';
import { APIURL, jtoken } from "../config.js";
const _sMode = document.getElementById("sMode").value;
const retreiveStatusId = document.getElementById("retreiveStatusId").value;
const Uploadlocation = document.getElementById('Uploadlocation').value;


setupMultiFileInputWithUpload();
$(document).ready(() => {
  const _ServiceId = $("#serviceid").val();

  $("#ddStatusAfter").select2();
  $("#Equipments1").select2();
  $("#MaterialUsed1").select2({
    placeholder: window.i18n?._Select_Materials_Used
  });
  $("#Rquiredmaterials1").select2({
    placeholder: "Select Materials Required...",
     placeholder: window.i18n?._Select_Materials_Required
  });
  $("#ddType1").select2({
   placeholder: window.i18n?._Select_Equipment_Type
  });

  let cn = 1;
  $("body").on("click", "#AddAnotherForm", () => {
    addAnotherFormSer();
  });

  // load draft

  const getServiceDetails = async (serviceId) => {
    const Sdata = JSON.stringify({ id: parseInt(serviceId) });
    $.ajax({
      type: "POST",
      url: `${APIURL}aws/getservicebyid`,
      contentType: "application/json; charset=utf-8",
      data: Sdata,
      headers: {
        RequestVerificationToken: $(
          'input:hidden[name="__RequestVerificationToken"]'
        ).val(),
        Authorization: `Bearer ${jtoken}`,
      },
      success: (data) => {
        construct(data);
      },
      error: (jqXhr) => {
        if (jqXhr.status == 401) {
          window.location.href = "Index";
        }
        console.log("Error: something went wrong please try again later");
      },
    });
  };

  const construct = (ServiceObject) => {
    console.log("service", ServiceObject);

    ServiceObject.serviceDetails.forEach((detail, i) => {
      if (i > 0) {
        addAnotherFormSer();
      }

      $(`#Equipments${i + 1}`)
        .val(detail.equipmentId)
        .trigger("change");
      $(`#Serial${i + 1}`).val(detail.serialNo);
      $(`#Model${i + 1}`).val(detail.model);
      $(`#Elect${i + 1}`)
        .prop("checked", detail.elect)
        .change();
      $(`#Moving${i + 1}`)
        .prop("checked", detail.moving)
        .change();
      $(`#Bearings${i + 1}`)
        .prop("checked", detail.bearings)
        .change();
      $(`#Bells${i + 1}`)
        .prop("checked", detail.bells)
        .change();
      $(`#Motor${i + 1}`)
        .prop("checked", detail.motor)
        .change();
      $(`#Heater${i + 1}`)
        .prop("checked", detail.heater)
        .change();
      $(`#Safety${i + 1}`)
        .prop("checked", detail.safetySwitch)
        .change();
      $(`#Control${i + 1}`)
        .prop("checked", detail.controlBoard)
        .change();
      $(`#Compressor${i + 1}`)
        .prop("checked", detail.compressor)
        .change();
      $(`#Tmp${i + 1}`)
        .prop("checked", detail.tmpControl)
        .change();

      let IntuploadedFilesBefore = "";
      let IntuploadedFilesAfter = "";

        detail.servicePictures.forEach((picture) => {
            console.log("picture", picture);
        if (picture.pictureTypeId == 1) {
          IntuploadedFilesBefore += `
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
                    </div>`;
        } else if (picture.pictureTypeId == 2) {
          IntuploadedFilesAfter += `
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
                    </div>`;
        }
      });
      // Clear existing content before appending
      const $beforeContainer = $(`#PicturesBeforeFix${i + 1}`)
        .parent()
        .parent()
        .parent()
        .next()
        .find(".thumbHolder");
      const $afterContainer = $(`#PicturesAfterFix${i + 1}`)
        .parent()
        .parent()
        .parent()
        .next()
        .find(".thumbHolder");

      $beforeContainer.empty().append(IntuploadedFilesBefore);
      $afterContainer.empty().append(IntuploadedFilesAfter);

      const arrayused = detail.materialsUsed.map(
        (material) => material.materialId
      );
      const arrayReq = detail.requiredMaterials.map(
        (material) => material.materialId
      );

      $(`#MaterialUsed${i + 1}`)
        .val(arrayused)
        .trigger("change");
      $(`#Rquiredmaterials${i + 1}`)
        .val(arrayReq)
        .trigger("change");
      $(`#ServiceDetailsid${i + 1}`).val(detail.serviceDetailId);
      $(`#ddType${i + 1}`)
        .val(detail.equipmentTypeId)
        .trigger("change");
    });

    $("#ddStatusAfter").val(ServiceObject.statusAfterId).trigger("change");

    const remark = ServiceObject.remark
      ? ServiceObject.remark.replaceAll("<br>", "\n")
      : "";
    const recommendation = ServiceObject.recomendation
      ? ServiceObject.recomendation.replaceAll("<br>", "\n")
      : "";
    const serviceRender = ServiceObject.serviceRender
      ? ServiceObject.serviceRender.replaceAll("<br>", "\n")
      : "";

    $("#serviceRemark").val(remark);
    $("#serviceRecommendation").val(recommendation);
    $("#servicerender").val(serviceRender);

    toastr.success(window.i18n?._Service_loaded_successfully);
  };

  getServiceDetails(_ServiceId);

  const addAnotherFormSer = () => {
    validator.resetForm();

    const fielUploadValidationHolder = `
      <div class="fielUploadValidationHolder">
        <span id="uploadError" class="errorMessage uploadError"></span>
        <progress id="fileProgress" style="display: none" class="progress"></progress>
        <span id="lblMessage" class="uploadSccessMessage lblMessage"></span>
        <div id="thumbHolder" class="thumbHolder"></div>
      </div>`;

    cn++;

    const parts = `
      <legend class="w-auto px-2">Parts</legend>
      <div class="row">
        <div class="col">
          <input type="checkbox" data-toggle="toggle" data-width="75" data-height="50" id="Elect${cn}" name="Elect${cn}" data-on="Yes" data-off="No">
          <label class="partslable" for="Elect${cn}">${window.i18n?._Elect_Parts}</label>
        </div>
        <div class="col">
          <input type="checkbox" data-toggle="toggle" data-width="75" data-height="50" id="Moving${cn}" name="Moving${cn}" data-on="Yes" data-off="No">
          <label class="partslable" for="Moving${cn}">${window.i18n?._Moving_Parts}</label>
        </div>
        <div class="col">
          <input type="checkbox" data-toggle="toggle" data-width="75" data-height="50" id="Bearings${cn}" name="Bearings${cn}" data-on="Yes" data-off="No">
          <label class="partslable" for="Bearings${cn}">${window.i18n?._Bearings}</label>
        </div>
        <div class="col">
          <input type="checkbox" data-toggle="toggle" data-width="75" data-height="50" id="Bells${cn}" name="Bells${cn}" data-on="Yes" data-off="No">
          <label class="partslable" for="Bells${cn}">${window.i18n?._Belts}</label>
        </div>
        <div class="col">
          <input type="checkbox" data-toggle="toggle" data-width="75" data-height="50" id="Motor${cn}" name="Motor${cn}" data-on="Yes" data-off="No">
          <label class="partslable" for="Motor${cn}">${window.i18n?._Motor}</label>
        </div>
        <div class="col">
          <input type="checkbox" data-toggle="toggle" data-width="75" data-height="50" id="Heater${cn}" name="Heater${cn}" data-on="Yes" data-off="No">
          <label class="partslable" for="Heater${cn}">${window.i18n?._Heater}</label>
        </div>
        <div class="col">
          <input type="checkbox" data-toggle="toggle" data-width="75" data-height="50" id="Safety${cn}" name="Safety${cn}" data-on="Yes" data-off="No">
          <label class="partslable" for="Safety${cn}">${window.i18n?._Safety_Switch}</label>
        </div>
        <div class="col">
          <input type="checkbox" data-toggle="toggle" data-width="75" data-height="50" id="Control${cn}" name="Control${cn}" data-on="Yes" data-off="No">
          <label class="partslable" for="Control${cn}">${window.i18n?._Control_Board}</label>
        </div>
        <div class="col">
          <input type="checkbox" data-toggle="toggle" data-width="75" data-height="50" id="Compressor${cn}" name="Compressor${cn}" data-on="Yes" data-off="No">
          <label class="partslable" for="Compressor${cn}">${window.i18n?._Compressor}</label>
        </div>
        <div class="col">
          <input type="checkbox" data-toggle="toggle" data-width="75" data-height="50" id="Tmp${cn}" name="Tmp${cn}" data-on="Yes" data-off="No">
          <label class="partslable" for="Tmp${cn}">${window.i18n?._Tmp_Control}</label>
        </div>
      </div>`;

    $("#Equipments1, #MaterialUsed1, #Rquiredmaterials1, #ddType1").select2(
      "destroy"
    );

    const clone = $("#Equipment1").clone();

    clone.find(".removeForm").attr("EquId", cn);
    clone
      .find("#Equipments1")
      .attr("aria-describedby", `#Equipments${cn}-error`);

    clone
      .find("#ddType1, #Serial1, #Model1, #MaterialUsed1, #Rquiredmaterials1")
      .val("");

    clone.find("#Equipment1").attr("EquId", cn).attr("id", `Equipment${cn}`);
    clone
      .find("#Equipments1")
      .attr("name", `Equipments${cn}`)
      .attr("id", `Equipments${cn}`);
    clone
      .find("#Serial1")
      .attr("name", `Serial${cn}`)
      .attr("id", `Serial${cn}`);
    clone.find("#Model1").attr("name", `Model${cn}`).attr("id", `Model${cn}`);
    clone
      .find("#scanbtn1")
      .attr("name", `scanbtn${cn}`)
      .attr("controlId", cn)
      .attr("id", `scanbtn${cn}`);
    clone.find("#partsHolder1").html(parts);
    clone
      .find("#ddType1")
      .attr("name", `ddType${cn}`)
      .attr("id", `ddType${cn}`);
    clone.find("#MaterialUsed1").attr("name", `MaterialUsed${cn}`);
    clone.find("#Rquiredmaterials1").attr("name", `Rquiredmaterials${cn}`);
    clone.find("#MaterialUsed1").attr("id", `MaterialUsed${cn}`);
    clone.find("#Rquiredmaterials1").attr("id", `Rquiredmaterials${cn}`);
    clone.find("#PicturesBeforeFix1").attr("id", `PicturesBeforeFix${cn}`);
    clone.find("#PicturesAfterFix1").attr("id", `PicturesAfterFix${cn}`);

    clone.find("#uploadBeforeHolder").html(`
      <input id="PicturesBeforeFix${cn}" name="PicturesBeforeFix" class="file fa-2x fileImage" type="file" multiple="true" style="height:50px;">
      ${fielUploadValidationHolder}`);

    clone.find("#uploadAftereHolder").html(`
      <input id="PicturesAfterFix${cn}" name="PicturesBeforeFix" class="file fa-2x fileImage" type="file" multiple="true" style="height:50px;">
      ${fielUploadValidationHolder}`);

    clone
      .find("#ServiceDetailsid1")
      .attr("value", "")
      .attr("id", `ServiceDetailsid${cn}`)
      .attr("name", `ServiceDetailsid${cn}`);

    clone.appendTo("#mainEquHolder");

    // Initialize toggles
    $(
      `#Elect${cn}, #Moving${cn}, #Bearings${cn}, #Bells${cn}, #Motor${cn}, #Heater${cn}, #Control${cn}, #Safety${cn}, #Compressor${cn}, #Tmp${cn}`
    ).bootstrapToggle();

    // Initialize file inputs
    initFileInput(`PicturesBeforeFix${cn}`, 1);
    initFileInput(`PicturesAfterFix${cn}`, 2);

    // Reinitialize select2
    $("#Equipments1, #MaterialUsed1, #Rquiredmaterials1, #ddType1").select2();
    $(`#Equipments${cn}`).attr("required", true).select2();
    $(`#MaterialUsed${cn}`).select2({
      placeholder: window.i18n?._Select_Materials_Used
    });
    $(`#Rquiredmaterials${cn}`).select2({
      placeholder: window.i18n?._Select_Materials_Required,
    });
    $(`#ddType${cn}`)
      .select2({ placeholder: window.i18n?._Select_Equipment_Type })
      .val(null)
      .trigger("change");
  };

  const initFileInput = (element, type) => {
    $(`#${element}`)
      .fileinput("refresh", {
        initialPreviewAsData: true,
        allowedFileExtensions: ["jpg", "png", "gif", "jpeg"],
        showUpload: true,
        showCaption: false,
        maxFileSize: 4000,
        browseClass: "btn btn-primary btn-lg",
        previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
        showUploadedThumbs: false,
        showRemove: true,
        maxFileCount: 5,
      })
      .attr("EquId", cn)
      .attr("pictureType", type);
  };

  $("body").on("click", ".fileinput-upload-button", function () {
    $("#ServiceForm").submit(() => false);

    const EquId = $(this).next().children("input").attr("EquId");
    const pictureType = $(this).next().children("input").attr("picturetype");

    if ($(`#Equipments${EquId}`).val() == "") {
      alert(window.i18n?._Please_select_equipment_before_image_upload);
      return;
    }

    const validationElem = $(this).next().parent().parent().next();
    const InputElmentid = $(this).next().children("input").attr("id");
    saveDetailsOnUpload(InputElmentid, validationElem, EquId, pictureType);
  });

  const saveDetailsOnUpload = (
    InputElmentid,
    validationElem,
    EquId,
    pictureType
  ) => {
    const obj = $(`#ServiceDetailsid${EquId}`);
    let Operation = "";
    let ServiceDetailsId = 0;

    if (obj.val() == "") {
      Operation = "add";
    } else {
      ServiceDetailsId = obj.val();
      Operation = "update";
    }

    const url = `${APIURL}servicedetails/${Operation}`;
    const ServiceId = _ServiceId;
    const equipmentId = $(`#Equipments${EquId}`).val();
    const elect = $(`#Elect${EquId}`).prop("checked");
    const moving = $(`#Moving${EquId}`).prop("checked");
    const bearings = $(`#Bearings${EquId}`).prop("checked");
    const bells = $(`#Bells${EquId}`).prop("checked");
    const motor = $(`#Motor${EquId}`).prop("checked");
    const heater = $(`#Heater${EquId}`).prop("checked");
    const Safety = $(`#Safety${EquId}`).prop("checked");
    const controlBoard = $(`#Control${EquId}`).prop("checked");
    const compressor = $(`#Compressor${EquId}`).prop("checked");
    const tmpControl = $(`#Tmp${EquId}`).prop("checked");
    const serialNo = $(`#Serial${EquId}`).val();
    const model = $(`#Model${EquId}`).val();
    const equipmentTypeId = $(`#ddType${EquId}`).val();

    const senddata = JSON.stringify({
      serviceDetailId: ServiceDetailsId,
      ServiceId: ServiceId,
      equipmentId: equipmentId,
      equipmentTypeId: equipmentTypeId,
      elect: elect,
      moving: moving,
      bearings: bearings,
      bells: bells,
      motor: motor,
      heater: heater,
      safetySwitch: Safety,
      controlBoard: controlBoard,
      compressor: compressor,
      tmpControl: tmpControl,
      serialNo: serialNo,
      model: model,
    });

    $.ajax({
      type: "POST",
      url: url,
      contentType: "application/json; charset=utf-8",
      data: senddata,
      async: false,
      headers: {
        RequestVerificationToken: $(
          'input:hidden[name="__RequestVerificationToken"]'
        ).val(),
        Authorization: `Bearer ${jtoken}`,
      },
      success: (data) => {
        if (Operation == "add") {
          obj.val(data.serviceDetailId);
          addMaterials(EquId, data.serviceDetailId);
          if (document.getElementById(InputElmentid).files.length > 0) {
            uploadImages(
              InputElmentid,
              validationElem,
              EquId,
              data.serviceDetailId,
              pictureType
            );
          }
        } else {
          const serviceDetailId = obj.val();
          addMaterials(EquId, serviceDetailId);
          if (document.getElementById(InputElmentid).files.length > 0) {
            uploadImages(
              InputElmentid,
              validationElem,
              EquId,
              serviceDetailId,
              pictureType
            );
          }
        }
      },
      error: (jqXhr) => {
        if (jqXhr.status == 401) {
          window.location.href = "Index";
          alert("Your login session expired, Please login again.");
          return;
        }
        alert("Error: something went wrong please try again later");
      },
    });
  };

  const uploadImages = (
    InputElmentid,
    validationElem,
    EquId,
    ServiceDetailsId,
    pictureTypeId
  ) => {
    const files = document.getElementById(InputElmentid).files;
    const formData = new FormData();

    for (let i = 0; i < files.length; i++) {
      formData.append("files", files[i]);
    }
    formData.append("serviceDetailsId", ServiceDetailsId);
    formData.append("pictureTypeId", pictureTypeId);

    $("#SaveDraft, #SaveAndContinue").attr("disabled", true);

    $.ajax({
      url: `${APIURL}aws/UploadServiceImages`,
      type: "POST",
      data: formData,
      cache: false,
      contentType: false,
      processData: false,
      headers: {
        RequestVerificationToken: $(
          'input:hidden[name="__RequestVerificationToken"]'
        ).val(),
        Authorization: `Bearer ${jtoken}`,
      },
      success: (data) => {
        const arrUpdates = typeof data == "string" ? JSON.parse(data) : data;
        if (arrUpdates.length > 0) {
          validationElem.children(".progress").hide();
          validationElem
            .children(".lblMessage")
            .html(
              `<b>${files.length}</b> ${window.i18n?._files_has_been_uploaded_successfully}`
            );
          validationElem.children(".uploadError").html("");
          $(".fileImage").fileinput("clear");

          let uploadedFiles = "";
          arrUpdates.forEach((file) => {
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

          validationElem.children(".thumbHolder").append(uploadedFiles);
          toastr.success(window.i18n?._Picture_has_been_uploaded_successfully);
        } else {
          validationElem
            .children(".uploadError")
            .html("Something went wrong, please contact the administrator");
        }

        $("#SaveDraft, #SaveAndContinue").attr("disabled", false);
      },
      xhr: () => {
        const fileXhr = $.ajaxSettings.xhr();
        if (fileXhr.upload) {
          validationElem.children(".progress").show();
          fileXhr.upload.addEventListener(
            "progress",
            (e) => {
              if (e.lengthComputable) {
                validationElem.children("progress").attr({
                  value: e.loaded,
                  max: e.total,
                });
              }
            },
            false
          );
        }
        return fileXhr;
      },
    });
  };

  const addMaterials = (EquId, ServiceDetailsId) => {
    const url = `${APIURL}servicedetails/addMaterial`;

    const selectedRequiredmaterials = $(`#Rquiredmaterials${EquId}`).select2(
      "data"
    );
    const Requiredmaterials = selectedRequiredmaterials.map((material) =>
      parseInt(material.id)
    );

    const selectedMaterialUsed = $(`#MaterialUsed${EquId}`).select2("data");
    const MaterialUsed = selectedMaterialUsed.map((material) =>
      parseInt(material.id)
    );

    if (Requiredmaterials.length == 0 && MaterialUsed.length == 0) {
      return;
    }

    const sendReqData = JSON.stringify({
      serviceDetailsId: ServiceDetailsId,
      requiredmaterials: Requiredmaterials,
      materialUsed: MaterialUsed,
    });

    $.ajax({
      type: "POST",
      url: url,
      contentType: "application/json; charset=utf-8",
      data: sendReqData,
      async: false,
      headers: {
        RequestVerificationToken: $(
          'input:hidden[name="__RequestVerificationToken"]'
        ).val(),
        Authorization: `Bearer ${jtoken}`,
      },
      error: (jqXhr) => {
        if (jqXhr.status == 401) {
          window.location.href = "Index";
        }
        console.log("Error: something went wrong please try again later");
      },
    });
  };

  $("#ServiceForm").validate({
    rules: {
      ddStatusAfter: {
        required: true,
      },
    },
    errorElement: "span",
    errorPlacement: (error, element) => {
      error.addClass("invalid-feedback");
      element.closest(".form-group").append(error);
    },
    highlight: (element) => {
      $(element).addClass("is-invalid");
    },
    unhighlight: (element) => {
      $(element).removeClass("is-invalid");
    },
  });

  const validator = $("#ServiceForm").validate();
  $.validator.addClassRules("ddEquipment", { required: true });

  // Delete image
  $("body").on("click", ".deletImage", function () {
    const image = $(this).attr("filename");
    $("#DeleteImageBtn").attr("fileName", image);
    $("#deletedItemName").html("");
  });

  $("body").on("click", "#DeleteImageBtn", function () {
    const image = $(this).attr("filename");
    deleteImage(image);
  });

  const deleteImage = (image) => {
    const url = `${APIURL}aws/deleteimage`;
    const data = JSON.stringify({ image: image });

    $.ajax({
      type: "POST",
      url: url,
      contentType: "application/json; charset=utf-8",
      data: data,
      headers: {
        RequestVerificationToken: $(
          'input:hidden[name="__RequestVerificationToken"]'
        ).val(),
        Authorization: `Bearer ${jtoken}`,
      },
      complete: () => {
        $("#Closedelete").click();
        $(`.deletImage[filename='${image}']`).parent().parent().remove();
        toastr.success(window.i18n._Image_deleted_successfully);
      },
    });
  };

  let deletedform;

  $("body").on("click", ".removeForm", function (e) {
    deletedform = $(this);
    const EquId = $(this).attr("EquId");

    if (EquId == "1") {
      return;
    }

    const ServiceDetailsId = $(`#ServiceDetailsid${EquId}`).val();

    if (ServiceDetailsId == "") {
      deletedform.parent().parent().parent().remove();
      cn--;
      return;
    }

    $("#deletedItemName").html("full form details");
    $("#deletedServiceDetailsId").val(ServiceDetailsId);
    $("#modal-details").modal("show");
  });

  $("body").on("click", "#deleteServiceDetailsbtn", () => {
    deleteServiceDetails();
  });

  const deleteServiceDetails = () => {
    const ServiceDetailsId = $("#deletedServiceDetailsId").val();
    const url = `${APIURL}servicedetails/deleteservicedetails`;
    const data = JSON.stringify({
      serviceDetailsId: parseInt(ServiceDetailsId),
    });

    $.ajax({
      type: "POST",
      url: url,
      contentType: "application/json; charset=utf-8",
      data: data,
      headers: {
        RequestVerificationToken: $(
          'input:hidden[name="__RequestVerificationToken"]'
        ).val(),
        Authorization: `Bearer ${jtoken}`,
      },
      complete: () => {
        $("#modal-details").modal("hide");
        deletedform.parent().parent().parent().remove();
        cn--;
        toastr.success(window.i18n?._Equipment_deleted_successfully);
      },
    });
  };

  // Save draft
  $("#SaveDraft").click(() => {
    let validation = true;
    if ($("#ServiceForm").valid()) {
      for (let i = 1; i <= cn; i++) {
        if (
          $(`#PicturesAfterFix${i}`)[0].files[0] != null ||
          $(`#PicturesBeforeFix${i}`)[0].files[0] != null
        ) {
          toastr.warning(window.i18n?._Please_upload_or_remove_the_selected_picture_before_save);
          validation = false;
          return;
        }
      }

      if (validation) {
        for (let i = 1; i <= cn; i++) {
          SaveService(i);
        }
        if (_sMode === "Update") {
          updateStatus(parseInt(retreiveStatusId));
        } else {
          updateStatus(3);
        }
        toastr.success(window.i18n?._Service_saved_successfully_as_Draft);
      }
    }
  });

  const SaveService = (EquId) => {
    const obj = $(`#ServiceDetailsid${EquId}`);
    let Operation = "";
    let ServiceDetailsId = 0;

    if (obj.val() == "") {
      Operation = "add";
    } else {
      ServiceDetailsId = obj.val();
      Operation = "update";
    }

    const url = `${APIURL}servicedetails/${Operation}`;
    const ServiceId = _ServiceId;
    const equipmentId = $(`#Equipments${EquId}`).val();
    const elect = $(`#Elect${EquId}`).prop("checked");
    const moving = $(`#Moving${EquId}`).prop("checked");
    const bearings = $(`#Bearings${EquId}`).prop("checked");
    const bells = $(`#Bells${EquId}`).prop("checked");
    const motor = $(`#Motor${EquId}`).prop("checked");
    const heater = $(`#Heater${EquId}`).prop("checked");
    const Safety = $(`#Safety${EquId}`).prop("checked");
    const controlBoard = $(`#Control${EquId}`).prop("checked");
    const compressor = $(`#Compressor${EquId}`).prop("checked");
    const tmpControl = $(`#Tmp${EquId}`).prop("checked");
    const serialNo = $(`#Serial${EquId}`).val();
    const model = $(`#Model${EquId}`).val();
    const equipmentTypeId = $(`#ddType${EquId}`).val();

    const senddata = JSON.stringify({
      serviceDetailId: ServiceDetailsId,
      ServiceId: ServiceId,
      equipmentId: equipmentId,
      equipmentTypeId: equipmentTypeId,
      elect: elect,
      moving: moving,
      bearings: bearings,
      bells: bells,
      motor: motor,
      heater: heater,
      safetySwitch: Safety,
      controlBoard: controlBoard,
      compressor: compressor,
      tmpControl: tmpControl,
      serialNo: serialNo,
      model: model,
    });

    $.ajax({
      type: "POST",
      url: url,
      contentType: "application/json; charset=utf-8",
      data: senddata,
      async: false,
      headers: {
        RequestVerificationToken: $(
          'input:hidden[name="__RequestVerificationToken"]'
        ).val(),
        Authorization: `Bearer ${jtoken}`,
      },
      success: (data) => {
        if (Operation == "add") {
          obj.val(data.serviceDetailId);
          addMaterials(EquId, data.serviceDetailId);
        } else {
          const serviceDetailId = obj.val();
          addMaterials(EquId, serviceDetailId);
        }
      },
      error: (jqXhr) => {
        if (jqXhr.status == 401) {
          window.location.href = "Index";
        }
        console.log("Error: something went wrong please try again later");
      },
    });
  };

  const updateStatus = (statusId) => {
    const remark = $("#serviceRemark").val().replace(/\n/g, "<br>");
    const recomendation = $("#serviceRecommendation")
      .val()
      .replace(/\n/g, "<br>");
    const serviceRender = $("#servicerender").val().replace(/\n/g, "<br>");
    const url = `${APIURL}service/updatestatus`;
    const statusAfterId = $("#ddStatusAfter").val();
    const rootOfCause = "";
    const siteVistTypeId = 1;
    const serviceType = 1;

    const senddata = JSON.stringify({
      serviceId: parseInt(_ServiceId),
      serviceType: serviceType,
      statusId: parseInt(statusId),
      remark: remark,
      recommendation: recomendation,
      rootOfCause: rootOfCause,
      serviceRender: serviceRender,
      statusAfterId: parseInt(statusAfterId),
      siteVistTypeId: siteVistTypeId,
    });

    $.ajax({
      type: "POST",
      url: url,
      contentType: "application/json; charset=utf-8",
      data: senddata,
      async: false,
      headers: {
        RequestVerificationToken: $(
          'input:hidden[name="__RequestVerificationToken"]'
        ).val(),
        Authorization: `Bearer ${jtoken}`,
      },
      success: () => {
        if (_sMode === "Update" && retreiveStatusId === "5") {
          window.location.href = "Reports";
        } else if (_sMode === "Update" && retreiveStatusId === "7") {
          window.location.href = "publish";
        } else if (statusId === 4) {
          window.location.href = `PreventiveSignatureaws?ServiceId=${_ServiceId}`;
        }
      },
      error: (jqXhr) => {
        if (jqXhr.status == 401) {
          window.location.href = "Index";
        }
        alert("Error: something went wrong please try again later");
      },
    });
  };

  $("#SaveAndContinue").click(() => {
    let validation = true;
    if ($("#ServiceForm").valid()) {
      for (let i = 1; i <= cn; i++) {
        if (
          $(`#PicturesAfterFix${i}`)[0].files[0] != null ||
          $(`#PicturesBeforeFix${i}`)[0].files[0] != null
        ) {
          alert(window.i18n?._Please_upload_or_remove_the_selected_picture_before_save);
          validation = false;
          return;
        }
      }

      if (validation) {
        for (let i = 1; i <= cn; i++) {
          SaveService(i);
        }
        updateStatus(4);
      }
    }
  });

  $("#cancelbtn").click(function () {
    if (retreiveStatusId == "5") {
      window.location.href = "Reports";
    } else {
      window.location.href = "publish";
    }
  });
});
