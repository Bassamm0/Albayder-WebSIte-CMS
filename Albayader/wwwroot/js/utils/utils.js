export function populate(text, val, controlId) {
    $(controlId).append(`<option value="${val}">${text}</option>`);
}

export function handleCustomFileInput() {
    $(".custom-file-input").on("change", function () {
        const fileName = $(this).val().split("\\").pop();
        $(this).siblings(".custom-file-label").addClass("selected").html(fileName);
        if (fileName.length > 120) {
            alert("Filename can't be more than 100 characters.");
            return;
        }
        if (fileName) {
            $('#RemoveLogobtn, #UploadLogobtn').show();
        } else {
            $('#RemoveLogobtn, #UploadLogobtn').hide();
        }
    });
}
