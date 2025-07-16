import { getConfig, shouldInitializeDashboard, shouldShowAdvancedCharts } from './config.js';
import { fetchDashboardData } from './dataService.js';
import { updateSummaryCards } from './uiUpdater.js';
import { destroyAllCharts, createCharts } from './chartService.js';
import { showLoadingState, hideLoadingState, showError } from './utils.js';

export async function initializeChartJS() {
    if (window.Chart) return window.Chart;

    return new Promise((resolve, reject) => {
        const script = document.createElement('script');
        script.src = 'https://cdn.jsdelivr.net/npm/chart.js@4.4.0/dist/chart.umd.min.js';
        script.onload = () => {
            if (window.Chart) {
                window.Chart.register(...(window.Chart.registerables || []));
                resolve(window.Chart);
            } else reject(new Error('Chart.js not loaded'));
        };
        script.onerror = () => reject(new Error('Failed to load Chart.js'));
        document.head.appendChild(script);
    });
}

export async function initDashboard() {
    const Chart = await initializeChartJS();
    if (!Chart) {
        showError('Failed to load chart library. Please refresh the page.');
        return;
    }

    const { APIURL, role, jtoken } = getConfig();
    if (!shouldInitializeDashboard(role)) return;

    initializeYearSelector(APIURL, jtoken, role, Chart);
    await loadInitialData(APIURL, jtoken, role, Chart);
}

function initializeYearSelector(APIURL, jtoken, role, Chart) {
    const currentYear = new Date().getFullYear().toString();
    $('#ddyear').val(currentYear);

    $('#ddyear').on("change", async function () {
        await reloadDashboardData($(this).val(), APIURL, jtoken, role, Chart);
    });
}

async function loadInitialData(APIURL, jtoken, role, Chart) {
    const year = $('#ddyear').val();
    await loadDashboardData(year, APIURL, jtoken, role, Chart);
}

async function reloadDashboardData(year, APIURL, jtoken, role, Chart) {
    destroyAllCharts();
    await loadDashboardData(year, APIURL, jtoken, role, Chart);
}

async function loadDashboardData(year, APIURL, jtoken, role, Chart) {
    try {
        showLoadingState();
        const result = await fetchDashboardData(year, APIURL, jtoken);

        if (result.success) {
            updateSummaryCards(result.data);
            createCharts(result.data, Chart, role, shouldShowAdvancedCharts);
        } else {
            throw result.error;
        }
    } catch (error) {
        console.error('Dashboard error:', error);
        showError('Failed to load dashboard data. Please try again.');
    } finally {
        hideLoadingState();
    }
}
