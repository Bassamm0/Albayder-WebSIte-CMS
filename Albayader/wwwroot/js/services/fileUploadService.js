export const setupFileUploadHandlers = (APIURL, jtoken) => {
    $(".custom-file-input").on("change", function () {
        const fileName = $(this).val().split("\\").pop();
        $(this).siblings(".custom-file-label").addClass("selected").html(fileName);

        if (fileName) {
            $('#RemoveLogobtn').show();
            $('#UploadLogobtn').show();
        } else {
            $('#RemoveLogobtn').hide();
            $('#UploadLogobtn').hide();
        }
    });

    $('#UploadLogobtn').on('click', () => {
        const fileInput = $("#logoFile")[0].files[0];
        if (!fileInput) {
            $('#uploadError').html('Please select a file to upload.');
            return;
        }

        const formData = new FormData();
        formData.append("files", fileInput);

        $.ajax({
            url: `${APIURL}fileupload/upload`,
            type: 'POST',
            data: formData,
            cache: false,
            contentType: false,
            processData: false,
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken
            },
            success: (data) => {
                $("#fileProgress").hide();
                $("#lblMessage").html(`<b>${data}</b> has been uploaded.`);
                $("#uploadedfile").val(data);
                $('#uploadError').html('');
                $('#logoFile').val('');
                $('#RemoveLogobtn').hide();
                $('#UploadLogobtn').hide();
            },
            error: (xhr) => {
                if (xhr.status === 401) {
                    alert('Session expired. Please login again.');
                    window.location.href = 'Index';
                }
            },
            xhr: () => {
                const fileXhr = $.ajaxSettings.xhr();
                if (fileXhr.upload) {
                    $("progress").show();
                    fileXhr.upload.addEventListener("progress", function (e) {
                        if (e.lengthComputable) {
                            $("#fileProgress").attr({
                                value: e.loaded,
                                max: e.total
                            });
                        }
                    }, false);
                }
                return fileXhr;
            }
        });
    });

    $('#RemoveLogobtn').on('click', () => {
        $('#logoFile').next('label').html('Select a file');
        $('#logoFile').val('');
        $('#RemoveLogobtn').hide();
        $('#UploadLogobtn').hide();
    });
};
