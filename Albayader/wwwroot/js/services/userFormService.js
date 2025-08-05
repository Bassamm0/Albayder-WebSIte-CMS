// userFormService.js
export function populate(text, val, controlId) {
    $(controlId).append(`<option value="${val}">${text}</option>`);
}

export function getCountries(APIURL) {
    let displayName;
    $.ajax({
        url: `${APIURL}company/getcountries`,
        type: 'GET',
        dataType: 'json',
        async: false,
        success(data) {
            const list = Array.isArray(data) ? data : JSON.parse(data);
            $('#ddCountry, #ddNationality').html(`<option value="">${window.i18n?._Select_Country}</option>`);
            list.forEach(({ name, countryId,nameAr }) => {

                if(window.currentCulture === 'ar') {
                        displayName=nameAr
                    }else{
                    displayName=name
                    }
                  
                const text = $.trim(name);
                populate(displayName, countryId, '#ddNationality');
                populate(displayName, countryId, '#ddCountry');
            });
        },
        error(jqXhr) {
            if (jqXhr.status === 401) {
                alert(' Your login session expired, Please login again.');
                window.location.href = 'Index';
                return;
            }
            alert('Error: something went wrong, please try again later');
            $('#ddCountry, #ddNationality').append('<option value="">Data Not Loaded  ...</option>');
        }
    });
}

export function getPositions(APIURL) {
     let displayName;
    $.ajax({
        url: `${APIURL}user/getpostions`,
        type: 'GET',
        dataType: 'json',
        async: false,
        success(data) {
            const list = Array.isArray(data) ? data : JSON.parse(data);
            console.log(data)
            $('#ddPosition').html(`<option value="">${window.i18n?._Select_Position}</option>`);
            list.forEach(({ name, positionId,nameAr }) => {
                  if(window.currentCulture === 'ar') {
                        displayName=nameAr
                    }else{
                    displayName=name
                    }
               
                const text = $.trim(displayName);
                populate(text, positionId, '#ddPosition');
            });
        },
        error() {
            $('#ddPosition').append('<option value="">Data Not Loaded  ...</option>');
        }
    });
}

export function getCompanyBranch(APIURL, jtoken, companyId) {
    $.ajax({
        type: "POST",
        url: `${APIURL}branch/companybranchs`,
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ companyid: companyId }),
        async: false,
        headers: {
            RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
            Authorization: `Bearer ${jtoken}`,
        },
        success(data) {
            const list = Array.isArray(data) ? data : JSON.parse(data);
            $('#ddBranch').html(`<option value="">${window.i18n?._Select_Branch}</option>`);
            list.forEach(({ branchName, branchId }) => {
                const text = $.trim(branchName);
                populate(text, branchId, '#ddBranch');
            });
        },
        error() {
            $('#ddBranch').append('<option value="">Data Not Loaded  ...</option>');
        }
    });
}

export function emailValidation(APIURL, jtoken, email, onSuccess) {
    $.ajax({
        type: "POST",
        url: `${APIURL}user/isemailexist`,
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ email }),
        async: false,
        headers: {
            RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
            Authorization: `Bearer ${jtoken}`,
        },
        success(data) {
            if (data) {
                $("#emailErrorMessage").html(window.i18n?._Sorry_the_email_already_exist_please_use_another_email);
                toastr.warning("User already exist.");
            } else {
                onSuccess();
            }
        },
        error() {
            console.error('Error in email validation');
        }
    });
}
