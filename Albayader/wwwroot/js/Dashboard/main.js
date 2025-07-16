import { initDashboard } from './dashboard.js';

$(document).ready(async () => {
    try {
        if ($('#dashboardContainer').length) {
            await initDashboard();
        }
    } catch (error) {
        console.error('Dashboard initialization failed:', error);
    }
});
