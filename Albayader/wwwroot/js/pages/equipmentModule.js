// equipmentModule.js

initEquipmentModule();
export function initEquipmentModule() {


    let selectedRow = null;

    const $table = $("#DrasftTbl").DataTable({
    //     language: {
    //     url: 'https://cdn.datatables.net/plug-ins/2.3.2/i18n/ar.json',
    // },
        responsive: true,
        lengthChange: false,
        autoWidth: false,
        buttons: ["copy", "csv", "excel", "pdf", "print"]
    });

    $table.buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');

    // Handle delete button click (opens modal)
    $('body').on('click', '.deleteequipment', function () {
        const equipmentName = $(this).attr('equipmentName');
        const equipmentId = $(this).attr('equipmentId');

        $('#equipmentToDeleteName').text(equipmentName);
        $('#deletedequipmentId').val(equipmentId);

        selectedRow = $(this).closest('tr');
    });

    // Handle confirm delete click
    $('body').on('click', '#Deleteequipment', function () {
        const equipmentId = $('#deletedequipmentId').val();
        const url = `equipments?handler=Deleteequipment&id=${equipmentId}`;
        const token = $('input:hidden[name="__RequestVerificationToken"]').val();

        $.ajax({
            type: "POST",
            url,
            contentType: "application/json; charset=utf-8",
            data: {},
            headers: {
                RequestVerificationToken: token
            },
            success: function () {
                $('#delClose').click();
                if (selectedRow) {
                    $table.row(selectedRow).remove().draw();
                    toastr["success"]("Equipment deleted successfully.");
                }
            },
            error: function (jqXhr) {
                if (jqXhr.status === 401) {
                    alert('Your login session expired, please login again.');
                    window.location.href = 'Index';
                } else {
                    alert('Error: Something went wrong. Please try again later.');
                }
            }
        });
    });
}
