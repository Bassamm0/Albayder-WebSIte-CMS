export const safeValue = (value, defaultValue = '') => {
  return value !== null && value !== undefined ? value : defaultValue;
};

export const safeReplace = (str, search, replacement, defaultValue = '') => {
  const safeStr = safeValue(str, defaultValue);
  return safeStr.replace(new RegExp(search, 'g'), replacement);
};

export const handleApiError = (error) => {
  console.error('API Error:', {
    status: error.status,
    response: error.responseText,
    url: error.url
  });
  
  if (error.status === 401) {
    window.location.href = "Index";
  }
  
  toastr.error("Operation failed. Please try again.");
};