
document.addEventListener('DOMContentLoaded', () => {
    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();
    const eventObj = [];
    
    const getevents = () => {
        $.ajax({
            type: "GET",
            url: `${APIURL}calendarevent/display`,
            contentType: "application/json; charset=utf-8",
            data: {},
            crossDomain: true,
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${jtoken}`
            },
            success: (data, textStatus, xhr) => {
                console.log(data);
                createEventObj(data);
            },
            error: (xhr, textStatus, errorThrown) => {
                console.log('Error in Operation');
                if (xhr.status == 401) {
                    window.location.href = 'Index';
                }
            },
            complete: (xhr, textStatus) => {
                console.log(xhr.status);
            }
        });
    };

    const createEventObj = (data) => {
        data.forEach(item => {
            const startinitdate = moment(item.eventStartDate, 'DD-MM-yyyy HH:mm').format('yyyy-MM-DD HH:mm');
            console.log(`id:${item.eventId} Date:${startinitdate}`);

            const strTime = ("0" + new Date(item.eventStartDate).getHours()).slice(-2) + ':' + 
                           ("0" + new Date(item.eventStartDate).getMinutes()).slice(-2);
            const endTime = ("0" + new Date(item.eventEndDate).getHours()).slice(-2) + ':' + 
                           ("0" + new Date(item.eventEndDate).getMinutes()).slice(-2);

            const newEvent = {
                id: item.eventId,
                title: item.title,
                start: moment(item.eventStartDate, 'DD-MM-yyyy HH:mm').format('yyyy-MM-DD HH:mm'),
                end: moment(item.eventEndDate, 'DD-MM-yyyy HH:mm').format('yyyy-MM-DD HH:mm'),
                allDay: true
            };

            if (item.statusId != 5) {
                switch(item.eventTypeId) {
                    case 1:
                        newEvent.backgroundColor = '#17a2b8';
                        newEvent.borderColor = '#0aa4bd';
                        break;
                    case 2:
                        newEvent.backgroundColor = '#c489fc';
                        newEvent.borderColor = '#934fd3';
                        break;
                    case 3:
                        newEvent.backgroundColor = '#dc3545';
                        newEvent.borderColor = '#b11a65';
                        break;
                    case 4:
                        newEvent.backgroundColor = '#fd7e14';
                        newEvent.borderColor = '#d76303';
                        break;
                    default:
                        newEvent.backgroundColor = '#00695c';
                        newEvent.borderColor = '#00695c';
                }
            } else {
                newEvent.backgroundColor = '#007E33';
                newEvent.borderColor = '#007E33';
            }

            eventObj.push(newEvent);
        });

        ini_events($('#external-events div.external-event'));
        
        const calendar = new FullCalendar.Calendar(document.getElementById('calendar'), {
            headerToolbar: {
                left: 'prev,next today',
                center: 'title',
                right: 'dayGridMonth,timeGridWeek,timeGridDay'
            },
            themeSystem: 'bootstrap',
            events: eventObj,
            editable: false,
            droppable: false,
            eventClick: (info) => {
                $('#modal-view').modal('show');
                getEvent(info.event.id);
            }
        });

        calendar.render();
    };

    const ini_events = (ele) => {
        ele.each(function() {
            const eventObject = {
                title: $.trim($(this).text())
            };
            $(this).data('eventObject', eventObject);
        });
    };

    const date = new Date();
    const d = date.getDate();
    const m = date.getMonth();
    const y = date.getFullYear();

    let currColor = '#3c8dbc';
    $('#color-chooser > li > a').click((e) => {
        e.preventDefault();
        currColor = $(e.target).css('color');
        $('#add-new-event').css({
            'background-color': currColor,
            'border-color': currColor
        });
    });
let  eventType=''
    const getEvent = (EventId) => {
        let html = '';
        const uri = `${APIURL}calendarevent/geteventById`;

        fetch(uri, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json; charset=utf-8',
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${jtoken}`,
            },
            body: JSON.stringify({ id: parseInt(EventId) })
        })
        .then(response => response.json())
        .then(data => {
            const techname = (data.eventTypeId == 1 || data.eventTypeId == 2) 
                ? `<li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Technician}:</span> ${data.technicainName || ""}</li>`
                : '';
            const branchName = (data.eventTypeId == 1 || data.eventTypeId == 2)
                ? `<li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Branch}:</span> ${data.branchName}</li>`
                : '';
                    if(window.currentCulture === 'ar') {
                        eventType=data.eventTypeAr
                    }else{
                    eventType=data.eventType
                    }
            html = `<li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Title}:</span> ${data.title}</li>
                   <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Start_Date}:</span> ${data.eventStartDate}</li>
                   <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._End_Date}:</span> ${data.eventEndDate}</li>

                   <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Type}:</span> 
                   
                   ${eventType}
                   </li>

                   ${techname}
                   ${branchName}
                   <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Description}:</span> ${data.description}</li>
                   <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._URL}:</span><a style="word-break: break-word;" target="_blank" href="${data.url}"> ${data.url}</a></li>`;

            $('#EventDetails').html(html);
        })
        .catch(error => console.error('Unable to add item.', error));
    };

    getevents();
});