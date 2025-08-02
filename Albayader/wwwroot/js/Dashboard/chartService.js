import { MONTHS, CHART_COLORS } from './constants.js';

let chartInstances = {};

export function destroyAllCharts() {
    Object.values(chartInstances).forEach(chart => chart?.destroy());
    chartInstances = {};
}

export function createCharts(data, Chart, role, shouldShowAdvancedChartsFn) {
    createServiceCharts(data, Chart);

    if (shouldShowAdvancedChartsFn(role)) {
        createAdvancedCharts(data, Chart);
    }
}

// ───────────── Service Charts ─────────────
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
            labels: [ window.i18n?._Preventive, window.i18n?._Corrective_AMC, window.i18n?._Corrective_Non_AMC],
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
                    text: window.i18n?._Service_Types_Ratio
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
                    label:window.i18n?._Preventive,
                    data: fillMissingMonths(data.preventMonth),
                    backgroundColor: CHART_COLORS.PREVENTIVE.replace('0.7', '0.5'),
                    borderColor: CHART_COLORS.PREVENTIVE.replace('0.7', '1'),
                    borderWidth: 1
                },
                {
                    label: window.i18n?._Corrective_AMC,
                    data: fillMissingMonths(data.correctiveMonthAMC),
                    backgroundColor: CHART_COLORS.CORRECTIVE_AMC.replace('0.7', '0.5'),
                    borderColor: CHART_COLORS.CORRECTIVE_AMC.replace('0.7', '1'),
                    borderWidth: 1
                },
                {
                    label: window.i18n?._Corrective_Non_AMC,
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
                    text:window.i18n?._Monthly_Services_Breakdown
                }
            }
        }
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
                label: window.i18n?._All_Services,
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
                    text: window.i18n?._Total_Services_Per_Month
                }
            }
        }
    });
}

// ───────────── Advanced Charts ─────────────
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
                    label: window.i18n?._Preventive,
                    data: getBranchValues(branchNames, preventiveData),
                    backgroundColor: CHART_COLORS.PREVENTIVE.replace('0.7', '0.5'),
                    borderColor: CHART_COLORS.PREVENTIVE.replace('0.7', '1'),
                    borderWidth: 1
                },
                {
                    label: window.i18n?._Corrective,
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

function createServiceTypeCharts(monthlyTypeData, branchTypeData, Chart) {
    createMonthlyServiceTypeChart(monthlyTypeData, Chart);
    createBranchServiceTypeChart(branchTypeData, Chart);
}

function createMonthlyServiceTypeChart(data, Chart) {
    const serviceTypes = getServiceTypes();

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
                    text: window.i18n?._Service_Types_Per_Month
                }
            }
        }
    });
}

function createBranchServiceTypeChart(data, Chart) {
    const serviceTypes = getServiceTypes();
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

// ───────────── Helpers ─────────────
function fillMissingMonths(data) {
    return MONTHS.map(month => {
        const found = data?.find(item => item.monthName === month);
        return found?.value || 0;
    });
}

function getBranchValues(branches, data) {
    return branches.map(branch => {
        const found = data?.find(item => item.branchName === branch);
        return found?.value || 0;
    });
}


function getServiceTypeValues(periods, data, type) {
    if(window.currentCulture === 'ar') {
    return periods.map(period => {
        const found = data?.find(item =>
            item.monthName === period && item.vistTypeNameAr === type
        );
        return found?.value || 0;
    });
    }else {
    return periods.map(period => {
        const found = data?.find(item =>
            item.monthName === period && item.vistTypeName === type
        );
        return found?.value || 0;
    });
    }

    
}

function getServiceTypeValuesForBranches(branches, data, type) {
   
    if(window.currentCulture === 'ar') {
    return branches.map(branch => {
        const found = data?.find(item =>
            item.branchName === branch && item.vistTypeNameAr === type
        );
        return found?.value || 0;
    });
    }else {
    return branches.map(branch => {
        const found = data?.find(item =>
            item.branchName === branch && item.vistTypeName === type
        );
        return found?.value || 0;
    });
    }
   
}

function getServiceTypeColor(type, opacity) {
    console.log('getServiceTypeColor', type, opacity);
    const colors = {
        "Planned": CHART_COLORS.PLANNED,
        "Warranty": CHART_COLORS.WARRANTY,
        "Repairing": CHART_COLORS.REPAIRING,
        "Commissioning and Startup": CHART_COLORS.COMMISSIONING,
        "Installation": CHART_COLORS.INSTALLATION,
        "Site Inspection": CHART_COLORS.INSPECTION,
        "Emergency": CHART_COLORS.EMERGENCY,
        "Breakdown Emergency": CHART_COLORS.BREAKDOWN,
        "مخطط": CHART_COLORS.PLANNED,
        "ضمان": CHART_COLORS.WARRANTY,
        "إصلاح": CHART_COLORS.REPAIRING,
        "التشغيل والبدء": CHART_COLORS.COMMISSIONING,
        "تركيب": CHART_COLORS.INSTALLATION,
        "تفتيش الموقع": CHART_COLORS.INSPECTION,
        "طارئ": CHART_COLORS.EMERGENCY,
        "طوارئ أعطال": CHART_COLORS.BREAKDOWN

    };
    return colors[type].replace('0.7', opacity);
}

function getServiceTypes() {
    return [
        window.i18n?._Planned,
        window.i18n?._Warranty,
        window.i18n?._Repairing,
        window.i18n?._Commissioning_and_Startup,
        window.i18n?._Installation,
        window.i18n?._Site_Inspection,
        window.i18n?._Emergency,
        window.i18n?._Breakdown_Emergency
    ];
}
