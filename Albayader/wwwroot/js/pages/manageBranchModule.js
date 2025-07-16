// /wwwroot/js/pages/manageBranchModule.js

import { configureBranchValidation } from '../validation/branchValidation.js';

$(document).ready(() => {
    // Initialize Select2 dropdowns
    $('.select2').select2();

    // Apply jQuery validation to the form
    $('#BranchForm').validate(configureBranchValidation());

    // Handle Save click
    $('#SaveBranch').on('click', function () {
       
        if ($("#BranchForm").valid()) {
    
            $('#BranchForm').submit();
        }
    });
});
