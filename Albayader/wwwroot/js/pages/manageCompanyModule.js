import { setupFileUploadHandlers } from '../services/fileUploadService.js';
import { loadCountries } from '../services/countryService.js';
import { configureCompanyValidation } from '../validation/companyValidation.js';

$(document).ready(() => {
    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();

    setupFileUploadHandlers(APIURL, jtoken);
    loadCountries(APIURL, jtoken);

    // Validation setup
    $('#CompanyForm').validate(configureCompanyValidation());

    $('#SaveCompany, #UpdateCompany').click(function (e) {
        $('#uploadError').html('');
        if ($("#CompanyForm").valid()) {
            const logoFile = $("#logoFile")[0].files[0];
            if (logoFile != null) {
                $('#uploadError').html(window.i18n?._Please_upload_or_remove_the_selected_picture_before_save);
                e.preventDefault();
            } else {
                $('#CompanyForm').submit();
            }
        }
    });
});
