using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LOGIC;
using Entity;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using static DAL.DALException;
using System.Globalization;

namespace API.Controllers
{
    [Route("api/inquiry")]
    [ApiController]
    public class APIinquiry : ControllerBase
    {
        private inquiryLogic _inquiryLogic = new inquiryLogic();

        [Route("all")]
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<List<Einquiry>> getinquiry()
        {
            List<Einquiry> inquiry = new List<Einquiry>();
            inquiry = await _inquiryLogic.getinquiry();

            return inquiry;
        }

        [Route("getinquiry")]
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<Einquiry> getSingleinquiry(JsonElement objData)
        {

            int _id = objData.GetProperty("id").GetInt16();
            Einquiry inquiry = new Einquiry();
            inquiry = await _inquiryLogic.getinquiryById(_id);

            return inquiry;
        }


        [Route("add")]
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<Einquiry> addinquiry([FromBody] Einquiry inquiry)
        {

            var result = new Einquiry();

            try
            {
                result = await _inquiryLogic.addinquiry(inquiry);
            }
            catch (Exception ex)
            {
                if (ex.Message == "The given key was not present in the dictionary.")
                {
                    throw new DomainValidationFundException("Validation : One or more paramter are missing in the request,Error could be becuase of case sensetive");
                }
                if (ex.InnerException.ToString().Contains("Cannot insert the value NULL into column"))
                {
                    throw new DomainValidationFundException("Validation : null value not allowed to one of the parameters");
                }

            }
            return result;
        }


        [Route("contact")]
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<EContact> contact([FromBody] EContact contact)
        {

            var result = new EContact();

            try
            {
                result = await _inquiryLogic.contact(contact);
            }
            catch (Exception ex)
            {
                if (ex.Message == "The given key was not present in the dictionary.")
                {
                    throw new DomainValidationFundException("Validation : One or more paramter are missing in the request,Error could be becuase of case sensetive");
                }
                if (ex.InnerException.ToString().Contains("Cannot insert the value NULL into column"))
                {
                    throw new DomainValidationFundException("Validation : null value not allowed to one of the parameters");
                }

            }
            return result;
        }


        [Route("update")]
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<bool> updateinquiry([FromBody] Einquiry updatedinquiry)

        {

            bool result = false;

            try
            {
                if (updatedinquiry != null)
                {
                    result = await _inquiryLogic.updateinquiry(updatedinquiry);

                }
            }
            catch (Exception ex)
            {
                if (ex.Message == "The given key was not present in the dictionary.")
                {
                    throw new DomainValidationFundException("Validation : One or more paramter are missing in the request,Error could be becuase of case sensetive");
                }
                if (ex.InnerException != null && ex.InnerException.ToString().Contains("Cannot insert the value NULL into column"))
                {
                    throw new DomainValidationFundException("Validation : null value not allowed to one of the parameters");
                }
                return false;
            }

            return result;
        }

        [Route("remove")]
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<bool> removeinquiry([FromBody] JsonElement objData)
        {

            bool result = false;
            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await _inquiryLogic.removeinquiry(id);
            }
            catch (Exception ex)
            {
                if (ex.Message == "The given key was not present in the dictionary.")
                {
                    throw new DomainValidationFundException("Validation : One or more paramter are missing in the request,Error could be becuase of case sensetive");
                }
                if (ex.InnerException.ToString().Contains("Cannot insert the value NULL into column"))
                {
                    throw new DomainValidationFundException("Validation : null value not allowed to one of the parameters");
                }
                return false;
            }

            return result;
        }
    }
}
