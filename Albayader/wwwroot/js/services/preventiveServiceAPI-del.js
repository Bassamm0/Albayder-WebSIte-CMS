// import { APIURL, jtoken } from '../config.js';
// import { handleApiError } from '../utils/helpers.js';

// export const getServiceDetails = (serviceId) => {
//   const Sdata = JSON.stringify({ id: serviceId });
//   return $.ajax({
//     type: "POST",
//     url: `${APIURL}aws/getservicebyid`,
//     contentType: "application/json; charset=utf-8",
//     data: Sdata,
//     headers: {
//       RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
//       Authorization: `Bearer ${jtoken}`,
//     }
//   }).fail(handleApiError);
// };

// export const updateServiceStatus = (payload) => {
//   return $.ajax({
//     type: "POST",
//     url: `${APIURL}service/updatestatus`,
//     contentType: "application/json; charset=utf-8",
//     data: JSON.stringify(payload),
//     headers: {
//       RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
//       Authorization: `Bearer ${jtoken}`,
//     }
//   }).fail(handleApiError);
// };