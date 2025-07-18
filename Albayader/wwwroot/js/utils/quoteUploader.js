export function initQuoteUpload() {
    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();

    $("body").on("click", "#UploadLogobtn", function () {
        const file = $("#logoFile")[0].files[0];
        if (!file) return $('#uploadError').html('Please select a file to upload.');

        const formData = new FormData();
        formData.append("files", file);

        $.ajax({
            url: `${APIURL}fileupload/upload`,
            type: 'POST',
            data: formData,
            cache: false,
            contentType: false,
            processData: false,
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: (data) => {
                $("#fileProgress").hide();
                $("#lblMessage").html(`<b>${data}</b> has been uploaded.`);
                $("#uploadedfile").val(data);
                $('#uploadError').html('');
                $('#logoFile').val('');
                $('#RemoveLogobtn, #UploadLogobtn').hide();
            },
            xhr: function () {
                const xhr = $.ajaxSettings.xhr();
                if (xhr.upload) {
                    $("progress").show();
                    xhr.upload.addEventListener("progress", function (e) {
                        if (e.lengthComputable) {
                            $("#fileProgress").attr({ value: e.loaded, max: e.total });
                        }
                    });
                }
                return xhr;
            }
        });
    });

    $("body").on("click", "#RemoveLogobtn", () => {
        $('#logoFile').val('').next('label').html('Select a file');
        $('#RemoveLogobtn, #UploadLogobtn').hide();
    });
}
