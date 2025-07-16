export function showLoadingState() {
    $('#dashboardLoading').show();
}

export function hideLoadingState() {
    $('#dashboardLoading').hide();
}

export function showError(message) {
    const errorElement = $('#dashboardError');
    errorElement.text(message).show();
    setTimeout(() => errorElement.fadeOut(), 5000);
}
