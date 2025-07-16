import { ROLES } from './constants.js';

export function getConfig() {
    return {
        APIURL: $('#APIURI').val(),
        role: $('#uRol').val().toLowerCase(),
        jtoken: $('#utoken').val()
    };
}

export function shouldInitializeDashboard(role) {
    return [...ROLES.BASIC, ...ROLES.ADVANCED].includes(role);
}

export function shouldShowAdvancedCharts(role) {
    return ROLES.ADVANCED.includes(role);
}
