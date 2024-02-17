$(document).ready(function () {

    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const uploadurl = $('#UPLOADURL').val();

    var obj;

    var table = $("#DrasftTbl").DataTable({
        "responsive": true, "lengthChange": false, "autoWidth": false, "ordering": false,
        "buttons": ["copy", "csv", "excel", "pdf", "print"]
    }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');



    $('body').on('click', '.deleteProductCategory', function () {

        var productCategoryName = $(this).attr('productCategoryName')
        $('#ProductCategoryToDeleteName').html(productCategoryName)
        var productCategoryId = $(this).attr('productCategoryId')
        $('#deletedproductCategoryId').val(productCategoryId);
       
        obj = $(this).parents('ul').parents('div').parents('td').parents('tr')
       
        

    })
    $('body').on('click', '#DeleteProductCategory', function () {

        
        var url = 'category?handler=DeleteProductCategory&id=' + $("#deletedproductCategoryId").val();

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
            toastr["success"]("ProductCategory delete successfuly.")
        });



    })


    $('body').on('click', '.ViewProductCategory', function () {
   
        productCategoryId = $(this).attr('productCategoryId')

        getProductCategory(productCategoryId);
    })

    function getProductCategory(productCategoryId) {
        console.log(productCategoryId)
        let html = '';
        const uri = APIURL + "ProductCategory/getProductCategoryById";

        fetch(uri, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json; charset=utf-8',
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            body: JSON.stringify({ 'id': parseInt(productCategoryId) })
        })
            .then(response => response.json())
            .then((data) => {
                // trigger model
                console.log(data)

                html = ` <li class="list-group-item"><span class='ViewDetailsTit'>Id:</span> ${data.productCategoryId}</li>`
                    + ` <li class="list-group-item"><span class='ViewDetailsTit'>fileName:</span> <a href="${uploadurl}${data.fileName}" target="_blank"><img src="${uploadurl}${data.fileName}"style="max-width:400px;" /></a></li>`
                    + ` <li class="list-group-item"><span class='ViewDetailsTit'>Name:</span> ${data.productCategoryName}</li>`
                    + ` <li class="list-group-item"><span class='ViewDetailsTit'>Name:</span> ${data.description}</li>`

                  
                $('#ProductCategoryDetails').html(html)
            })
            .catch(error => console.error('Unable to add item.', error));
    }



});