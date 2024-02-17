using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LOGIC;
using Entity;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using static DAL.DALException;
using System.Globalization;
using System.Security.Claims;

namespace API.Controllers
{
    [Route("api/Partner")]
    [ApiController]
    public class APIPartner : ControllerBase
    {

        private PartnerLogic PartnerLogic = new PartnerLogic();

        [Route("all")]

        [HttpGet]
        public async Task<List<EPartner>> getAllSeviceCategory()
        {

            List<EPartner> PartnerCategory = new List<EPartner>();
            PartnerCategory = await PartnerLogic.getAllSeviceCategory();
            return PartnerCategory;
        }

        [Route("getPartnerById")]

        [HttpPost]
        public async Task<EPartner> getPartnerById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EPartner Partner = new EPartner();
            Partner = await PartnerLogic.getPartnerById(_id);
            if (Partner == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return Partner;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addPartner([FromBody] EPartner Partner)
        {


            bool result = false;
            try
            {
                result = await PartnerLogic.addPartner(Partner);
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

        [Route("update")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> updatEPartner([FromBody] EPartner Partner)
        {

            bool result = false;

            try
            {

                result = await PartnerLogic.updatePartner(Partner);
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
        [Route("delete")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> deletePartner([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await PartnerLogic.deletePartner(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removEPartner([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await PartnerLogic.removePartner(id);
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
