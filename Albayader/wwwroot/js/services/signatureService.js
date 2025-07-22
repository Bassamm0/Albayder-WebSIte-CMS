export const uploadImage = async ({ url, formData, jtoken, validationElem }) => {
  return new Promise((resolve, reject) => {
    $.ajax({
      url,
      type: 'POST',
      data: formData,
      cache: false,
      contentType: false,
      processData: false,
      headers: {
        RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
        Authorization: `Bearer ${jtoken}`,
      },
      xhr: function () {
        const fileXhr = $.ajaxSettings.xhr();
        if (fileXhr.upload && validationElem) {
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
      },
      success: resolve,
      error: reject
    });
  });
};

export const completeService = async ({ url, data, jtoken }) => {
  return new Promise((resolve, reject) => {
    $.ajax({
      type: "POST",
      url,
      contentType: "application/json; charset=utf-8",
      data: JSON.stringify(data),
      headers: {
        RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
        Authorization: `Bearer ${jtoken}`,
      },
      success: resolve,
      error: reject
    });
  });
};