import { showToast } from '../modules/ui/toastService.js';
import { renderCompanyDetails, removeCompanyFromList } from '../ui/companyUI.js';

export const initCompanyEvents = () => {
    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const uploadurl = $('#UPLOADURL').val();

    $('body').on('click', '.deleteBtn', function () {
        const companyName = $(this).attr('CompanyName');
        const companyId = $(this).attr('companyid');
        $('#companyToDeleteName').html(companyName);
        $('#deletedCompanyId').val(companyId);
    });

    $('body').on('click', '#DeleteCompany', async function () {
        const companyId = $("#deletedCompanyId").val();
        const url = `Company?handler=DeleteCompany&id=${companyId}`;

        try {
            await $.ajax({
                type: "POST",
                url,
                contentType: "application/json; charset=utf-8",
                data: {},
                headers: {
                    RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val()
                }
            });

            $('#modal-delete').modal('hide');
            removeCompanyFromList(companyId);
            showToast.success("Company deleted successfully.");
        } catch (err) {
            if (err.status === 401) {
                window.location.href = 'Index';
            } else {
                showToast.error('Something went wrong. Please try again later.');
            }
        }
    });

    $('body').on('click', '#ViewCompany', function () {
        const companyId = $(this).attr('companyId');
        fetchCompanyById(companyId, APIURL, jtoken, uploadurl);
    });
};

const fetchCompanyById = async (companyId, apiUrl, token, uploadUrl) => {
    try {
        const uri = `${apiUrl}company/getCompanyById`;

        const response = await fetch(uri, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json; charset=utf-8',
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${token}`
            },
            body: JSON.stringify({ id: parseInt(companyId) })
        });

        const data = await response.json();
        renderCompanyDetails(data, uploadUrl);
    } catch (error) {
        console.error('Unable to load company details.', error);
        showToast.error('Failed to load company details.');
    }
};
