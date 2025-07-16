// /wwwroot/js/pages/branchModule.js

import { setupBranchDeletion } from '../services/branchService.js';

$(document).ready(() => {
    const jtoken = $('#utoken').val();
    setupBranchDeletion(jtoken);
});
