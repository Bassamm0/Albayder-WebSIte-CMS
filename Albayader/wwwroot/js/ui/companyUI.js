export const renderCompanyDetails = (data, uploadUrl) => {
    const html = `
        <li class="list-group-item"><img style="max-width: 300px;" src="${uploadUrl}${data.companyLogo}" /></li>
        <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Name}:</span> ${data.name}</li>
        <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Country}:</span> ${data.countryName}</li>
        <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Tel}:</span> ${data.telephone}</li>
        <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Fax}:</span> ${data.fax}</li>
        <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._City}:</span> ${data.city}</li>
        <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Street}:</span> ${data.street}</li>
        <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Street_No}:</span> ${data.streetNo}</li>
        <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Latitude}:</span> ${data.latitude}</li>
        <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Longitude}:</span> ${data.longitude}</li>
    `;
    $('#CompanyDetails').html(html);
};

export const removeCompanyFromList = (companyId) => {
    $(`.companyHolder[companyid=${companyId}]`)
        .animate({ background: 'yellow' }, 700)
        .fadeOut(500, function () {
            $(this).remove();
        });
};
