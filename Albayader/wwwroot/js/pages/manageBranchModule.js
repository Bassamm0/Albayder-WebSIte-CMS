// /wwwroot/js/pages/manageBranchModule.js

import { configureBranchValidation } from '../validation/branchValidation.js';
import { loadCities,loadCountries } from '../services/countryService.js';

$(document).ready(() => {
     const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    // Initialize Select2 dropdowns
    $('.select2').select2();
    loadCountries(APIURL, jtoken);
   
    // Apply jQuery validation to the form
    $('#BranchForm').validate(configureBranchValidation());

    // Handle Save click
    $('#SaveBranch').on('click', function () {
       
        if ($("#BranchForm").valid()) {
    
            $('#BranchForm').submit();
        }
    });


    //on change country load cities
    $('#ddCountry').on('change', function () {
        const selectedCountryId = $(this).val();
        loadCities(APIURL, jtoken, selectedCountryId);
    });
});
