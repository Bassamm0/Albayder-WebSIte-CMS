// Import only what's needed (validation rules)
import { configureLoginValidation } from '../modules/validation/loginvalidation.js';

// Main login initialization
const initLogin = () => {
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

// Auto-initialize when DOM is ready
$(document).ready(initLogin);