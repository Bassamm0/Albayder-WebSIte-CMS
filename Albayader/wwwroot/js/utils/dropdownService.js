import { populate } from './utils.js';

export function initDropdowns() {
    $('.select2').select2();
    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const headers = {
        RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
        Authorization: 'Bearer ' + jtoken,
    };

    getCompanies();

    $('body').on('change', '#ddCompanies', () => {
        const companyId = $('#ddCompanies').val();
        getBranches(companyId);
    });

    $('body').on('change', '#ddBranch', () => {
        const branchId = $('#ddBranch').val();
        getServices(branchId);
    });

    function getCompanies() {
        $.ajax({
            type: "GET",
            url: `${APIURL}company/all`,
            headers,
            async: false,
            success: (data) => {
                const companies = Array.isArray(data) ? data : JSON.parse(data);
                $('#ddCompanies').html('<option value="">Select Client Company...</option>');
                companies.forEach(c => populate($.trim(c.name), c.companyID, '#ddCompanies'));
            },
            error: () => {
                $('#ddCompanies').html('<option value="">Data Not Loaded...</option>');
            }
        });
    }

    function getBranches(companyId) {
        $.ajax({
            type: "POST",
            url: `${APIURL}branch/companybranchs`,
            contentType: "application/json",
            data: JSON.stringify({ companyid: parseInt(companyId) }),
            headers,
            async: false,
            success: (data) => {
                const branches = Array.isArray(data) ? data : JSON.parse(data);
                $('#ddBranch').html('<option value="">Select Branch...</option>');
                branches.forEach(b => populate($.trim(b.branchName), b.branchId, '#ddBranch'));
            },
            error: () => $('#ddBranch').html('<option>Data Not Loaded...</option>')
        });
    }

    function getServices(branchId) {
        $.ajax({
            type: "POST",
            url: `${APIURL}service/completedservicebyBranch`,
            contentType: "application/json",
            data: JSON.stringify({ barnchId: parseInt(branchId) }),
            headers,
            async: false,
            success: (data) => {
                const services = Array.isArray(data) ? data : JSON.parse(data);
                $('#ddService').html('<option value="0">Select Service...</option>');
                services.forEach(s => {
                    const text = `# Ref: ${s.serviceId} - Completed On: ${s.completionDate}`;
                    populate(text, s.serviceId, '#ddService');
                });
            },
            error: () => $('#ddService').html('<option>Data Not Loaded...</option>')
        });
    }
}
