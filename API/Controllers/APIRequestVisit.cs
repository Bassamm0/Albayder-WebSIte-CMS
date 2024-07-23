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
    [Route("api/requestVisit/")]
    [ApiController]
    public class APIRequestVisit : ControllerBase
    {

        private RequestVisitLogic RequestVisitLogic = new RequestVisitLogic();

        [Route("all")]
        [Authorize(Roles = "Administrator,Manager,Client Manager,Technicion")]
        [HttpGet]
        public async Task<List<ERequestVisit>> getAllRequestVisit()
        {

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            List<ERequestVisit> RequestVisit = new List<ERequestVisit>();
            RequestVisit = await RequestVisitLogic.getAllRequestVisit(logeduser);

            return RequestVisit;
        }

        [Route("userRequestVisitOpen")]
        [Authorize]
        [HttpGet]
        public async Task<List<ERequestVisit>> getAllOpenUserRequestVisit()
        {
            EUser eUser = new EUser();
            eUser = GetCurrentUser();


            List<ERequestVisit> RequestVisit = new List<ERequestVisit>();

            RequestVisit = await RequestVisitLogic.getAllOpenUserRequestVisit(eUser.UserId);



            return RequestVisit;
        }
        [Route("userRequestVisitClosed")]
        [Authorize]
        [HttpGet]
        public async Task<List<ERequestVisit>> getAllClosedUserRequestVisit()
        {
            EUser eUser = new EUser();
            eUser = GetCurrentUser();


            List<ERequestVisit> RequestVisit = new List<ERequestVisit>();

            RequestVisit = await RequestVisitLogic.getAllClosedUserRequestVisit(eUser.UserId);



            return RequestVisit;
        }
        [Route("getRequestVisitById")]
        [Authorize]
        [HttpPost]
        public async Task<ERequestVisit> getRequestVisitById([FromBody] JsonElement objData)
        {


            int _id = objData.GetProperty("id").GetInt16();
            ERequestVisit RequestVisit = new ERequestVisit();
            RequestVisit = await RequestVisitLogic.getRequestVisitById(_id);
            if (RequestVisit == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return RequestVisit;
        }

        [Route("add")]
        [Authorize]
        [HttpPost]
        public async Task<Boolean> addRequestVisit([FromBody] ERequestVisit RequestVisit)
        {


            bool result = false;
            try
            {
                EUser eUser = new EUser();
                eUser = GetCurrentUser();
                RequestVisit.creationDate = DateTime.UtcNow;
                RequestVisit.UserId = eUser.UserId;
                RequestVisit.statusId = 1;

                result = await RequestVisitLogic.addRequestVisit(RequestVisit);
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
        [Authorize]
        [HttpPost]
        public async Task<Boolean> updateRequestVisit([FromBody] ERequestVisit RequestVisit)
        {

            bool result = false;

            try
            {
                EUser eUser = new EUser();
                eUser = GetCurrentUser();

                RequestVisit.UserId = eUser.UserId;

                result = await RequestVisitLogic.updateRequestVisit(RequestVisit);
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
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> deleteRequestVisit([FromBody] JsonElement objData)

        {
            var requestVisitId = objData.GetProperty("requestVisitId").GetInt16();

            bool result = false;
            result = await RequestVisitLogic.deleteRequestVisit(requestVisitId);

            return result;
        }
        [Route("remove")]
        [Authorize]
        [HttpPost]
        public async Task<Boolean> removeRequestVisit([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var requestVisitId = objData.GetProperty("requestVisitId").GetInt16();


                result = await RequestVisitLogic.removeRequestVisit(requestVisitId);
            }
            catch (Exception ex)
            {
                if (ex.Message == "The given key was not present in the dictionary.")
                {
                    throw new DomainValidationFundException("Validation : One or more paramter are missing in the request,Error could be becuase of case sensetive");
                }
                if (ex.Message == "Defualt address can not be delete!")
                {
                    throw new DomainValidationFundException("Validation : Defualt address can not be delete!");
                }
                return false;
            }

            return result;
        }

        [Route("changestatus")]
        [Authorize]
        [HttpPost]
        public async Task<Boolean> changeStatus([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var requestVisitId = objData.GetProperty("requestVisitId").GetInt16();
                var statusId = objData.GetProperty("statusId").GetInt16();


                result = await RequestVisitLogic.changeStatus(requestVisitId, requestVisitId);
            }
            catch (Exception ex)
            {
                if (ex.Message == "The given key was not present in the dictionary.")
                {
                    throw new DomainValidationFundException("Validation : One or more paramter are missing in the request,Error could be becuase of case sensetive");
                }
                if (ex.Message == "Defualt address can not be delete!")
                {
                    throw new DomainValidationFundException("Validation : Defualt address can not be delete!");
                }
                return false;
            }

            return result;
        }


        private EUser GetCurrentUser()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            if (identity != null)
            {
                var userClaims = identity.Claims;
                return new EUser
                {
                    Username = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value,
                    Email = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Email)?.Value,
                    FirstName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.GivenName)?.Value,
                    Lastname = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Surname)?.Value,
                    UserRole = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value,
                    UserId = Convert.ToInt32(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Sid)?.Value),
                    Mobile = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.MobilePhone)?.Value,
                    PositionId = Convert.ToInt32(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Actor)?.Value),
                    NationalityName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Country)?.Value,
                    ResidentContry = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Locality)?.Value,
                    Birthday = Convert.ToDateTime(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.DateOfBirth)?.Value),
                    PictureFileName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Thumbprint)?.Value,
                    City = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.StateOrProvince)?.Value,
                    CompanyId = Convert.ToInt32(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.PrimarySid)?.Value),
                    BranchId = Convert.ToInt32(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.GroupSid)?.Value),
                    CompanyName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.PrimaryGroupSid)?.Value,
                    BranchName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.DenyOnlySid)?.Value,

                };

            }
            return null;
        }

    }
}
