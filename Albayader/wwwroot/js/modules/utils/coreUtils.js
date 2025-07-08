// URL Handling
export const getUrlParameter = (param) => {
    const urlParams = new URLSearchParams(window.location.search);
    return urlParams.get(param);
};

// DOM Helpers
export const setupResponsiveElements = () => {
    const updateHeights = () => {
        const wHeight = window.innerHeight;
        $('#processHolder').css('height', $(document).height());
        $('#PageManager').css('height', wHeight - 190);
        $('#managerContent').css('height', wHeight - 230);
    };

    $(window).on('resize', updateHeights);
    updateHeights(); // Initial call
};

// String Utilities
export const isEmpty = (str) => !str || str.length === 0;
export const addZero = (num) => num.toString().padStart(2, '0');
export const fileNameFromUrl = (url) => url.split('/').pop();
export const restoreOriginalFileName = (filename) => {
    if (!filename) return '';
    const lastUnderscore = filename.lastIndexOf('_');
    return lastUnderscore > -1
        ? filename.substring(0, lastUnderscore) + filename.substring(filename.lastIndexOf('.'))
        : filename;
};