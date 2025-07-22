import { APIURL, jtoken } from '../config.js';
import { uploadImage, completeService } from '../services/signatureService.js';
import { setupMultiFileInput } from '../ui/fileInputSetup.js';
setupMultiFileInput();
class SignatureHandler {
  constructor() {
    this.APIURL = $('#APIURI').val();
    this.UploadUrl = $('#Uploadlocation').val();
    this._ServiceId = $('#serviceid').val();
    this.jtoken = $('#utoken').val();
    this.validationElem = '#fielUploadValidationHolder';
    this.InputElmentid = 'Pictures';
    this.initialize();
  }

  initialize() {
    this.setupLightbox();
    //this.setupFileInput();
    this.setupSignature();
    this.setupEventHandlers();
    this.setupFormValidation();
  }

  setupLightbox() {
    for (let i = 1; i < parseInt($('#galleryCount').val()) + 1; i++) {
      const elemId = `gallery{${i}}`;
      touchTouch(document.getElementById(elemId).querySelectorAll('.magnifier'));
    }
  }

//   setupFileInput() {
//     $(".fileImage").fileinput({
//       initialPreviewAsData: true,
//       allowedFileExtensions: ['jpg', 'png', 'gif', 'jpeg', 'pdf', 'mov', 'mp4'],
//       showUpload: false,
//       showCaption: false,
//       maxFileSize: 4000,
//       browseClass: "btn btn-primary btn-lg",
//       previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
//       showUploadedThumbs: false,
//       showRemove: true,
//       maxFileCount: 5,
//     });
//   }

  setupSignature() {
    $('.js-signature').jqSignature({ width: 400, height: 250 });
    $('#SaveAndComplete').attr('disabled', true);
  }

  setupEventHandlers() {
    $('#CleanSignature').click(() => {
      $('.js-signature').jqSignature('clearCanvas');
      $('#SaveAndComplete').attr('disabled', true);
    });

    $('.js-signature').on('jq.signature.changed', () => {
      $('#SaveAndComplete').attr('disabled', false);
    });

    $('#SaveAndComplete').click(async () => {
      if ($("#ClientSignatureForm").valid()) {
        await this.handleSignatureSubmission();
      }
    });
  }

  async handleSignatureSubmission() {
    $('#uploadError').text('');
    const ufiles = document.getElementById(this.InputElmentid).files;

    if (ufiles.length === 0) {
      toastr.warning("No picture ID selected.");
      $('#uploadError').text('Please choose ID picture to upload');
      return;
    }

    try {
      const signatureB64 = $('.js-signature').jqSignature('getDataURL');
      const fileName = await this.uploadImages(ufiles);
      await this.completeService(signatureB64, fileName);
      
      toastr.success("Service signed by client successfully.");
      window.location.href = `serviceComplet?ServiceId=${this._ServiceId}`;
    } catch (error) {
      this.handleError(error);
    }
  }

  async uploadImages(files) {
    const formData = new FormData();
    Array.from(files).forEach(file => formData.append("files", file));

    const response = await uploadImage({
      url: `${this.APIURL}aws/uploadimage`,
      formData,
      jtoken: this.jtoken,
      validationElem: this.validationElem
    });

    $('#uploadedfile').val(response.fileName);
    return response.fileName;
  }

  async completeService(signatureB64, fileName) {
    const serviceData = {
      serviceId:parseInt(this._ServiceId),
      supervisourSignature: signatureB64,
      supervisourName: $('#ClientName').val(),
      supervisourFeedback: $('#clientFeedback').val().replace(/\n/g, '<br>'),
      SupervisourMobile: $('#ClientMobile').val(),
      SupervisourDesignation: $('#ClientDesignation').val(),
      SupervisourIdCopy: fileName
    };

    await completeService({
      url: `${this.APIURL}service/clientsignature`,
      data: serviceData,
      jtoken: this.jtoken
    });
  }

  handleError(error) {
    if (error.status === 401) {
      window.location.href = 'Index';
      alert('Your login session expired. Please login again.');
    } else {
      alert('Error: something went wrong. Please try again later.');
      console.error('Error:', error);
    }
  }

  setupFormValidation() {
    $('#ClientSignatureForm').validate({
      rules: {
        ClientName: {
          required: true,
          maxlength: 50,
          minlength: 3,
        },
        ClientMobile:{
            digits: true,
            minlength: 10,
            maxlength: 15,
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
  }
}

$(document).ready(() => {
  new SignatureHandler();
});