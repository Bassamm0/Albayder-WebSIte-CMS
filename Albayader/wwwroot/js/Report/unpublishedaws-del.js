$(document).ready(function () {

    const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;

    const arole = $('#Arole').val();
    var datefilterval = false;
    var getUrlParameter = function getUrlParameter(sParam) {
        var sPageURL = window.location.search.substring(1),
            sURLVariables = sPageURL.split('&'),
            sParameterName,
            i;

        for (i = 0; i < sURLVariables.length; i++) {
            sParameterName = sURLVariables[i].split('=');

            if (sParameterName[0] === sParam) {
                return sParameterName[1] === undefined ? true : decodeURIComponent(sParameterName[1]);
            }
        }
        return false;
    };








    function convertUtcToTimeZone(utcDate) {
        return moment.utc(utcDate).tz(timezone).format('DD-MM-YYYY hh:mm:ss a');
    }

    const jtoken = $('#utoken').val();
   
    $('#newDateChange').datetimepicker({
        format: 'DD-MM-yyyy'
    });

    const APIURL = $('#APIURI').val();

    $('.select2').select2();



   

    loadDataTable();

    function loadDataTable() {
        $("#DrasftTbl").DataTable().clear().destroy()
        var _startDate = moment(moment($("#startDate").val(), 'DD-MM-YYYY')).format('MM-DD-YYYY');
        var _endDate = moment(moment($("#endDate").val(), 'DD-MM-YYYY')).format('MM-DD-YYYY');

  
        var fullUrl = APIURL + 'service/unpublished'
    
        var table = $("#DrasftTbl").DataTable({
            ajax: {
                url: fullUrl,
                type: "POST",
                data: function (d) {
                    d.sType = $('#ddServiceType').find("option:selected").text();
                    d.visitType = $('#ddVistType').find("option:selected").text();
                    d.branch = $('#ddBranch').find("option:selected").text();
                    d.startDate = _startDate;
                    d.endDate = _endDate;
                },
                headers: {
                    RequestVerificationToken:
                        $('input:hidden[name="__RequestVerificationToken"]').val(),
                    Authorization: 'Bearer ' + jtoken,
                },
            },
            processing: true,
            serverSide: true,
            filter: true,
            responsive: true,
            lengthChange: false,
            autoWidth: false,
            ordering: false,
            buttons: ["copy", "csv", "excel", "pdf", "print"],
            columns: [
                { data: "serviceId", name: "serviceId" },
                { data: "createrNameReport", name: "createrNameReport" },
                { data: "branchName", name: "branchName" },
                { data: "serviceTypeName", name: "serviceTypeName" },
                { data: "vistTypeName", name: "vistTypeName" },
                {
                    data: null, render: function (data, row) {
                        return '<div>' + convertUtcToTimeZone(data.completionDate) + '</div>'
                    }
                },
                {
                    data: "remark", name: "remark",
                    render: function (data, row) {
                        return '<span class="Remak">' + data +'</span>'
                    }

                },
                {
                    data: null,
                    // render: function (data, row) { return '<div >'+data.serviceId+'</div>'; }
                    render: function (data, row) {
                        let viewData = '';
                        let editData = '';
                        if (data.serviceTypeId == 1) {
                            viewData = '<a target="_blank" class="dropdown-item" href="PreventiveViewaws?ServiceId=' + data.serviceId + '">View Details</a>'
                        } else {
                            viewData = '<a target="_blank" c\lass="dropdown-item" href="correctiveViewawsnew?ServiceId=' + data.serviceId + '">View Details</a>'
                        }
                        if (arole == "Administrator") {
                            editData = '<li class="changeDatecss" serviceid="' + data.serviceId + '"><a  class="dropdown-item " href="#"  data-toggle="modal" data-target="#modal-ChangeDate">Change Date</a></li>'
                            if (data.serviceTypeId == 1) {
                                editData += '<li class="editDatecss" serviceid="' + data.serviceId + '"><a target="_blank"  class="dropdown-item " href="preventiveaws?ServiceId=' + data.serviceId + '&sMode=Edit" >Edit</a></li>'

                            } else {
                                editData += '<li class="editDatecss" serviceid="' + data.serviceId + '"><a target="_blank"  class="dropdown-item " href="correctivenew?ServiceId=' + data.serviceId + '&sMode=Edit" >Edit</a></li>'

                            }
                            editData += '<li class="changeBranchcss" serviceid="' + data.serviceId + '" companyId="' + data.companyId + '"><a  class="dropdown-item " href="#"  data-toggle="modal" data-target="#modal-updateBranch">Change Branch</a></li>'
                            editData += '<li class="publishcss" serviceid="' + data.serviceId + '"><a  class="dropdown-item " href="#"  data-toggle="modal" data-target="#modal-publish">Publish Service</a></li>'

                        }

                        return '<td><div class="dropdown"><td>'
                            + '<div class="dropdown"><button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton1" data-bs-toggle="dropdown" aria-expanded="false">Action'
                            + '</button><ul class="dropdown-menu" aria-labelledby="dropdownMenuButton1">'
                              + '<li>'
                            + viewData
                            + '</li>'
                            + editData
                            + '<li class="deleteBtn" serviceid="' + data.serviceId + '"><a  class="dropdown-item text-danger" href="#"  data-toggle="modal" data-target="#modal-delete">Delete</a></li>'
                    }
                },
            ],

        }).buttons().container().appendTo('#DrasftTbl_wrapper .col-md-6:eq(0)');

    }



    $(document.body).on("change", "#ddBranch", function (e) {
        var selectedText = $(this).find("option:selected").text();
        val = $(this).val();
        filterColumn(selectedText, val, 1);
    });
    $(document.body).on("change", "#ddServiceType", function (e) {
        var selectedText = $(this).find("option:selected").text();
        val = $(this).val();
        // $("input[type='search']").val(selectedText);
        filterColumn(selectedText, val, 2);
    });
    $(document.body).on("change", "#ddVistType", function (e) {
        var selectedText = $(this).find("option:selected").text();
        val = $(this).val();
        filterColumn(selectedText, val, 3);
    });

    function filterColumn(text, val, column) {

        if (val != '') {
            $('#DrasftTbl')
                .DataTable()
                .column(column)
                .search(
                    text
                )
                .draw();
        } else {
            $('#DrasftTbl')
                .DataTable()
                .column(column)
                .search(
                    '',
                )
                .draw();
        }

    }





    getBranches();

    function getBranches() {

        $("#ddBranch").html('')
        $.ajax({
            type: "GET",
            url: APIURL + "branch/all",
            contentType: "application/json; charset=utf-8",
            /* async: false,*/
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, textStatus, xhr) {
                var arrUpdates = (typeof data) == 'string' ? eval('(' + data + ')') : data;

                $('#ddBranch').append('<option value="">All Branch</option>')
                for (var i = 0; i < arrUpdates.length; i++) {
                    text = $.trim(arrUpdates[i].branchName);
                    val = arrUpdates[i].branchId;
                    populate(text, val, '#ddBranch');

                }
            },
            error: function (xhr, textStatus, errorThrown) {
                $('#ddBranch').append('<option value="">Data Not Loaded  ...</option>')
                console.log('Error in Operation');
            }
        });

    }


    

    function populate(text, val, controlId) {
        $(controlId).append('<option value=' + val + '>' + text + '</option>');

    }



    $('#FilterDate').validate({

        rules: {
            endDate: { greaterThan: "#startDate" }

        },

        errorElement: 'span',
        errorPlacement: function (error, element) {
            error.addClass('invalid-feedback');
            element.closest('.form-group').append(error);
        },
        highlight: function (element, errorClass, validClass) {
            $(element).addClass('is-invalid');
        },
        unhighlight: function (element, errorClass, validClass) {
            $(element).removeClass('is-invalid');
        }
    });



    $('body').on('click', '.changeDatecss', function () {

        changeServiceId = $(this).attr('serviceid');

        $('#serviceDateId').val(changeServiceId)
    });


    $('body').on('click', '#chnageDate', function () {

        changeDate()

    });
    function changeDate() {
        var serviceId = $('#serviceDateId').val();
        var newDate = moment(moment($("#newDateChange").val(), 'DD-MM-YYYY')).format('MM-DD-YYYY')

        if (newDate == '') {
            alert('Plese select Date');
            return;
        }
        var url = 'publish?handler=changeDate&serviceId=' + serviceId + '&newDate=' + newDate;

        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            // dataType: "json",
            data: {},
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val()
            },
            success: function (data, status, xhr) {   // success callback function
                $('#closedate').click();
            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                if (xhr.status == 401) {
                    window.location.href = 'Index';
                }
                alert('Error: something went wronge please try again later');
            }

        }).done(function () {

            $('#closedate').click();
            loadDataTable();
            $("#newDateChange").val('')
            toastr["success"]("Date changed successfuly.")
        });
    }


    var obj;
    $('body').on('click', '.deleteBtn', function () {

        var ServiceId = $(this).attr('ServiceId')
        $('#ServiceToDeleteName').html('#' + ServiceId)

        $('#deletedServiceId').val(ServiceId);
        //User?id=1&handler=DeleteUser
        obj = $(this).parents('ul').parents('div').parents('td').parents('tr')


    })
    $('body').on('click', '#DeleteService', function () {

        var ServiceId = $("#deletedServiceId").val()
        var url = 'publish?handler=DeleteService&id=' + $("#deletedServiceId").val();

        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            // dataType: "json",
            data: {},
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val()
            },
            success: function (data, status, xhr) {   // success callback function

            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                if (xhr.status == 401) {
                    window.location.href = 'Index';
                }
                alert('Error: something went wronge please try again later');
            }

        }).done(function () {

            $('#closeDelete').click();

            loadDataTable()
            toastr["success"]("Service delete successfuly.")
        });



    })



    $('body').on('click', '.changeBranchcss', function () {

        var ServiceId = $(this).attr('ServiceId')
        var comapnyid = $(this).attr('companyId')
       

        $('#servicebranchId').val(ServiceId);
        getCompanyBranch(comapnyid)

    })

    function getCompanyBranch(_companyId) {

        $("#ddchangeBranch").html('')
        $.ajax({
            type: "GET",
            url: APIURL + "branch/all",
            contentType: "application/json; charset=utf-8",
            //data: JSON.stringify({ 'companyid': parseInt(_companyId) }),
            async: false,
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: 'Bearer ' + jtoken,
            },
            success: function (data, textStatus, xhr) {
                var arrUpdates = (typeof data) == 'string' ? eval('(' + data + ')') : data;
                console.log(arrUpdates)
                $('#ddchangeBranch').append('<option value="">Select  Branch  ...</option>')
                for (var i = 0; i < arrUpdates.length; i++) {
                    text = $.trim(arrUpdates[i].branchName);
                    val = arrUpdates[i].branchId;
                    populate(text, val, '#ddchangeBranch');

                }
            },
            error: function (xhr, textStatus, errorThrown) {
                $('#ddchangeBranch').append('<option value="">Data Not Loaded  ...</option>')
                console.log('Error in Operation');
            }
        });

    }


    $('body').on('click', '#chnageBranch', function () {

        changebranch()

    });

    function changebranch() {
        var serviceId = $('#servicebranchId').val();
        var branchId = $('#ddchangeBranch').val();

        if (branchId == '') {
            alert('Please select a branch');
            return;
        }
        var url = 'publish?handler=ChangeBranch&serviceId=' + serviceId + '&branchId=' + branchId;

        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            // dataType: "json",
            data: {},
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val()
            },
            success: function (data, status, xhr) {   // success callback function
                $('#closedate').click();
            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                if (xhr.status == 401) {
                    window.location.href = 'Index';
                }
                alert('Error: something went wronge please try again later');
            }

        }).done(function () {

            $('#closeBranch').click();
            loadDataTable();
            toastr["success"]("Branch changed successfuly.")
        });
    }


    // publish

    var obj;
    $('body').on('click', '.publishcss', function () {

        var ServiceId = $(this).attr('ServiceId')
        $('#ServiceToPublishName').html('#' + ServiceId)

        $('#publishedServiceId').val(ServiceId);
        obj = $(this).parents('ul').parents('div').parents('td').parents('tr')
    })

    $('body').on('click', '#publishService', function () {

        var ServiceId = $("#publishedServiceId").val()
        var url = 'publish?handler=PublishService&id=' + $("#publishedServiceId").val();
        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            // dataType: "json",
            data: {},
            headers: {
                RequestVerificationToken:
                    $('input:hidden[name="__RequestVerificationToken"]').val()
            },
            success: function (data, status, xhr) {   // success callback function

            },
            error: function (jqXhr, textStatus, errorMessage) { // error callback 
                if (xhr.status == 401) {
                    window.location.href = 'Index';
                }
                alert('Error: something went wronge please try again later');
            }

        }).done(function () {
            
            $('#closepublish').click();

            loadDataTable()
            toastr["success"]("Service published successfuly.")
        });

    })
})