$(document).ready(function () {

    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const uploadurl = $('#UPLOADURL').val();
    var obj;

    var table = $("#DrasftTbl").DataTable({
        "responsive": true, "lengthChange": false, "autoWidth": false,
        "buttons": ["copy", "csv", "excel", "pdf", "print"]
    }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');



    $('body').on('click', '.deletePartner', function () {

        var PartnerName = $(this).attr('PartnerName')
        $('#PartnerToDeleteName').html(PartnerName)
        var Partnerid = $(this).attr('PartnerId')
        $('#deletedPartnerId').val(Partnerid);
       
        obj = $(this).parents('ul').parents('div').parents('td').parents('tr')
       
        

    })
    $('body').on('click', '#DeletePartner', function () {

        
        var url = 'Partner?handler=DeletePartner&id=' + $("#deletedPartnerId").val();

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
            toastr["success"]("Partner delete successfuly.")
        });



    })


    $('body').on('click', '.ViewPartner', function () {
        PartnerId = $(this).attr('PartnerId')
        getPartner(PartnerId);
    })

    function getPartner(PartnerId) {
        console.log(PartnerId)
        let html = '';
        const uri = APIURL + "Partner/getPartnerById";

        fetch(uri, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json; charset=utf-8',
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            body: JSON.stringify({ 'id': parseInt(PartnerId) })
        })
            .then(response => response.json())
            .then((data) => {
                // trigger model
                console.log(data)

                html = ` <li class="list-group-item"><span class='ViewDetailsTit'>Name:</span><a href="${uploadurl}${data.fileName}" target="_blank"><img src="${uploadurl}${data.fileName}"style="max-width:400px;" /></a></li>`
                    + ` <li class="list-group-item"><span class='ViewDetailsTit'>URL:</span><a href="${data.url}" target="_blank"> ${data.url}</a></li>`

                  
                $('#PartnerDetails').html(html)
            })
            .catch(error => console.error('Unable to add item.', error));
    }



});