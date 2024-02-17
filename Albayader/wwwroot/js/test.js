$(document).ready(function () {
    const APIURL = 'https://localhost:44322/API/';




    getfiles();
    function getfiles() {

        $.ajax({
            url: APIURL + "aws/getawsfiles",
            type: 'GET',
            dataType: 'json',
            async: false,
            success: function (data, textStatus, jqXhr) {
                var arrUpdates = (typeof data) == 'string' ? eval('(' + data + ')') : data;

                var html = ``;
                for (var i = 0; i < arrUpdates.length; i++) {


                    html += `<div>${arrUpdates[i]}</div><button filename="${arrUpdates[i]}" class="deletefile">delete</button>`;
                    html += `<button filename="${arrUpdates[i]}" class="showfile">show</button>`;
                    html += `<img filenameimg="${arrUpdates[i]}" style="width:100px;height:100px" />`;
                    getFileUrl(arrUpdates[i])

                }
                $('#mainholder').html(html)
                //for (var i = 0; i < arrUpdates.length; i++) {
                //    getFileUrl(arrUpdates[i])
                //}

            },
            error: function (jqXhr, textStatus, errorThrown) {
                if (jqXhr.status == 401) {
                    window.location.href = 'Index';
                    alert(' Your login session expired, Please login again.');
                    return;
                } else {
                    alert('Error: something went wronge please try again later');

                }

                console.log('Error in Operation');
            }
        });

    }



    //upload

    var InputElmentid = 'PicturesBeforeFix1';
    var validationElem = 'fielUploadValidationHolder';


    $('body').on('click', '.fileinput-upload-button', function () {

        uploadImages(InputElmentid, validationElem)


    })



    function uploadImages(InputElmentid, validationElem) {

        var files = document.getElementById(InputElmentid).files
        var formData = new FormData();

        // Loop through files
        for (var i = 0; i < files.length; i++) {
            var file = files[i];
            formData.append("files", file);

        }

        formData.append("serviceDetailsId", 1);
        formData.append("pictureTypeId", 1);



        $.ajax({
            url: APIURL + 'aws/uploadserviceimages',
            type: 'POST',
            data: formData,
            cache: false,
            contentType: false,
            processData: false,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val()

            },
            success: function (data) {
                var arrUpdates = (typeof data) == 'string' ? eval('(' + data + ')') : data;
                console.log(arrUpdates)
                getfiles();
            },
            xhr: function () {
                var fileXhr = $.ajaxSettings.xhr();
                if (fileXhr.upload) {
                    $(validationElem).children(".progress").show();
                    fileXhr.upload.addEventListener("progress", function (e) {
                        if (e.lengthComputable) {
                            $(validationElem).children("progress").attr({
                                value: e.loaded,
                                max: e.total
                            });
                        }
                    }, false);
                }
                return fileXhr;
            }
        });

    }

    //delete


    $('body').on('click', '.deletefile', function () {



        var file = $(this).attr('filename')
        //var url = 'manage?handler=Delete';

        //$.ajax({
        //    type: "POST",
        //    url: url + '&name=' + file,
        //    contentType: "application/json; charset=utf-8",
        //    // dataType: "json",
        //    data: {},
        //    headers: {
        //        RequestVerificationToken:
        //            $('input:hidden[name="__RequestVerificationToken"]').val()
        //    },
        //    success: function (data, status, xhr) {   // success callback function

        //    },
        //    error: function (jqXhr, textStatus, errorMessage) { // error callback
        //        if (jqXhr.status == 401) {
        //            window.location.href = 'Index';
        //            alert(' Your login session expired, Please login again.');
        //            return;
        //        } else {
        //            alert('Error: something went wronge please try again later');

        //        }
        //    }

        //}).done(function () {

        //});

        fetch(APIURL + 'aws/deleteobject', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val()
            },
            body: JSON.stringify({ file: file })
        }).then(response => {

            console.log(response)
            getfiles();
            // Handle the response from the server
        }).catch(error => {
            // Handle any errors that occur
            console.log(error)
        });



    })

    $('body').on('click', '.showfile', function () {



        var file = $(this).attr('filename')
        getFileUrl(file);


    })

    function getFileUrl(file) {
        var filename;
        fetch(APIURL + 'aws/getobjecturl', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val()
            },
            body: JSON.stringify({ file: file })
        }).then(response => response.text())
            .then(data => {
                // Here, `data` is the parsed JSON response
                filename = data;
                $('img[filenameimg="' + file + '"]').attr('src', data);
                console.log(filename)

            })
            .catch(error => console.error(error));

        return filename;
    }




    //async function getFileUrl(file) {
    //    try {
    //        const response = await fetch(APIURL + 'aws/getobjecturl', {
    //            method: 'POST',
    //            headers: {
    //                'Content-Type': 'application/json',
    //                RequestVerificationToken:
    //                    $('input:hidden[name="__RequestVerificationToken"]').val()
    //            },
    //            body: JSON.stringify({ file: file })
    //        });

    //        const data = await response.text();
    //        // Here, `data` is the parsed JSON response
    //        return data;
    //        // Update the web page with the data

    //    } catch (error) {
    //        console.error(error);
    //    }
    //}
})