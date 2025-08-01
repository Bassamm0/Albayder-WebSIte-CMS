export function updateSummaryCards(data) {
    const summaries = [
        { id: 'preventiveCount', value: data.preventiveCount, label: window.i18n?._Preventive_Service },
        { id: 'correctiveCount', value: data.correctiveCount, label: window.i18n?._Corrective_Service },
        { id: 'otherCount', value: data.otherCount, label: window.i18n?._Other_Service },
        { id: 'branchCount', value: data.branchCount, label: window.i18n?._Branches }
    ];

    summaries.forEach(({ id, value, label }) => {
        $(`#${id}`).html(`<h3>${value}</h3><p>${label}</p>`);
    });
}
