// Configuration Constants
const MONTHS = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
const ROLES = {
    BASIC: ['supervisor'],
    ADVANCED: ['administrator', 'manager', 'client manager', 'branch manager', 'support']
};
const CHART_COLORS = {
    PREVENTIVE: 'rgba(76, 203, 133, 0.7)',
    CORRECTIVE_AMC: 'rgba(138, 19, 250, 0.7)',
    CORRECTIVE_NON_AMC: 'rgba(255, 127, 0, 0.7)',
    WARRANTY: 'rgba(54, 162, 235, 0.7)',
    REPAIRING: 'rgba(76, 203, 133, 0.7)',
    COMMISSIONING: 'rgba(111, 66, 193, 0.7)',
    INSTALLATION: 'rgba(9, 168, 200, 0.7)',
    INSPECTION: 'rgba(214, 51, 132, 0.7)',
    EMERGENCY: 'rgba(200, 53, 0, 0.7)',
    BREAKDOWN: 'rgba(194, 0, 0, 0.7)'
};

// Chart instances cache
let chartInstances = {};

// Initialize Chart.js
// Initialize Chart.js - More robust version
async function initializeChartJS() {
    // Check if already loaded
    if (window.Chart) {
        return window.Chart;
    }

    // Try loading from CDN with fallback
    return new Promise((resolve, reject) => {
        // First try traditional script loading
        const script = document.createElement('script');
        script.src = 'https://cdn.jsdelivr.net/npm/chart.js@4.4.0/dist/chart.umd.min.js';
        script.onload = () => {
            if (window.Chart) {
                // Register required components
                window.Chart.register(...(window.Chart.registerables || []));
                resolve(window.Chart);
            } else {
                reject(new Error('Chart.js not loaded'));
            }
        };
        script.onerror = () => {
            reject(new Error('Failed to load Chart.js'));
        };
        document.head.appendChild(script);
    });
}

// Dashboard Initialization
export const initDashboard = async () => {
    // Initialize Chart.js first
    const Chart = await initializeChartJS();
    if (!Chart) {
        showError('Failed to load chart library. Please refresh the page.');
        return;
    }

    const { APIURL, role, jtoken } = getConfig();

    if (!shouldInitializeDashboard(role)) return;

    initializeYearSelector(APIURL, jtoken, role, Chart);
    await loadInitialData(APIURL, jtoken, role, Chart);
};

// Configuration Helpers
function getConfig() {
    return {
        APIURL: $('#APIURI').val(),
        role: $('#uRol').val().toLowerCase(),
        jtoken: $('#utoken').val()
    };
}

function shouldInitializeDashboard(role) {
    return [...ROLES.BASIC, ...ROLES.ADVANCED].includes(role);
}

// Initialization Flow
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

// Data Loading
async function loadDashboardData(year, APIURL, jtoken, role, Chart) {
    try {
        showLoadingState();
        const response = await fetchDashboardData(year, APIURL, jtoken);

        updateSummaryCards(response.data);
        createServiceCharts(response.data, Chart);

        if (shouldShowAdvancedCharts(role)) {
            createAdvancedCharts(response.data, Chart);
        }
    } catch (error) {
        handleDataError(error);
    } finally {
        hideLoadingState();
    }
}

async function fetchDashboardData(year, APIURL, jtoken) {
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

// UI Updates
function updateSummaryCards(data) {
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

// Chart Creation
function createServiceCharts(data, Chart) {
    createServiceRatioChart(data, Chart);
    createMonthlyServiceChart(data, Chart);
    createAllServicesChart(data.allServiceMonth, Chart);
}

function createServiceRatioChart(data, Chart) {
    const ctx = document.getElementById('areaChart');
    chartInstances.pieChart = new Chart(ctx, {
        type: 'pie',
        data: {
            labels: ["Preventive", "Corrective AMC", "Corrective Non-AMC"],
            datasets: [{
                data: [data.preventiveCount, data.correctiveAMCCount, data.correctiveNoneAMCCount],
                backgroundColor: [
                    CHART_COLORS.PREVENTIVE,
                    CHART_COLORS.CORRECTIVE_AMC,
                    CHART_COLORS.CORRECTIVE_NON_AMC
                ],
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: 'Service Types Ratio'
                }
            }
        }
    });
}

function createMonthlyServiceChart(data, Chart) {
    const ctx = document.getElementById('lineChart');
    chartInstances.lineChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: MONTHS,
            datasets: [
                {
                    label: "Preventive",
                    data: fillMissingMonths(data.preventMonth),
                    backgroundColor: CHART_COLORS.PREVENTIVE.replace('0.7', '0.5'),
                    borderColor: CHART_COLORS.PREVENTIVE.replace('0.7', '1'),
                    borderWidth: 1
                },
                {
                    label: "Corrective AMC",
                    data: fillMissingMonths(data.correctiveMonthAMC),
                    backgroundColor: CHART_COLORS.CORRECTIVE_AMC.replace('0.7', '0.5'),
                    borderColor: CHART_COLORS.CORRECTIVE_AMC.replace('0.7', '1'),
                    borderWidth: 1
                },
                {
                    label: "Corrective Non-AMC",
                    data: fillMissingMonths(data.correctiveMonthNoneAMC),
                    backgroundColor: CHART_COLORS.CORRECTIVE_NON_AMC.replace('0.7', '0.5'),
                    borderColor: CHART_COLORS.CORRECTIVE_NON_AMC.replace('0.7', '1'),
                    borderWidth: 1
                }
            ]
        },
        options: {
            responsive: true,
            scales: {
                y: {
                    beginAtZero: true
                }
            },
            plugins: {
                title: {
                    display: true,
                    text: 'Monthly Services Breakdown'
                }
            }
        }
    });
}

function fillMissingMonths(data) {
    return MONTHS.map(month => {
        const found = data?.find(item => item.monthName === month);
        return found?.value || 0;
    });
}

function createAllServicesChart(serviceData, Chart) {
    const ctx = document.getElementById('donutChart');
    const filledData = fillMissingMonths(serviceData);

    chartInstances.donutChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: MONTHS,
            datasets: [{
                label: "All Services",
                data: filledData,
                backgroundColor: CHART_COLORS.WARRANTY.replace('0.7', '0.5'),
                borderColor: CHART_COLORS.WARRANTY.replace('0.7', '1'),
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: 'Total Services Per Month'
                }
            }
        }
    });
}

// Advanced Charts
function createAdvancedCharts(data, Chart) {
    createBranchServiceChart(data.preventiveBranch, data.correctiveBranch, Chart);
    createServiceTypeCharts(data.lsservicePerMonthVist, data.lsservicePerBranchVisit, Chart);
}

function createBranchServiceChart(preventiveData, correctiveData, Chart) {
    const branchNames = [...new Set([
        ...(preventiveData?.map(b => b.branchName) || []),
        ...(correctiveData?.map(b => b.branchName) || [])
    ])];

    const ctx = document.getElementById('barChart');
    chartInstances.barChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: branchNames,
            datasets: [
                {
                    label: "Preventive",
                    data: getBranchValues(branchNames, preventiveData),
                    backgroundColor: CHART_COLORS.PREVENTIVE.replace('0.7', '0.5'),
                    borderColor: CHART_COLORS.PREVENTIVE.replace('0.7', '1'),
                    borderWidth: 1
                },
                {
                    label: "Corrective",
                    data: getBranchValues(branchNames, correctiveData),
                    backgroundColor: CHART_COLORS.CORRECTIVE_AMC.replace('0.7', '0.5'),
                    borderColor: CHART_COLORS.CORRECTIVE_AMC.replace('0.7', '1'),
                    borderWidth: 1
                }
            ]
        },
        options: {
            indexAxis: 'y',
            responsive: true,
            scales: {
                x: {
                    beginAtZero: true
                }
            }
        }
    });
}

function getBranchValues(branches, data) {
    return branches.map(branch => {
        const found = data?.find(item => item.branchName === branch);
        return found?.value || 0;
    });
}

function createServiceTypeCharts(monthlyTypeData, branchTypeData, Chart) {
    createMonthlyServiceTypeChart(monthlyTypeData, Chart);
    createBranchServiceTypeChart(branchTypeData, Chart);
}

function createBranchServiceTypeChart(data, Chart) {
    const serviceTypes = [
        "Warranty", "Repairing", "Commissioning and Startup",
        "Installation", "Site Inspection", "Emergency", "Breakdown Emergency"
    ];
    const branchNames = [...new Set(data?.map(item => item.branchName) || [])];

    const ctx = document.getElementById('CorrectiveTypePerBranch');
    chartInstances.branchTypeChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: branchNames,
            datasets: serviceTypes.map(type => ({
                label: type,
                data: getServiceTypeValuesForBranches(branchNames, data, type),
                backgroundColor: getServiceTypeColor(type, 0.5),
                borderColor: getServiceTypeColor(type, 1),
                borderWidth: 1
            }))
        },
        options: {
            indexAxis: 'y',
            responsive: true,
            scales: {
                x: {
                    beginAtZero: true
                }
            }
        }
    });
}
function getServiceTypeValuesForBranches(branches, data, type) {
    return branches.map(branch => {
        const found = data?.find(item =>
            item.branchName === branch && item.vistTypeName === type
        );
        return found?.value || 0;
    });
}


function getServiceTypeValues(periods, data, type) {
    return periods.map(period => {
        const found = data?.find(item =>
            item.monthName === period && item.vistTypeName === type
        );
        return found?.value || 0;
    });
}


function createMonthlyServiceTypeChart(data, Chart) {
    const serviceTypes = [
        "Warranty", "Repairing", "Commissioning and Startup",
        "Installation", "Site Inspection", "Emergency", "Breakdown Emergency"
    ];

    const ctx = document.getElementById('CorrectiveTypePerMonth');
    chartInstances.correctiveType = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: MONTHS,
            datasets: serviceTypes.map(type => ({
                label: type,
                data: getServiceTypeValues(MONTHS, data, type),
                backgroundColor: getServiceTypeColor(type, 0.5),
                borderColor: getServiceTypeColor(type, 1),
                borderWidth: 1
            }))
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: 'Service Types Per Month'
                }
            }
        }
    });
}


function getServiceTypeColor(type, opacity) {
    const colors = {
        "Warranty": CHART_COLORS.WARRANTY,
        "Repairing": CHART_COLORS.REPAIRING,
        "Commissioning and Startup": CHART_COLORS.COMMISSIONING,
        "Installation": CHART_COLORS.INSTALLATION,
        "Site Inspection": CHART_COLORS.INSPECTION,
        "Emergency": CHART_COLORS.EMERGENCY,
        "Breakdown Emergency": CHART_COLORS.BREAKDOWN
    };
    return colors[type].replace('0.7', opacity);
}

// Utility Functions
function destroyAllCharts() {
    Object.values(chartInstances).forEach(chart => chart?.destroy());
    chartInstances = {};
}

function showLoadingState() {
    $('#dashboardLoading').show();
}

function hideLoadingState() {
    $('#dashboardLoading').hide();
}

function handleDataError(error) {
    console.error('Dashboard error:', error);
    showError('Failed to load dashboard data. Please try again.');
}

function showError(message) {
    const errorElement = $('#dashboardError');
    errorElement.text(message).show();
    setTimeout(() => errorElement.fadeOut(), 5000);
}

function shouldShowAdvancedCharts(role) {
    return ROLES.ADVANCED.includes(role);
}

// Initialize on DOM ready
$(document).ready(async () => {
    try {
        if ($('#dashboardContainer').length) {
            await initDashboard();
        }
    } catch (error) {
        console.error('Dashboard initialization failed:', error);
        showError('Failed to initialize dashboard. Please refresh the page.');
    }
});