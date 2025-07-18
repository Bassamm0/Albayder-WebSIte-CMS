$(document).ready(function () {

    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const UploadUrl = $('#Uploadlocation').val();



   
    var obj;

    var table = $("#DrasftTbl").DataTable({
        "responsive": true, "lengthChange": false, "autoWidth": false, "ordering": false,
        "buttons": ["copy", "csv", "excel", "pdf", "print"]
    }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');



    $('body').on('click', '.deleteqrcode', function () {

        var qrcodeName = $(this).attr('qrcodeName')
        $('#qrcodeToDeleteName').html(qrcodeName)
        var EquipmentqrcodeId = $(this).attr('EquipmentqrcodeId')
        $('#deletedEquipmentqrcodeId').val(EquipmentqrcodeId);
       
        obj = $(this).parents('ul').parents('div').parents('td').parents('tr')
        obj = $(this).parents('ul').parents('div').parents('td').parents('tr')
       
        

    })
    $('body').on('click', '#Deleteqrcode', function () {

        
        var url = 'qrcode?handler=Deleteqrcode&id=' + $("#deletedEquipmentqrcodeId").val();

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
            toastr["success"]("qrcode delete successfuly.")
        });



    })

    $('body').on('click', '.printqrcode', function () {

        imgurl = $(this).attr('imgurl')
        printImage(imgurl)
    })
    function printImage(imgurl) {
        // Create an img element
        var img = document.createElement('img');

        // Set the source URL of the image
        img.src =imgurl;

        // Set optional attributes if needed
        // img.alt = 'Description of the image';

        // Append the image to the body (you can append it to a specific element if needed)
        document.body.appendChild(img);

        // Wait for the image to load before printing
        img.onload = function () {
            // Initiate the print dialog
            window.print();
            document.body.removeChild(img);
        };
    }

    $('body').on('click', '.Viewqrcode', function () {
   
        EquipmentqrcodeId = $(this).attr('EquipmentqrcodeId')
        getqrcode(EquipmentqrcodeId);
    })

    function getqrcode(EquipmentqrcodeId) {

        let html = '';
        const uri = APIURL + "qrcode/getequipmentqrcodebyid";

        fetch(uri, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json; charset=utf-8',
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            body: JSON.stringify({ 'id': parseInt(EquipmentqrcodeId) })
        })
            .then(response => response.json())
            .then((data) => {
                // trigger model
                console.log(data)

                //html = ` <li class="list-group-item"><span class='ViewDetailsTit'>Id:</span> ${data.equipmentqrcodeId}</li>`
                //html += ` <li class="list-group-item"><span class='ViewDetailsTit'>Equipment Name:</span> ${data.equipmentname}</li>`
                //html += ` <li class="list-group-item"><span class='ViewDetailsTit'>SerialNo:</span> ${data.serialNo}</li>`
                html += ` <img src="${UploadUrl}${data.fileName}" />`
               
                  
                $('#qrcodeDetails').html(html)
            })
            .catch(error => console.error('Unable to add item.', error));
    }


    $('body').on('click', '.Downloadqrcode', function () {

        serialNumber = $(this).attr('serialNumber')
        window.location.href = '/qrcode?handler=Download&serial=' + serialNumber;
    })

});