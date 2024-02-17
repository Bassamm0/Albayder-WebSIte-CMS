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
    [Route("api/mainScroll")]
    [ApiController]
    public class APImainScroll : ControllerBase
    {
        private mainScrollLogic mainScrollLogic = new mainScrollLogic();


        [Route("all")]

        [HttpGet]
        public async Task<List<EmainScroll>> getAllmainScroll()
        {

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            List<EmainScroll> mainScroll = new List<EmainScroll>();
            mainScroll = await mainScrollLogic.getAllmainScroll(logeduser);
            return mainScroll;
        }


        [Route("getmainScrollById")]

        [HttpPost]
        public async Task<EmainScroll> getmainScrollById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EmainScroll mainScroll = new EmainScroll();
            mainScroll = await mainScrollLogic.getmainScrollById(_id);
            if (mainScroll == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return mainScroll;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addmainScroll([FromBody] EmainScroll mainScroll)
        {

            bool result = false;
            try
            {
                result = await mainScrollLogic.addmainScroll(mainScroll);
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
        public async Task<Boolean> updatEmainScroll([FromBody] EmainScroll mainScroll)
        {

            bool result = false;

            try
            {

                result = await mainScrollLogic.updatemainScroll(mainScroll);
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
        public async Task<Boolean> deletemainScroll([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await mainScrollLogic.deletemainScroll(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removEmainScroll([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await mainScrollLogic.removemainScroll(id);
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
