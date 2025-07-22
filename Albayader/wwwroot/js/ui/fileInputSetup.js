export const setupMultiFileInput = () => {
    $(".fileImage").fileinput({
        initialPreviewAsData: true,
        allowedFileExtensions: ['jpg', 'png', 'gif', 'jpeg', 'pdf', 'mov', 'mp4'],
        showUpload: false,
        showCaption: false,
        maxFileSize: 4000,
        browseClass: "btn btn-primary btn-lg",
        previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
        showUploadedThumbs: false,
        showRemove: true,
        maxFileCount: 5,
    });
};
export const setupMultiFileInputWithUpload = () => {
    $(".fileImage").fileinput({
   initialPreviewAsData: true,
    allowedFileExtensions: ["jpg", "png", "gif", "jpeg", "pdf"],
    showUpload: true,
    showCaption: false,
    maxFileSize: 4000,
    browseClass: "btn btn-primary btn-lg",
    previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
    showUploadedThumbs: false,
    showRemove: true,
    maxFileCount: 5,
    });
};
export const setupSingleFileInput = () => {
    $(".fileImage").fileinput({
        initialPreviewAsData: true,
        allowedFileExtensions: ['jpg', 'png', 'gif', 'jpeg', 'pdf', 'mov', 'mp4'],
        showUpload: false,
        showCaption: false,
        maxFileSize: 4000,
        browseClass: "btn btn-primary btn-lg",
        previewFileIcon: "<i class='glyphicon glyphicon-king'></i>",
        showUploadedThumbs: false,
        showRemove: true,
        maxFileCount: 1,
    });
};
