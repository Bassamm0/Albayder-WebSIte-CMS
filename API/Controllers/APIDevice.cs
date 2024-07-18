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
    [Route("api/device")]
    [ApiController]
    public class APIdevice : ControllerBase
    {
        private deviceLogic _deviceLogic = new deviceLogic();

        [Route("all")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpGet]
        public async Task<List<EDevice>> getdevice()
        {
            List<EDevice> device = new List<EDevice>();
            device = await _deviceLogic.getdevices();

            return device;
        }

        [Route("getdevice")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<EDevice> getSingleDevice(JsonElement objData)
        {

            int _id = objData.GetProperty("id").GetInt16();
            EDevice device = new EDevice();
            device = await _deviceLogic.getdeviceById(_id);

            return device;
        }


        [Route("add")]
        //[Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<EDevice> adddevice([FromBody] EDevice device)
        {

            var result = new EDevice();

            try
            {
                device.createdDate=DateTime.Now;
                result = await _deviceLogic.adddevice(device);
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


        [Route("addUserDevice")]
        [Authorize()]
        [HttpPost]
        public async Task<EUserDevices> addUserDevice([FromBody] JsonElement objData)
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);

            var result = new EUserDevices();
            var deviceUniqueId = objData.GetProperty("deviceUniqueId").GetString();
            var fcmToken = objData.GetProperty("fcmToken").GetString();
            var deviceName= objData.GetProperty("deviceName").GetString();
            try
            {

                 result = await _deviceLogic.addUserDevice(logeduser.UserId, deviceUniqueId,fcmToken,deviceName);
            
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
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<Boolean> updatEDevice([FromBody] EDevice updateddevice)

        {

            bool result = false;

            try
            {
                if (updateddevice != null)
                {
                    result = await _deviceLogic.updatedevice(updateddevice);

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
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<Boolean> removeDevice([FromBody] JsonElement objData)
        {

            bool result = false;
            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await _deviceLogic.removedevice(id);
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
