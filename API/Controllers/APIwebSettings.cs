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
    [Route("api/websetting")]
    [ApiController]
    public class APIwebSettings : ControllerBase
    {
        private webSettingsLogic webSettingsLogic = new webSettingsLogic();


        [Route("all")]

        [HttpGet]
        public async Task<List<EwebSettings>> getAllwebSettings()
        {

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            List<EwebSettings> webSettings = new List<EwebSettings>();
            webSettings = await webSettingsLogic.getAllwebSettings(logeduser);
            return webSettings;
        }


        [Route("getwebSettingsById")]

        [HttpPost]
        public async Task<EwebSettings> getwebSettingsById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EwebSettings webSettings = new EwebSettings();
            webSettings = await webSettingsLogic.getwebSettingsById(_id);
            if (webSettings == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return webSettings;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addwebSettings([FromBody] EwebSettings webSettings)
        {

            bool result = false;
            try
            {
                result = await webSettingsLogic.addwebSettings(webSettings);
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
        public async Task<Boolean> updatEwebSettings([FromBody] EwebSettings webSettings)
        {

            bool result = false;

            try
            {

                result = await webSettingsLogic.updatewebSettings(webSettings);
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
        public async Task<Boolean> deletewebSettings([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await webSettingsLogic.deletewebSettings(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removEwebSettings([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await webSettingsLogic.removewebSettings(id);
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
