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
    [Route("api/offerservice")]
    [ApiController]
    public class APIofferService : ControllerBase
    {
        private offerServiceLogic offerServiceLogic = new offerServiceLogic();


        [Route("all")]

        [HttpGet]
        public async Task<List<EofferService>> getAllofferService()
        {

           
            List<EofferService> offerService = new List<EofferService>();
            offerService = await offerServiceLogic.getAllofferService();
            return offerService;
        }
        [Route("allbycategory")]

        [HttpPost]
        public async Task<List<EofferService>> getofferServiceByCategory([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            List<EofferService> offerService = new List<EofferService>();
            offerService = await offerServiceLogic.getofferServiceByCategory(_id);
            return offerService;
        }

        [Route("allcategory")]

        [HttpGet]
        public async Task<List<EserviceCategory>> getAllSeviceCategory()
        {

          
            List<EserviceCategory> offerServiceCategory = new List<EserviceCategory>();
            offerServiceCategory = await offerServiceLogic.getAllSeviceCategory();
            return offerServiceCategory;
        }

        [Route("getofferServiceById")]

        [HttpPost]
        public async Task<EofferService> getofferServiceById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EofferService offerService = new EofferService();
            offerService = await offerServiceLogic.getofferServiceById(_id);
            if (offerService == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return offerService;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addofferService([FromBody] EofferService offerService)
        {

            bool result = false;
            try
            {
                result = await offerServiceLogic.addofferService(offerService);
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
        public async Task<Boolean> updatEofferService([FromBody] EofferService offerService)
        {

            bool result = false;

            try
            {

                result = await offerServiceLogic.updateofferService(offerService);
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
        public async Task<Boolean> deleteofferService([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await offerServiceLogic.deleteofferService(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removEofferService([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await offerServiceLogic.removeofferService(id);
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
