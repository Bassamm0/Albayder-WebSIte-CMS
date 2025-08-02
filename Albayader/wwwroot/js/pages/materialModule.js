// materialModule.js

let table;
let selectedRow;


const APIURL = $('#APIURI').val();
const jtoken = $('#utoken').val();
initMaterialModule(APIURL, jtoken);
export function initMaterialModule(APIURL, jtoken) {
    initDataTable();
    bindDeleteHandlers(APIURL);
    bindViewHandler(APIURL, jtoken);
}

function initDataTable() {
    table = $('#DrasftTbl').DataTable({
        responsive: true,
        lengthChange: false,
        autoWidth: false,
        buttons: ['copy', 'csv', 'excel', 'pdf', 'print']
    });

    table.buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');
}

function bindDeleteHandlers(APIURL) {
    $('body').on('click', '.deleteMaterial', function () {
        const materialName = $(this).attr('materialName');
        const materialId = $(this).attr('materialId');

        $('#MaterialToDeleteName').text(materialName);
        $('#deletedMaterialId').val(materialId);
        selectedRow = $(this).closest('tr');
    });

    $('body').on('click', '#DeleteMaterial', function () {
        const id = $('#deletedMaterialId').val();
        const url = `materials?handler=DeleteMaterial&id=${id}`;

        $.ajax({
            type: 'POST',
            url: url,
            contentType: 'application/json; charset=utf-8',
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val()
            }
        })
            .done(() => {
                $('#delClose').click();
                if (selectedRow) {
                    table.row(selectedRow).remove().draw();
                }
                toastr.success('Material deleted successfully.');
            })
            .fail((jqXhr) => {
                if (jqXhr.status === 401) {
                    alert('Session expired. Please login again.');
                    window.location.href = 'Index';
                } else {
                    alert('Error: Something went wrong, please try again later.');
                }
            });
    });
}

function bindViewHandler(APIURL, jtoken) {
    $('body').on('click', '.ViewMaterial', function () {
        const materialId = $(this).attr('materialId');
        fetchMaterialDetails(APIURL, jtoken, materialId);
    });
}

function fetchMaterialDetails(APIURL, jtoken, materialId) {
    const uri = `${APIURL}material/getmaterial`;

    fetch(uri, {
        method: 'POST',
        headers: {
            Accept: 'application/json',
            'Content-Type': 'application/json; charset=utf-8',
            RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
            Authorization: `Bearer ${jtoken}`
        },
        body: JSON.stringify({ id: parseInt(materialId) })
    })
        .then(res => res.json())
        .then(data => {
            const html = `
                <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Name}:</span> ${data.materialName}</li>
                <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Price}:</span> ${data.price}</li>
                <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Description}:</span> ${data.description}</li>
            `;
            $('#materialDetails').html(html);
        })
        .catch(err => {
            console.error('Unable to load material.', err);
        });
}
