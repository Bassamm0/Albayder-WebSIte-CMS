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
    [Route("api/inventery")]
    [ApiController]
    public class APIinventery : ControllerBase
    {

        private inventeryLogic inventeryLogic = new inventeryLogic();

        [Route("all")]

        [HttpGet]
        public async Task<List<Einventery>> getAllinventery()
        {

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            List<Einventery> inventery = new List<Einventery>();
            inventery = await inventeryLogic.getAllinventery(logeduser);

            return inventery;
        }


        [Route("getinventeryById")]

        [HttpPost]
        public async Task<Einventery> getinventeryById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            Einventery inventery = new Einventery();
            inventery = await inventeryLogic.getinventeryById(_id);
            if (inventery == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return inventery;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addinventery([FromBody] Einventery inventery)
        {

            bool result = false;
            try
            {
                result = await inventeryLogic.addinventery(inventery);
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
        public async Task<Boolean> updatEinventery([FromBody] Einventery inventery)
        {

            bool result = false;

            try
            {

                result = await inventeryLogic.updateinventery(inventery);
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
        public async Task<Boolean> deleteinventery([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await inventeryLogic.deleteinventery(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removEinventery([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await inventeryLogic.removeinventery(id);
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
