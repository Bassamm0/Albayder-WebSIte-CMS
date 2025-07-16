export function updateSummaryCards(data) {
    const summaries = [
        { id: 'preventiveCount', value: data.preventiveCount, label: 'Preventive Service' },
        { id: 'correctiveCount', value: data.correctiveCount, label: 'Corrective Service' },
        { id: 'otherCount', value: data.otherCount, label: 'Other Service' },
        { id: 'branchCount', value: data.branchCount, label: 'Branches' }
    ];

    summaries.forEach(({ id, value, label }) => {
        $(`#${id}`).html(`<h3>${value}</h3><p>${label}</p>`);
    });
}
