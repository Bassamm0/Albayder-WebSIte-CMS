const APIURL = $('#APIURI').val();
const jtoken = $('#utoken').val();

const getHeaders = () => ({
  RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
  Authorization: `Bearer ${jtoken}`,
});

export const fetchCompanies = async () => {
  try {
    const response = await $.ajax({
      type: "GET",
      url: `${APIURL}company/all`,
      contentType: "application/json; charset=utf-8",
      headers: getHeaders(),
    });
    return typeof response === 'string' ? JSON.parse(response) : response;
  } catch (error) {
    if (error.status === 401) {
      window.location.href = 'Index';
    } else {
      throw error;
    }
  }
};

export const fetchCompanyBranches = async (companyId) => {
  try {
    const response = await $.ajax({
      type: "POST",
      url: `${APIURL}branch/companybranchs`,
      contentType: "application/json; charset=utf-8",
      data: JSON.stringify({ companyid: parseInt(companyId, 10) }),
      headers: getHeaders(),
    });
    return typeof response === 'string' ? JSON.parse(response) : response;
  } catch (error) {
    console.error('Error fetching branches:', error);
    return [];
  }
};

export const fetchOwnerUsers = async () => {
  try {
    const response = await $.ajax({
      type: "GET",
      url: `${APIURL}user/getownerusers`,
      contentType: "application/json; charset=utf-8",
      headers: getHeaders(),
    });
    return typeof response === 'string' ? JSON.parse(response) : response;
  } catch (error) {
    if (error.status === 401) {
      window.location.href = 'Index';
    } else {
      throw error;
    }
  }
};

export const uploadPreventiveImages = (inputElementId, validationElem, onSuccess) => {
  const files = document.getElementById(inputElementId).files;
  if (!files.length) return;

  const formData = new FormData();
  for (const file of files) {
    formData.append("files", file);
  }

  $.ajax({
    url: `${APIURL}aws/uploadimage`,
    type: 'POST',
    data: formData,
    cache: false,
    contentType: false,
    processData: false,
    headers: getHeaders(),
    success: onSuccess,
    xhr: () => {
      const fileXhr = $.ajaxSettings.xhr();
      if (fileXhr.upload) {
        $(validationElem).children(".progress").show();
        fileXhr.upload.addEventListener("progress", (e) => {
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
};
