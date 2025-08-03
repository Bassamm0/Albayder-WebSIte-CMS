import { fetchCompanies, fetchCompanyBranches, fetchOwnerUsers, uploadPreventiveImages } from '../services/initiatePreventiveApi.js';
import { populate } from '../utils/utils.js';
import { setupMultiFileInput } from '../ui/fileInputSetup.js';
import { setupPreventiveFormValidation } from '../validation/initPreventiveformValidation.js';

setupMultiFileInput();

$(document).ready(() => {
  $('.select2').select2();

  const getUrlParameter = (param) => {
    const params = new URLSearchParams(window.location.search);
    return params.has(param) ? params.get(param) : false;
  };

  const loadCompanies = async () => {
    try {
      $('#ddCompanies').empty();
      const companies = await fetchCompanies();
      $('#ddCompanies').append(`<option value="">${window.i18n?._Select_Client_Company}</option>`);
      for (const c of companies) {
        populate($.trim(c.name), c.companyID, '#ddCompanies');
      }
    } catch {
      $('#ddCompanies').append('<option value="">Data Not Loaded  ...</option>');
    }
  };

  const loadBranches = async (companyId) => {
    $('#ddBranch').empty();
    const branches = await fetchCompanyBranches(companyId);
    $('#ddBranch').append(`<option value="">${window.i18n?._Select_Branch}</option>`);
    for (const b of branches) {
      populate($.trim(b.branchName), b.branchId, '#ddBranch');
    }
  };

  const loadUsers = async () => {
    try {
      $('#ddUsers').empty();
      const users = await fetchOwnerUsers();
      $('#ddUsers').append(`<option value="">${window.i18n?._Select_Creator}</option>`);
      for (const u of users) {
        populate($.trim(`${u.firstName} ${u.lastname}`), u.userId, '#ddUsers');
      }
    } catch {
      $('#ddUsers').append('<option value="">Data Not Loaded  ...</option>');
    }
  };

  loadCompanies();
  loadUsers();

  const companyId = getUrlParameter('companyId');
  const serviceType = getUrlParameter('serviceType');
  $('#serviceType').val(serviceType);

  if (companyId > 0) {
    loadBranches(companyId);
    $("#ddCompanies").val(companyId).trigger('change');
    $("#ddCompanies").prop('disabled', true);
  }

  $('body').on("change", "#ddCompanies", () => {
    const selectedCompanyId = $('#ddCompanies').val();
    loadBranches(selectedCompanyId);
  });

  $('body').on('click', '#StartPreventiveService', () => {
    $('#uploadError').text('');
    const ufiles = document.getElementById('Pictures').files;
    if (ufiles.length === 0) {
      toastr.warning("No picture selected.");
      $('#uploadError').text('Please choose image to upload');
      return;
    }

    if ($("#preStartForm").valid()) {
      uploadPreventiveImages('Pictures', '#fielUploadValidationHolder', (data) => {
        $('#uploadedfile').val(data.fileName);
        $('#preStartForm').submit();
      });
    }
  });
  setupPreventiveFormValidation();
});
