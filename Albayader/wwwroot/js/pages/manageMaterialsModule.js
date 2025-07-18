// manageMaterialsModule.js
initMaterialForm()
export function initMaterialForm() {
    initSelect2();
    bindSaveHandler();
    setupValidation();
}

function initSelect2() {
    $('.select2').select2();
}

function bindSaveHandler() {
    $('#SaveMaterialh').on('click', function () {
        if ($('#MaterialForm').valid()) {
            $('#MaterialForm').submit(); // This line **does** submit the form
        }
    });
}

function setupValidation() {
    $('#MaterialForm').validate({
        rules: {
            MaterialName: {
                required: true,
                maxlength: 50,
            },
            Price: {
                required: true,
                decimal: true,
            },
            Description: {
                maxlength: 250,
            }
        },
        errorElement: 'span',
        errorPlacement: function (error, element) {
            error.addClass('invalid-feedback');
            element.closest('.form-group').append(error);
        },
        highlight: function (element) {
            $(element).addClass('is-invalid');
        },
        unhighlight: function (element) {
            $(element).removeClass('is-invalid');
        }
    });
}
