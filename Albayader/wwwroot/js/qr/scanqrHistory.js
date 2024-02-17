
$(document).ready(function () {

    const APIURL = $('#APIURI').val();

    var controlId;
    $('#closebtn').css('display', 'none')

    var video = document.createElement("video");
    var canvasElement = document.getElementById("canvas");
    var canvas = canvasElement.getContext("2d");
    var loadingMessage = document.getElementById("loadingMessage");


   
    $('body').on('click', '.startscan', function () {
      
        startScan()
    })

    function startScan() {
        navigator.mediaDevices.getUserMedia({ video: { facingMode: "environment" } }).then(function (stream) {
            video.srcObject = stream;
            video.setAttribute("playsinline", true); // required to tell iOS safari we don't want fullscreen
            video.play();
            requestAnimationFrame(tick);
        });
        $('#closebtn').css('display', 'block')
    }


    $('body').on('click', '#closebtn,#modelclose', function () {
        closeScan()
    })


    function closeScan() {
        $('#closebtn').click()
        if (video.srcObject) {
            const tracks = video.srcObject.getTracks();

            tracks.forEach(track => track.stop());
            video.srcObject = null;
            canvasElement.hidden = true;
        }
        $('#closebtn').css('display', 'none')

        // Additional cleanup or logic for stopping the camera goes here
    }
    function tick() {
        loadingMessage.innerText = "⌛ Loading video..."
        if (video.readyState === video.HAVE_ENOUGH_DATA) {
            loadingMessage.hidden = true;
            canvasElement.hidden = false;
           

            canvasElement.height = video.videoHeight;
            canvasElement.width = video.videoWidth;
            canvas.drawImage(video, 0, 0, canvasElement.width, canvasElement.height);
            var imageData = canvas.getImageData(0, 0, canvasElement.width, canvasElement.height);
            var code = jsQR(imageData.data, imageData.width, imageData.height, {
                inversionAttempts: "dontInvert",
            });
            if (code) {
               

                const keyValuePairs = code.data.split(',');
                const keyValueObject = {};
                keyValuePairs.forEach(pair => {
                    const [key, value] = pair.split(':');
                    keyValueObject[key] = value;
                });
                var qrid = keyValueObject['qrid']
                var serial = keyValueObject['serial']

                console.log('data',code.data)
                console.log(qrid)
                getqrcode(qrid, serial)
          
                $('#scanModal').modal('hide');
                closeScan()
            } else {
                console.log('no qr code ')


            }
        }
        requestAnimationFrame(tick);
    }
    
    function getqrcode(eqid, sr) {
        var url = 'equipmentHistory?handler=History&eqid=' + eqid + '&sr=' + sr;
        window.location.href = url;
       
    }



})

