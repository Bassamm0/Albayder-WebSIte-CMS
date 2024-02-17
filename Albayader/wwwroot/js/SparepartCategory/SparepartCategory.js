$(document).ready(function () {

    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const uploadurl = $('#UPLOADURL').val();
    var obj;

    var table = $("#DrasftTbl").DataTable({
        "responsive": true, "lengthChange": false, "autoWidth": false,
        "buttons": ["copy", "csv", "excel", "pdf", "print"]
    }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');



    $('body').on('click', '.deleteSpareparteCategory', function () {

        var SpareparteCategoryName = $(this).attr('SpareparteCategoryName')
        $('#SpareparteCategoryToDeleteName').html(SpareparteCategoryName)
        var SpareparteCategoryid = $(this).attr('SpareparteCategoryId')
        $('#deletedSpareparteCategoryId').val(SpareparteCategoryid);
       
        obj = $(this).parents('ul').parents('div').parents('td').parents('tr')
       
        

    })
    $('body').on('click', '#DeleteSpareparteCategory', function () {

        
        var url = 'SparePartCategory?handler=DeleteSpareparteCategory&id=' + $("#deletedSpareparteCategoryId").val();

        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            // dataType: "json",
            data: {},
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val()
            },
            success: function (data, status, xhr) {   // success callback function

            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                if (jqXhr.status == 401) {
                    window.location.href = 'Index';
                    alert(' Your login session expired, Please login again.');
                    return;
                } else {
                    alert('Error: something went wronge please try again later');

                }
            }

        }).done(function () {

            $('#delClose').click();
            // datatable redraw
            obj.remove()
            table.clear().draw();
            toastr["success"]("SpareparteCategory delete successfuly.")
        });



    })


    $('body').on('click', '.ViewSpareparteCategory', function () {
        SpareparteCategoryId = $(this).attr('SpareparteCategoryId')

        getSpareparteCategory(SpareparteCategoryId);
    })

    function getSpareparteCategory(SpareparteCategoryId) {
        console.log(SpareparteCategoryId)
        let html = '';
        const uri = APIURL + "SparepartCategory/getSpareparteCategory";

        fetch(uri, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json; charset=utf-8',
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            body: JSON.stringify({ 'id': parseInt(SpareparteCategoryId) })
        })
            .then(response => response.json())
            .then((data) => {
                // trigger model
                console.log(data)

                html = ` <li class="list-group-item"><span class='ViewDetailsTit'>Name:</span> ${data.spareparteCategoryName}</li>`
                html += ` <li class="list-group-item"><span class='ViewDetailsTit'>Description:</span> ${data.description}</li>`
                     
                $('#SpareparteCategoryDetails').html(html)
            })
            .catch(error => console.error('Unable to add item.', error));
    }



});