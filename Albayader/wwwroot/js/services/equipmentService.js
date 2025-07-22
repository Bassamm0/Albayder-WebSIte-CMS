import { APIURL, jtoken } from '../config.js';
import { handleApiError } from '../utils/helpers.js';

export const saveEquipmentDetails = (operation, payload) => {
  return $.ajax({
    type: "POST",
    url: `${APIURL}servicedetails/${operation}`,
    contentType: "application/json; charset=utf-8",
    data: JSON.stringify(payload),
    headers: {
      RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
      Authorization: `Bearer ${jtoken}`,
    }
  }).fail(handleApiError);
};

export const deleteServiceDetails = (serviceDetailsId) => {
  return $.ajax({
    type: "POST",
    url: `${APIURL}servicedetails/deleteservicedetails`,
    contentType: "application/json; charset=utf-8",
    data: JSON.stringify({ serviceDetailsId: parseInt(serviceDetailsId) }),
    headers: {
      RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
      Authorization: `Bearer ${jtoken}`,
    }
  }).fail(handleApiError);
};