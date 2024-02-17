$(document).ready(function () {
    const APIURL = $('#APIURI').val();
    const UploadUrl = $('#Uploadlocation').val();
    const _ServiceId = $('#serviceid').val()

    for (var i = 1; i < parseInt($('#galleryCount').val()) + 1; i++) {
        var elemId = 'gallery{' + i + '}';
        touchTouch(document.getElementById(elemId).querySelectorAll('.magnifier'));


    }
    //print safari 

    if (navigator.userAgent.includes('Safari')) {
        window.onbeforeprint = function () {
            document.body.innerHTML += '<style>@page { margin: 0; }</style>';
            window.setTimeout(window.print, 0);
            window.onafterprint = function () {
                window.location.reload();
            };
        };
    }
    

})