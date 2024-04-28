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
    [Route("api/ShippingAddress/")]
    [ApiController]
    public class APIShippingAddress : ControllerBase
    {

        private ShippingAddressLogic ShippingAddressLogic = new ShippingAddressLogic();

        [Route("all")]
        [Authorize(Roles = "Administrator,Manager,Client Manager,Technicion")]
        [HttpGet]
        public async Task<List<EShippingAddress>> getAllShippingAddress()
        {

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            List<EShippingAddress> ShippingAddress = new List<EShippingAddress>();
            ShippingAddress = await ShippingAddressLogic.getAllShippingAddress(logeduser);

            return ShippingAddress;
        }

        [Route("usershippingaddress")]
        [Authorize]
        [HttpGet]
        public async Task<List<EShippingAddress>> getAllUserShippingAddress()
        {
            EUser eUser = new EUser();
            eUser = GetCurrentUser();
        

            List<EShippingAddress> ShippingAddress = new List<EShippingAddress>();
           
                ShippingAddress = await ShippingAddressLogic.getAllUserShippingAddress(eUser.UserId);

            

            return ShippingAddress;
        }

        [Route("getShippingAddressById")]
        [Authorize]
        [HttpPost]
        public async Task<EShippingAddress> getShippingAddressById([FromBody] JsonElement objData)
        {


            int _id = objData.GetProperty("id").GetInt16();
            EShippingAddress ShippingAddress = new EShippingAddress();
            ShippingAddress = await ShippingAddressLogic.getShippingAddressById(_id);
            if (ShippingAddress == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return ShippingAddress;
        }

        [Route("add")]
        [Authorize]
        [HttpPost]
        public async Task<Boolean> addShippingAddress([FromBody] EShippingAddress ShippingAddress)
        {


            bool result = false;
            try
            {
                EUser eUser = new EUser();
                eUser = GetCurrentUser();
                ShippingAddress.CreatedAt= DateTime.UtcNow;
                ShippingAddress.UpdatedAt= DateTime.UtcNow;
                ShippingAddress.UserId = eUser.UserId;
               
                result = await ShippingAddressLogic.addShippingAddress(ShippingAddress);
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
        public async Task<Boolean> updateShippingAddress([FromBody] EShippingAddress ShippingAddress)
        {

            bool result = false;

            try
            {
                EUser eUser = new EUser();
                eUser = GetCurrentUser();

                ShippingAddress.UserId = eUser.UserId;

                result = await ShippingAddressLogic.updateShippingAddress(ShippingAddress);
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
        public async Task<Boolean> deleteShippingAddress([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await ShippingAddressLogic.deleteShippingAddress(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removeShippingAddress([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await ShippingAddressLogic.removeShippingAddress(id);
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

        [Route("setaddressdefualt")]
        [Authorize]
        [HttpPost]
        public async Task<Boolean> setAddressDefualt([FromBody] JsonElement objData)
        {

            bool result = false;

            try

            {

                EUser eUser = new EUser();
                eUser = GetCurrentUser();
                var AddressId = objData.GetProperty("addressId").GetInt16();


                result = await ShippingAddressLogic.setAddressDefualt(AddressId, eUser.UserId);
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
