$(document).ready(function () {

    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    
    var obj;

    var table = $("#DrasftTbl").DataTable({
        "responsive": true, "lengthChange": false, "autoWidth": false, "ordering": false,
        "buttons": ["copy", "csv", "excel", "pdf", "print"]
    }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');



    $('body').on('click', '.deleteProducts', function () {

        var productName = $(this).attr('productName')
        $('#ProductsToDeleteName').html(productName)
        var productId = $(this).attr('productId')
        $('#deletedproductId').val(productId);
       
        obj = $(this).parents('ul').parents('div').parents('td').parents('tr')
       
        

    })
    $('body').on('click', '#DeleteProducts', function () {

        
        var url = 'products?handler=DeleteProducts&id=' + $("#deletedproductId").val();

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
            toastr["success"]("Products delete successfuly.")
        });



    })


    $('body').on('click', '.ViewProducts', function () {
   
        productId = $(this).attr('productId')
        getProducts(productId);
    })

    function getProducts(productId) {

        let html = '';
        const uri = APIURL + "Products/getProductById";

        fetch(uri, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json; charset=utf-8',
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            body: JSON.stringify({ 'id': parseInt(productId) })
        })
            .then(response => response.json())
            .then((data) => {
                // trigger model
                console.log(data)

                html = ` <li class="list-group-item"><span class='ViewDetailsTit'>Id:</span> ${data.productId}</li>`
                html += ` <li class="list-group-item"><span class='ViewDetailsTit'>Name:</span> ${data.productName}</li>`
                html += ` <li class="list-group-item"><span class='ViewDetailsTit'>Code:</span> ${data.productCode}</li>`
                html += ` <li class="list-group-item"><span class='ViewDetailsTit'>Brief:</span> ${data.brief}</li>`
                html += ` <li class="list-group-item"><span class='ViewDetailsTit'>Category:</span> ${data.productCategoryName}</li>`
                html += ` <li class="list-group-item"><span class='ViewDetailsTit'>Sub Category:</span> ${data.productCategoryName}</li>`

                html += ` <li class="list-group-item"><span class='ViewDetailsTit'>Price:</span> ${data.price}</li>`
                html += ` <li class="list-group-item"><span class='ViewDetailsTit'>Description:</span> ${data.productDescription}</li>`

                  
                $('#ProductsDetails').html(html)
            })
            .catch(error => console.error('Unable to add item.', error));
    }



});