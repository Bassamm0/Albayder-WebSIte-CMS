// /wwwroot/js/modules/ui/toastService.js

// Use the globally available toastr (no import needed)
export const configureToastr = () => {
    if (typeof toastr === 'undefined') {
        console.error('toastr not loaded! Check CDN script.');
        return;
    }

    toastr.options = {
        closeButton: false,
        debug: false,
        newestOnTop: false,
        progressBar: false,
        positionClass: 'toast-top-right',
        preventDuplicates: false,
        onclick: null,
        showDuration: 300,
        hideDuration: 1000,
        timeOut: 5000,
        extendedTimeOut: 1000,
        showEasing: 'swing',
        hideEasing: 'linear',
        showMethod: 'fadeIn',
        hideMethod: 'fadeOut'
    };
};

export const showToast = {
    success: (message) => toastr.success(message),
    error: (message) => toastr.error(message)
};