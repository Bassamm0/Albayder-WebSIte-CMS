export async function fetchDashboardData(year, APIURL, jtoken) {
    try {
        const response = await $.ajax({
            type: "POST",
            url: `${APIURL}dashboard/dashboarddata`,
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ year }),
            headers: {
                RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
                Authorization: `Bearer ${jtoken}`
            }
        });
        return { success: true, data: response };
    } catch (error) {
        if (error.status === 401) {
            window.location.href = 'Index';
        }
        return { success: false, error };
    }
}
