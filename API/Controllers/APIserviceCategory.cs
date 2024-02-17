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
    [Route("api/serviceCategory")]
    [ApiController]
    public class APIserviceCategory : ControllerBase
    {
        private serviceCategoryLogic serviceCategoryLogic = new serviceCategoryLogic();

        [Route("all")]

        [HttpGet]
        public async Task<List<EserviceCategory>> getAllSeviceCategory()
        {


            List<EserviceCategory> serviceCategoryCategory = new List<EserviceCategory>();
            serviceCategoryCategory = await serviceCategoryLogic.getAllSeviceCategory();
            return serviceCategoryCategory;
        }

        [Route("getserviceCategoryById")]

        [HttpPost]
        public async Task<EserviceCategory> getserviceCategoryById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EserviceCategory serviceCategory = new EserviceCategory();
            serviceCategory = await serviceCategoryLogic.getserviceCategoryById(_id);
            if (serviceCategory == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return serviceCategory;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addserviceCategory([FromBody] EserviceCategory serviceCategory)
        {

            bool result = false;
            try
            {
                result = await serviceCategoryLogic.addserviceCategory(serviceCategory);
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
        public async Task<Boolean> updatEserviceCategory([FromBody] EserviceCategory serviceCategory)
        {

            bool result = false;

            try
            {

                result = await serviceCategoryLogic.updateserviceCategory(serviceCategory);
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
        public async Task<Boolean> deleteserviceCategory([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await serviceCategoryLogic.deleteserviceCategory(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removEserviceCategory([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await serviceCategoryLogic.removeserviceCategory(id);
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
