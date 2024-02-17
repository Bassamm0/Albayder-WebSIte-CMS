$(document).ready(function () {

    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const uploadurl = $('#UPLOADURL').val();
    var obj;

    var table = $("#DrasftTbl").DataTable({
        "responsive": true, "lengthChange": false, "autoWidth": false,
        "buttons": ["copy", "csv", "excel", "pdf", "print"]
    }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');



    $('body').on('click', '.deletemainScroll', function () {

        var mainScrollId = $(this).attr('mainScrollId')
        $('#mainScrollToDeleteName').html(mainScrollId)
        var mainScrollid = $(this).attr('mainScrollId')
        $('#deletedmainScrollId').val(mainScrollid);
       
        obj = $(this).parents('ul').parents('div').parents('td').parents('tr')
       
    })


    $('body').on('click', '#DeletemainScroll', function () {

        
        var url = 'mainScroll?handler=DeletemainScroll&id=' + $("#deletedmainScrollId").val();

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
            toastr["success"]("mainScroll delete successfuly.")
        });



    })


    $('body').on('click', '.ViewmainScroll', function () {
        mainScrollId = $(this).attr('mainScrollId')
        getmainScroll(mainScrollId);
    })

    function getmainScroll(mainScrollId) {
        console.log(mainScrollId)
        let html = '';
        const uri = APIURL + "mainScroll/getmainScrollById";

        fetch(uri, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json; charset=utf-8',
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            body: JSON.stringify({ 'id': parseInt(mainScrollId) })
        })
            .then(response => response.json())
            .then((data) => {
                // trigger model
                console.log(data)

                html = ` <li class="list-group-item"><span class='ViewDetailsTit'>Name:</span> ${data.mainScrollId}</li>`
                    + ` <li class="list-group-item"><span class='ViewDetailsTit'>Image:</span><a href="${uploadurl+data.mainScrollImage}" target="_blank">${data.mainScrollImage}</a></li>`
                    + ` <li class="list-group-item"><span class='ViewDetailsTit'>Content:</span> ${data.mainScrollContent}</li>`
                  
                $('#mainScrollDetails').html(html)
            })
            .catch(error => console.error('Unable to add item.', error));
    }



});