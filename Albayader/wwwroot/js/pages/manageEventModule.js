
document.addEventListener('DOMContentLoaded', () => {
    const APIURL = $('#APIURL').val();
    const jtoken = $('#utoken').val();
    let fixtype = false;

    // Initialize UI components
    const initUI = () => {
        $('#startDate, #endDate').datetimepicker({
            format: 'DD-MM-yyyy HH:mm',
            icon: { time: 'far fa-clock' }
        });
        $('.select2').select2();
    };

    // Event handlers
    const setupEventHandlers = () => {
        $('body')
            .on('change', '#ddType', handleTypeChange)
            .on('change', '#ddCompanies', handleCompanyChange)
            .on('click', '#SaveEvent', () => handleSave('add'))
            .on('click', '#SaveEventANdAdd', () => handleSave('addanother'));
    };

    const handleTypeChange = function() {
        const typeid = $(this).val();
        fixtype = [1, 2].includes(parseInt(typeid));
        $('#eventFixHolder').toggle(fixtype);
        addRemoveValidation(fixtype);
    };

    const handleCompanyChange = function() {
        const companyId = $(this).val();
        getCompanyBranch(companyId);
    };

    const handleSave = (mode) => {
        $('#savemode').val(mode);
        if ($("#EventForm").valid()) {
            $('#EventForm').submit();
        }
    };

    // Data fetching functions
    const fetchData = async (url, method = 'GET', data = null) => {
        try {
            const response = await $.ajax({
                type: method,
                url: APIURL + url,
                contentType: "application/json; charset=utf-8",
                data: data ? JSON.stringify(data) : {},
                headers: {
                    RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                    Authorization: 'Bearer ' + jtoken
                }
            });
            return typeof response === 'string' ? JSON.parse(response) : response;
        } catch (error) {
            if (error.status === 401) {
                window.location.href = 'Index';
                alert('Your login session expired, please login again.');
            }
            console.error('Error in operation:', error);
            throw error;
        }
    };

    const getAllTech = async () => {
        try {
            const data = await fetchData("user/getalltechnicain");
            populateDropdown('#ddTechnicain', data, 'Select Technician...', item => 
                `${item.firstName} ${item.lastname}`, 'userId');
        } catch {
            $('#ddTechnicain').append('<option value="">Data Not Loaded...</option>');
        }
    };

    const getCompanies = async () => {
        try {
            const data = await fetchData("company/all");
            populateDropdown('#ddCompanies', data, 'Select Client Company...', item => 
                item.name, 'companyID');
        } catch {
            $('#ddCompanies').append('<option value="">Data Not Loaded...</option>');
        }
    };

    const getCompanyBranch = async (companyId) => {
        try {
            const data = await fetchData("branch/companybranchs", 'POST', { companyid: parseInt(companyId) });
            populateDropdown('#ddBranch', data, 'Select Branch...', item => 
                item.branchName, 'branchId');
        } catch {
            $('#ddBranch').append('<option value="">Data Not Loaded...</option>');
        }
    };

    const populateDropdown = (selector, data, defaultText, textFn, valueFn) => {
        $(selector).html('').append(`<option value="">${defaultText}</option>`);
        data.forEach(item => {
            $(selector).append(`<option value="${item[valueFn]}">${textFn(item)}</option>`);
        });
    };

    // Validation
    const setupValidation = () => {
        $('#EventForm').validate({
            rules: {
                ddType: { required: true, maxlength: 50 },
                startDate: { required: true, maxlength: 50 },
                title: { required: true, maxlength: 50 },
                url: { maxlength: 250 },
                description: { maxlength: 250 }
            },
            errorElement: 'span',
            errorPlacement: (error, element) => {
                error.addClass('invalid-feedback');
                element.closest('.form-group').append(error);
            },
            highlight: (element) => $(element).addClass('is-invalid'),
            unhighlight: (element) => $(element).removeClass('is-invalid')
        });
    };

    const addRemoveValidation = (fix) => {
        if (fix) {
            jQuery.validator.addClassRules("dropreq", { required: true });
        } else {
            jQuery.validator.removeClassRules("dropreq", { required: true });
        }
    };

    // Initialization
    const init = () => {
        initUI();
        setupEventHandlers();
        setupValidation();
        getAllTech();
        getCompanies();
    };

    init();
});