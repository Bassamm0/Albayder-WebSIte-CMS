
export const loadCountries = (APIURL, jtoken) => {
    const $countryDropdown = $("#ddCountry");
    const selectedCountryId = $countryDropdown.data('selected');

    $countryDropdown.html('');
    let displayName;
    $.ajax({
        url: `${APIURL}company/getcountries`,
        type: 'GET',
        dataType: 'json',
        async: false,
        headers: {
            RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
            Authorization: 'Bearer ' + jtoken
        },
        success: (data) => {
            const countries = typeof data === 'string' ? JSON.parse(data) : data;
                console.log(data)
            $countryDropdown.append(`<option value="">${window.i18n?._Select_Country}<option>`);

            countries.forEach(({ countryId, name,nameAr }) => {
                if(window.currentCulture === 'ar') {
                        displayName=nameAr
                    }else{
                        displayName=name
                    }
                  
                const isSelected = selectedCountryId && countryId == selectedCountryId ? 'selected' : '';
                $countryDropdown.append(`<option value="${countryId}" ${isSelected}>${displayName}</option>`);
           
            });
             loadCities(APIURL, jtoken, selectedCountryId);

            // Initialize Select2 after options are populated
            $countryDropdown.select2();
        },
        error: () => {
            $countryDropdown.append('<option value="">Data Not Loaded ...</option>');
            console.error('Failed to load country list.');
        }
    });
};

export const loadCities = (APIURL, jtoken,_countryId) => {
    const $cityDropdown = $("#ddEmirates");
    const selectedCityId = $cityDropdown.data('selected');

    $cityDropdown.html('');
    let displayName;
    $.ajax({
        url: `${APIURL}company/getCities`,
        type: 'POST',
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ countryId: parseInt(_countryId) }),
        async: false,
        headers: {
            RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
            Authorization: 'Bearer ' + jtoken
        },
        success: (data) => {
            const countries = typeof data === 'string' ? JSON.parse(data) : data;
                console.log(data)
            $cityDropdown.append(`<option value="">${window.i18n?._Select_City}<option>`);

            countries.forEach(({ emirateId, emirateName,emirateNameAr }) => {
                if(window.currentCulture === 'ar') {
                        displayName=emirateNameAr
                    }else{
                        displayName=emirateName
                    }
                  
                const isSelected = selectedCityId && emirateId == selectedCityId ? 'selected' : '';
                $cityDropdown.append(`<option value="${emirateId}" ${isSelected}>${displayName}</option>`);
            });

            // Initialize Select2 after options are populated
            $cityDropdown.select2();
        },
        error: () => {
            $cityDropdown.append('<option value="">Data Not Loaded ...</option>');
            console.error('Failed to load Cities list.');
        }
    });
};
