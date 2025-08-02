document.addEventListener('DOMContentLoaded', () => {
    const jtoken = document.getElementById('utoken').value;
    const APIURL = document.getElementById('APIURI').value;

    // Initialize date pickers
    $('#startDate, #EndtDate').datetimepicker({
        format: 'DD/MM/yyyy'
    });

    // Initialize select2
    $('.select2').select2();

    // Initialize date range picker
    $('#reservation').daterangepicker();

    // Initialize DataTable
    const table = $("#DrasftTbl").DataTable({
        responsive: true, 
        lengthChange: false, 
        autoWidth: false,
        buttons: ["copy", "csv", "excel", "pdf", "print"]
    }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');

    // Event listeners
    $(document)
        .on("change", "#ddBranch", (e) => {
            const selectedOption = e.currentTarget.options[e.currentTarget.selectedIndex];
            filterColumn(selectedOption.text, e.currentTarget.value, 1);
        })
        .on("change", "#ddServiceType", (e) => {
            const selectedOption = e.currentTarget.options[e.currentTarget.selectedIndex];
            filterColumn(selectedOption.text, e.currentTarget.value, 2);
        });

    // Filter function
    const filterColumn = (text, val, column) => {
        const dataTable = $('#DrasftTbl').DataTable();
        dataTable.column(column).search(val ? text : '').draw();
    };

    // Load branches
    getBranches();

    async function getBranches() {
        const branchSelect = document.getElementById('ddBranch');
        branchSelect.innerHTML = '';

        try {
            const response = await $.ajax({
                type: "GET",
                url: `${APIURL}branch/all`,
                contentType: "application/json; charset=utf-8",
                headers: {
                    RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                    Authorization: `Bearer ${jtoken}`,
                }
            });

            const branches = typeof response === 'string' ? JSON.parse(response) : response;
            branchSelect.innerHTML = `<option value="">${window.i18n?._ALL_Branches}</option>`;

            branches.forEach(branch => {
                populate(branch.branchName, branch.branchId, '#ddBranch');
            });

        } catch (error) {
            branchSelect.innerHTML = '<option value="">Data Not Loaded...</option>';
            if (error.status === 401) {
                window.location.href = 'Index';
            }
            console.error('Error loading branches:', error);
        }
    }

    const populate = (text, val, controlId) => {
        $(controlId).append(`<option value="${val}">${text}</option>`);
    };

    // Form validation
    $('#FilterDate').validate({
        rules: {
            EndtDate: { greaterThan: "#startDate" }
        },
        errorElement: 'span',
        errorPlacement: (error, element) => {
            error.addClass('invalid-feedback');
            $(element).closest('.form-group').append(error);
        },
        highlight: (element, errorClass, validClass) => {
            $(element).addClass('is-invalid');
        },
        unhighlight: (element, errorClass, validClass) => {
            $(element).removeClass('is-invalid');
        }
    });
});