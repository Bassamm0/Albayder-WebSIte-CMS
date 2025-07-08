export const activateMenu = () => {
    const path = window.location.pathname;
    const page = path.split('/').pop();

    const menuMapping = {
        // Single mappings
        Dashboard: ['#dashboardMenu'],
        preventiveStart: ['#serviceStartMenu'],
        Quote: ['#QuoteMenu'],
        Reports: ['#reportMenu'],
        Company: ['#clientMenu'],
        Calendar: ['#calenderMenu'],

        // Grouped mappings
        newService: ['#servcieMenu'],
        draftService: ['#servcieMenu'],
        waitingService: ['#servcieMenu'],
        publish: ['#servcieMenu'],

        tickets: ['#TicketsMenu'],
        ticketclosed: ['#TicketsMenu'],
        request: ['#TicketsMenu', '#ticketdetails'],

        materials: ['#settingMenu'],
        Equipments: ['#settingMenu'],
        qrcode: ['#settingMenu'],
        event: ['#settingMenu'],

        // CMS mappings
        category: ['#CMS', '#productcategory'],
        products: ['#CMS', '#products'],
        SpareParts: ['#CMS', '#spareparts'],
        offerService: ['#CMS', '#offerService'],
        supplier: ['#CMS', '#supplier'],
        mainScroll: ['#CMS', '#mainScroll'],
        news: ['#CMS', '#news'],
        SparePartCategory: ['#CMS', '#SparePartCategory'],
        serviceCategory: ['#CMS', '#serviceCategory']
    };

    (menuMapping[page] || []).forEach(selector => {
        $(selector).addClass('active');
    });
};