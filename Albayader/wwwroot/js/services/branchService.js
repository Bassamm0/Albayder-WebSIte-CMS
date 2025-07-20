// /wwwroot/js/services/branchService.js

export function setupBranchDeletion(jtoken) {
    
    $('body').on('click', '.deleteBtn', function () {
        const branchName = $(this).attr('branchName');
        const branchId = $(this).attr('branchid');

        $('#branchToDeleteName').html(branchName);
        $('#deletedbranchId').val(branchId);
    });

    $('body').on('click', '#Deletebranch', function () {
       
        const branchId = $('#deletedbranchId').val();
        const url = `branchs?handler=Deletebranch&id=${branchId}`;

        $.ajax({
            type: 'POST',
            url,
            contentType: 'application/json; charset=utf-8',
            data: {},
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${jtoken}`
            },
            success: function () {
                $('#modal-delete').modal('hide');
                $(`.branchHolder[branchid="${branchId}"]`)
                    .animate({ background: 'yellow' }, 1000)
                    .fadeOut(500, function () { $(this).remove(); });
                toastr.success('Branch deleted successfully.');
            },
            error: function (jqXhr) {
                if (jqXhr.status === 401) {
                    window.location.href = 'Index';
                    alert('Your login session expired, please login again.');
                } else {
                    alert('Error: something went wrong, please try again later.');
                }
            }
        });
    });
}
