document.addEventListener('DOMContentLoaded', () => {
    // Constants
    const arole = $('#Arole').val();
    const jtoken = $('#utoken').val();
    const APIURL = $('#APIURI').val();

    // Initialize UI components
    const initUI = () => {
        // DateTime pickers
        $('#startDate, #endDate').datetimepicker({
            format: 'DD-MM-yyyy HH:mm',
            icon: { time: 'far fa-clock' }
        });

        // Select2 dropdowns
        $('.select2').select2();

        // DataTable
        $("#DrasftTbl").DataTable({
            responsive: true,
            lengthChange: false,
            autoWidth: false,
            ordering: false,
            buttons: ["copy", "csv", "excel", "pdf", "print"]
        }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');
    };

    // Change ticket status
    const changeTicketStatus = async (statusId, ticketId) => {
        const url = `tickets?handler=ChangeStatus&id=${ticketId}&statusId=${statusId}`;
        
        try {
            await $.ajax({
                type: "POST",
                url,
                contentType: "application/json; charset=utf-8",
                headers: {
                    RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val()
                }
            });

            toastr.success("The ticket was opened and moved to open tickets successfully.");
            window.location.href = 'tickets';
        } catch (error) {
            if (error.status === 401) {
                window.location.href = 'Index';
            } else {
                console.error('Error changing ticket status:', error);
                toastr.error("Something went wrong. Please try again.");
            }
        }
    };

    // Event handlers
    const setupEventHandlers = () => {
        $('body').on('click', '.openTicket', function() {
            const ticketId = $(this).attr('ticketid');
            changeTicketStatus('2', ticketId);
        });
    };

    // Initialize everything
    const init = () => {
        initUI();
        setupEventHandlers();
    };

    init();
});