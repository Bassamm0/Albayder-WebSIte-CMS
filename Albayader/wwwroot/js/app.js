import { configureToastr, showToast } from './modules/ui/toastService.js';
import { activateMenu } from './services/layout/menuService.js';
import { setupResponsiveElements } from './modules/utils/coreUtils.js';
import { resetForm, resetErrorValidation } from './modules/utils/formUtils.js';
import { registerCustomValidations } from './modules/validation/customRules.js';

import { configureLoginValidation } from './modules/validation/loginValidation.js';
import { APIURL, jtoken } from './config.js';

export const initLoginPage = () => {
    // Set timezone
    const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;
    $('#timezoneclient').val(timezone);

    // Initialize form validation
    $('#loginForm').validate(configureLoginValidation());

    // Handle login button click
    $('#lognBtn').on('click', (e) => {
        e.preventDefault();
        if ($("#loginForm").valid()) {
            $('#loginForm').submit();
        }
    });
};


// Initialize on DOM ready
$(document).ready(() => {
    // Core setup
    configureToastr();
   
    activateMenu();
    setupResponsiveElements();
    registerCustomValidations();

    // Tooltip initialization
    $('[data-toggle="tooltip"]').tooltip();

    // Custom jQuery selector
    $.expr[':'].contains = (element, index, match) =>
        $(element).text().toUpperCase().includes(match[3].toUpperCase());

    // Message handlers
    const positionMessages = () => {
        const w = $(window).width();
        $('#SuccessMessage, #ErrorMessage').css('left', w / 2 - 250);
    };
    positionMessages();



});

// Global helpers (only if absolutely needed)
window.showSuccessMessage = (msg) => {
    const $msg = $('#SuccessMessage');
    const height = $('#SuccessMessageHoder').outerHeight();
    const top = window.innerHeight / 2 - height;

    $msg.animate({ top }, 500).find('p').text(msg);
    setTimeout(() => $msg.animate({ top: -150 }, 500), 3000);
};

// ... Similar for showErrorMessage