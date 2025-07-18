import { initQuoteUpload } from '../utils/quoteUploader.js';
import { initDynamicItems } from '../utils/dynamicItems.js';
import { initDropdowns } from '../utils/dropdownService.js';
import { setupValidation } from '../validation/validationRules.js';
import { handleCustomFileInput } from '../utils/utils.js';

$(document).ready(() => {
    initDropdowns();
    initDynamicItems();
    initQuoteUpload();
    setupValidation();
    handleCustomFileInput();
});
