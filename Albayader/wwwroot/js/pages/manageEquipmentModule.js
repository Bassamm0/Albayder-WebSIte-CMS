// manageEquipmentModule.js
initManageEquipment()
export function initManageEquipment() {
    initSelect2();
    initFormValidation();
    bindSaveButton();
}

function initSelect2() {
    $('.select2').select2();
}

function bindSaveButton() {
    $('#SaveEquipmenth').on('click', function () {
        if ($('#EquipmentForm').valid()) {
            $('#EquipmentForm').submit();
        }
    });
}

function initFormValidation() {
    $('#EquipmentForm').validate({
        rules: {
            EquipmentName: {
                required: true,
                maxlength: 120
            },
            EquipmentNameAr: {
                required: true,
                maxlength: 120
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
