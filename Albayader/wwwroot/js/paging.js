$(document).ready(function () {
    const APIURL = 'https://localhost:44322/API/';


    let currentPage = 1;
    let pageNumber;
    let totalRecord;
    let selectedPage = 1;

    let length = 10;
    let searchVal = "";
    let start = (currentPage - 1) * length;

    let toshow;
    let tohide;
    let  toMakeFirst;
    let  toMakelast;
    let loaded = false;

    var id = $('#id').val();
    var draw = $('#draw').val();


    loadDataTable(id, draw)

    function loadDataTable(id, draw) {

       
        start = (currentPage - 1) * length;
       

        var fullUrl = APIURL + 'spareparts/getsparepartbycategorypage'
 
            $.ajax({
                type: "POST",
                url: fullUrl,
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify({
                    'id': parseInt(id),
                    'draw': parseInt(draw),
                    'start': parseInt(start),
                    'length': parseInt(length),
                    'search':searchVal,

                }),
             
                headers: {
                    RequestVerificationToken:
                        $('input:hidden[name="__RequestVerificationToken"]').val()
                },
                success: function (data, textStatus, xhr) {
                    var arrUpdates = (typeof data) == 'string' ? eval('(' + data + ')') : data;
                   
                   
                    if (loaded) {
                        createlements(arrUpdates)
                        return;
                    }
                    loaded = true;
                    createlements(arrUpdates)
                     totalRecord = arrUpdates.recordsTotal;
                     pageNumber = arrUpdates.recordsTotal / length
                     pageNumber = Math.ceil(pageNumber);

                    $('#totalRecord').html('total:'+totalRecord)
                    if (totalRecord <= length) {
                        $('#paginationHolder').html('')
                        return;

                    }


                    var html = '';
                    html += `<nav aria-label="Page navigation example">`;
                    html += `<ul class="pagination">`;

                    
                    html += `<li class="page-item disabled " id="pagingPrev" ><a class="page-link"  href="#" >Previous</a></li>`;

                    for (var i = 1; i <= pageNumber; i++) {
                        if (pageNumber < 7) {
                            html += `<li id="${i}" class="page-item ${i == 1 ? 'active' : ''}" page="${i}"><a class="page-link" href="#">${i}</a></li>`;
                        } else {
                            if (i < 5 || i == pageNumber) {
                                dots = true;
                                html += `<li id="${i}" class="page-item ${i == 1 ? 'active' : ''}  ${i == 4 ? 'last' : ''}" page="${i}"><a class="page-link" href="#">${i}</a></li>`;
                            } else {
                                html += `<li id="${i}" class="page-item hide "  page="${i}"><a class="page-link" href="#">${i}</a></li>`;
                                if (i == pageNumber-1)
                                {
                                    html += `<li id="${i}" class="page-item" id="dots"><a class="page-link" href="#">...</a></li>`;
                                }
                            }
                        }
                    }

                    html += `<li class=""  id="pagingNext"><a class="page-link" href="#">Next</a></li>`;

                    html += `</ul>`;
                    html += ` </nav >`;

                    $('#paginationHolder').html(html)
                   
                       
                   
                },
                error: function (xhr, textStatus, errorThrown) {
                  
                    console.log('Error in Operation');
                }
            });

        
    }


    $('body').on('click', '.page-item', function () {

        var btnid = $(this).attr('id');
        
        if (btnid.toLowerCase() === 'pagingprev' || btnid.toLowerCase() === 'pagingnext') {
            console.log(btnid)
            return;
        }
        selectPage(this)

    })




    $('body').on('click', '#pagingPrev', function () {
        if (currentPage === 1) {
            return;
        }
        var prevPage = parseInt(currentPage - 1)
       
        var selectObj = $('.page-item[page=' + prevPage + ']')

        selectPage(selectObj)
    })

    $('body').on('click', '#pagingNext', function () {

        if (currentPage === pageNumber) {
            return;
        }
        var nextPage = parseInt(currentPage + 1)
        

        var selectObj = $('.page-item[page=' + nextPage + ']')

        selectPage(selectObj)
    })



    function selectPage(obj) {


        $('.page-item').removeClass('active');
        $(obj).addClass('active');

        selectedPage = parseInt($(obj).attr('page'))

        if (selectedPage == currentPage) {
            return;
        } else {
            currentPage = selectedPage                ;
        }
        loadDataTable(id, draw)


        // last
        if (currentPage === pageNumber) {

            $('.page-item').removeClass('first');
            $('.page-item').addClass('hide');
            $('.page-item').removeClass('last');

            toMakeFirst = parseInt(selectedPage - 4)

            if (selectedPage == pageNumber - 2) {
                $('#dots').addClass('hide');
            }

            for (var i = pageNumber; i > pageNumber - 5; i--) {
                $('.page-item[page=' + i + ']').removeClass('hide');

            }

            $(obj).removeClass('last')
            $('.page-item[page=' + toMakeFirst + ']').addClass('first');

            $('#pagingNext').attr('class', 'page-item disabled')
            $('#pagingPrev').attr('class', '')
            return;
        } else {

            $('#pagingNext').attr('class', '')
        }


        if (currentPage === 1) {
            $('#pagingPrev').attr('class', 'page-item disabled')

        } else {
            $('#pagingPrev').attr('class', '')
        }

        if ($(obj).hasClass('last')) {

            $('.page-item').removeClass('first');

            toshow = parseInt(selectedPage + 1)
            tohide = parseInt(selectedPage - 4)
            toMakeFirst = parseInt(selectedPage - 3)

            if (selectedPage == pageNumber - 2) {
                $('#dots').addClass('hide');
            }


            $('.page-item[page=' + toshow + ']').removeClass('hide').addClass('last');
            $(obj).removeClass('last')
            $('.page-item[page=' + tohide + ']').addClass('hide');
            $('.page-item[page=' + toMakeFirst + ']').addClass('first');

        } else if ($(obj).hasClass('first')) {


            $(obj).removeClass('last')
            toshow = parseInt(selectedPage - 1)
            tohide = parseInt(selectedPage + 4)
            toMakelast = parseInt(selectedPage + 3)

            if (selectedPage != pageNumber - 2) {
                $('#dots').removeClass('hide');
            }
            $('.page-item[page=' + toshow + ']').removeClass('hide').addClass('first');
            $('.page-item[page=' + toMakelast + ']').addClass('last');
            $(obj).removeClass('first')
            if (tohide != pageNumber) {
                $('.page-item[page=' + tohide + ']').addClass('hide');

            }

        }
    }


    function createlements(arr) {
        var htmlEl = '';
       
        for (var i = 0; i < arr.data.length; i++) {

            htmlEl += `<div>`;
            htmlEl += `id=${arr.data[i].sparepartId}`;
            htmlEl += ` & name=${arr.data[i].sparepartName}`;
            htmlEl += `</div>`;
        }
       
        $('#productsHolder').html(htmlEl)

    }

    $('#doSearch').click(function (e) {

        searchVal = $('#search').val();
        loaded = false;
        currentPage = 1;
        loadDataTable(id, draw)
        e.preventDefault();
    })


    $('body').on('click', '.lilength', function () {
        length = $(this).attr('value');
        $('#displayLength').text(length);
        loaded = false;
        currentPage = 1;
        loadDataTable(id, draw)

    })

})