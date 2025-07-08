export const resetForm = (formId) => {
    const form = $(`#${formId}`);

    ['input', 'select', 'textarea'].forEach(type => {
        form.find(type).each(function () {
            switch (this.type) {
                case 'checkbox':
                case 'radio':
                    this.checked = false;
                    break;
                default:
                    this.value = '';
            }
        });
    });

    // Special handlers
    $('.fileinput-remove').click();
    $('.fileNameHolderCss').attr('href', '').text('');
    $('.btnDeleteFileCss').hide();
    resetErrorValidation();
};

export const resetErrorValidation = () => {
    $('label.error').hide();
    $('.error').removeClass('error');
};