$(document).ready(function () {

    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    
    var obj;

    var table = $("#DrasftTbl").DataTable({
        "responsive": true, "lengthChange": false, "autoWidth": false,
        "buttons": ["copy", "csv", "excel", "pdf", "print"]
    }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');



    $('body').on('click', '.deleteProductSubcategory', function () {

        var ProductSubcategoryName = $(this).attr('ProductSubcategoryName')
        $('#ProductSubcategoryToDeleteName').html(ProductSubcategoryName)
        var ProductSubcategoryId = $(this).attr('ProductSubcategoryId')
        $('#deletedProductSubcategoryId').val(ProductSubcategoryId);
       
        obj = $(this).parents('ul').parents('div').parents('td').parents('tr')
       
        

    })
    $('body').on('click', '#DeleteProductSubcategory', function () {

        
        var url = 'subcategory?handler=DeleteProductSubcategory&id=' + $("#deletedProductSubcategoryId").val();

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
            toastr["success"]("ProductSubcategory delete successfuly.")
        });



    })


    $('body').on('click', '.ViewProductSubcategory', function () {
   
        ProductSubcategoryId = $(this).attr('ProductSubcategoryId')

        getProductSubcategory(ProductSubcategoryId);
    })

    function getProductSubcategory(ProductSubcategoryId) {
        console.log(ProductSubcategoryId)
        let html = '';
        const uri = APIURL + "ProductSubcategory/getProductSubcategoryById";

        fetch(uri, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json; charset=utf-8',
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            body: JSON.stringify({ 'id': parseInt(ProductSubcategoryId) })
        })
            .then(response => response.json())
            .then((data) => {
                // trigger model
                console.log(data)

                html = ` <li class="list-group-item"><span class='ViewDetailsTit'>Id:</span> ${data.productSubcategoryId}</li>`
                html += ` <li class="list-group-item"><span class='ViewDetailsTit'>Name:</span> ${data.productSubcategoryName}</li>`

                  
                $('#ProductSubcategoryDetails').html(html)
            })
            .catch(error => console.error('Unable to add item.', error));
    }



});