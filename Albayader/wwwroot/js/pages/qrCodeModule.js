$(document).ready(() => {
    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const UploadUrl = $('#Uploadlocation').val();
    let selectedRow = null;

    const table = $("#DrasftTbl").DataTable({
        responsive: true,
        lengthChange: false,
        autoWidth: false,
        ordering: false,
        buttons: ["copy", "csv", "excel", "pdf", "print"]
    });

    table.buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');

    // 🗑 Delete Setup
    $('body').on('click', '.deleteqrcode', function () {
        const qrcodeName = $(this).attr('qrcodeName');
        const id = $(this).attr('EquipmentqrcodeId');
        $('#qrcodeToDeleteName').text(qrcodeName);
        $('#deletedEquipmentqrcodeId').val(id);

        selectedRow = $(this).closest('tr');
    });

    $('body').on('click', '#Deleteqrcode', () => {
        const id = $('#deletedEquipmentqrcodeId').val();
        const url = `qrcode?handler=Deleteqrcode&id=${id}`;

        $.ajax({
            type: "POST",
            url,
            contentType: "application/json; charset=utf-8",
            data: {},
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val()
            },
            success: () => { },
            error: (jqXhr) => {
                if (jqXhr.status === 401) {
                    window.location.href = 'Index';
                    alert('Your login session expired, please login again.');
                } else {
                    alert('Error: something went wrong. Please try again later.');
                }
            }
        }).done(() => {
            $('#delClose').click();
            if (selectedRow) selectedRow.remove();
           
            toastr.success("QR code deleted successfully.");
        });
    });

    // 🖨 Print QR
    $('body').on('click', '.printqrcode', function () {
        const imgUrl = $(this).attr('imgurl');
        printImage(imgUrl);
    });

    const printImage = (imgUrl) => {
        const img = document.createElement('img');
        img.src = imgUrl;
        img.onload = () => {
            document.body.appendChild(img);
            window.print();
            document.body.removeChild(img);
        };
    };

    // 🔍 View QR
    $('body').on('click', '.Viewqrcode', function () {
        const id = $(this).attr('EquipmentqrcodeId');
        fetchQRCode(id);
    });

    const fetchQRCode = (id) => {
        const uri = `${APIURL}qrcode/getequipmentqrcodebyid`;

        fetch(uri, {
            method: 'POST',
            headers: {
                Accept: 'application/json',
                'Content-Type': 'application/json; charset=utf-8',
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${jtoken}`,
            },
            body: JSON.stringify({ id: parseInt(id, 10) })
        })
            .then(res => res.json())
            .then(data => {
                const html = `<img src="${UploadUrl}${data.fileName}" />`;
                $('#qrcodeDetails').html(html);
            })
            .catch(err => console.error('Unable to fetch QR code.', err));
    };

    // ⬇ Download
    $('body').on('click', '.Downloadqrcode', function () {
        const serial = $(this).attr('serialNumber');
        window.location.href = `/qrcode?handler=Download&serial=${serial}`;
    });
});
