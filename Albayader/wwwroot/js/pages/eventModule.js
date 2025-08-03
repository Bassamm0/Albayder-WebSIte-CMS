document.addEventListener('DOMContentLoaded', () => {
    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const uploadurl = $('#UPLOADURL').val();
    let obj;

    // Initialize DataTable
    const table = $("#DrasftTbl").DataTable({
        responsive: true, 
        lengthChange: false, 
        autoWidth: false,
        buttons: ["copy", "csv", "excel", "pdf", "print"]
    }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');

    // Event handlers
    $('body')
        .on('click', '.deleteEvent', function() {
            const EventName = $(this).attr('EventName');
            const EventId = $(this).attr('EventId');
            
            $('#EventToDeleteName').html(EventName);
            $('#deletedEventId').val(EventId);
            obj = $(this).parents('tr');
        })
        .on('click', '#DeleteEvent', async function() {
            try {
                const url = `event?handler=DeleteEvent&id=${$("#deletedEventId").val()}`;
                
                await $.ajax({
                    type: "POST",
                    url,
                    contentType: "application/json; charset=utf-8",
                    data: {},
                    headers: {
                        RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val()
                    }
                });

                $('#delClose').click();
                obj.remove();
                toastr.success("Event deleted successfully.");
            } catch (error) {
                if (error.status === 401) {
                    window.location.href = 'Index';
                    alert('Your login session expired, please login again.');
                } else {
                    alert('Error: something went wrong, please try again later');
                }
            }
        })
        .on('click', '.ViewEvent', function() {
            const EventId = $(this).attr('EventId');
            getEvent(EventId);
        })
        .on('click', '.completeEvent', function() {
            const EventId = $(this).attr('EventId');
            completeEvent(EventId);
        });

    // Helper functions
    const getEvent = async (EventId) => {
        try {
            const uri = `${APIURL}calendarevent/geteventById`;
            const response = await fetch(uri, {
                method: 'POST',
                headers: {
                    'Accept': 'application/json',
                    'Content-Type': 'application/json; charset=utf-8',
                    RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                    Authorization: `Bearer ${jtoken}`,
                },
                body: JSON.stringify({ id: parseInt(EventId) })
            });
            
            const data = await response.json();
            renderEventDetails(data);
        } catch (error) {
            console.error('Unable to get event:', error);
        }
    };
let eventType=''
    const renderEventDetails = (data) => {
        const isServiceEvent = [1, 2].includes(data.eventTypeId);
        const techname = isServiceEvent 
            ? `<li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Technician}:</span> ${data.technicainName || ''}</li>`
            : '';
            
        const branchName = isServiceEvent
            ? `<li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Branch}:</span> ${data.branchName}</li>`
            : '';
                if(window.currentCulture === 'ar') {
                        eventType=data.eventTypeAr
                    }else{
                    eventType=data.eventType
                    }
        const html = `
            <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Title}:</span> ${data.title}</li>
            <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Start_Date}:</span> ${data.eventStartDate}</li>
            <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._End_Date}:</span> ${data.eventEndDate}</li>
            <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Type}:</span> 
            ${eventType}
            </li>
            ${techname}
            ${branchName}
            <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Description}:</span> ${data.description}</li>
            <li class="list-group-item">
                <span class='ViewDetailsTit'>${window.i18n?._URL}:</span>
                <a style="word-break: break-word;" target="_blank" href="${data.url}">${data.url}</a>
            </li>`;

        $('#EventDetails').html(html);
    };

    const completeEvent = async (EventId) => {
        try {
            const uri = `${APIURL}calendarevent/completeevent`;
            const response = await fetch(uri, {
                method: 'POST',
                headers: {
                    'Accept': 'application/json',
                    'Content-Type': 'application/json; charset=utf-8',
                    RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                    Authorization: `Bearer ${jtoken}`,
                },
                body: JSON.stringify({ id: parseInt(EventId) })
            });
            
            await response.json();
            toastr.success("Event completed successfully.");
        } catch (error) {
            console.error('Unable to complete event:', error);
        }
    };
});