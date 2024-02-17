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
    [Route("api/qrcode")]
    [ApiController]
    public class APIqrcode : ControllerBase
    {

        private qrcodeLogic qrcodeLogic = new qrcodeLogic();

        [Route("allequipmentqr")]
        [Authorize(Roles = "Administrator,Manager,Technicion,support,Client Manager")]
        [HttpGet]
        public async Task<List<EEquipmentqrcode>> getAllEquipmentqrcode()
        {

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            List<EEquipmentqrcode> qrcode = new List<EEquipmentqrcode>();
            qrcode = await qrcodeLogic.getAllEquipmentqrcode(logeduser);

            return qrcode;
        }


        [Route("getequipmentqrcodebyid")]
        [HttpPost]
        public async Task<EEquipmentqrcode> getEquipmentqrcodeById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EEquipmentqrcode qrcode = new EEquipmentqrcode();
            qrcode = await qrcodeLogic.getEquipmentqrcodeById(_id);
            if (qrcode == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return qrcode;
        }

        [Route("addequipmentqr")]
        [Authorize(Roles = "Administrator,Manager,Technicion,support")]
        [HttpPost]
        public async Task<Boolean> addEquipmentqrcode([FromBody] EEquipmentqrcode qrcode)
        {

            bool result = false;
            qrcode.createdDate= DateTime.UtcNow;
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            qrcode.createdBy = logeduser.UserId;
            try
            {
                result = await qrcodeLogic.addEquipmentqrcode(qrcode);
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

        [Route("updateequipmentqr")]
        [Authorize(Roles = "Administrator,Manager,Technicion,support")]
        [HttpPost]
        public async Task<Boolean> updatEquipmentqrcode([FromBody] EEquipmentqrcode qrcode)
        {

            bool result = false;

            try
            {

                result = await qrcodeLogic.updatEquipmentqrcode(qrcode);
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
       
        [Route("removeequipmentqr")]
        [Authorize(Roles = "Administrator,Manager,Technicion,support")]
        [HttpPost]
        public async Task<Boolean> removEquipmentqrcode([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await qrcodeLogic.removEquipmentqrcode(id);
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

        [Route("getequipmentqrcodebysrandeq")]
        [HttpPost]
        public async Task<EEquipmentqrcode> getEquipmentqrcodeBysr([FromBody] JsonElement objData)
        {
            int _eid = objData.GetProperty("eid").GetInt16();
            string _sr = objData.GetProperty("sr").GetString();
            EEquipmentqrcode qrcode = new EEquipmentqrcode();
            qrcode = await qrcodeLogic.getEquipmentqrcodeBysr(_eid, _sr);
            if (qrcode == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return qrcode;
        }

    }
}
