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
    [Route("api/supplier")]
    [ApiController]
    public class APIsupplier : ControllerBase
    {
        private supplierLogic supplierLogic = new supplierLogic();


        [Route("all")]

        [HttpGet]
        public async Task<List<Esupplier>> getAllsupplier()
        {

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            List<Esupplier> supplier = new List<Esupplier>();
            supplier = await supplierLogic.getAllsupplier(logeduser);
            return supplier;
        }


        [Route("getsupplierdetails")]

        [HttpPost]
        public async Task<Esupplier> getsupplierById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            Esupplier supplier = new Esupplier();
            supplier = await supplierLogic.getsupplierById(_id);
            if (supplier == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return supplier;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addsupplier([FromBody] Esupplier supplier)
        {

            bool result = false;
            try
            {
                result = await supplierLogic.addsupplier(supplier);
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
        public async Task<Boolean> updatEsupplier([FromBody] Esupplier supplier)
        {

            bool result = false;

            try
            {

                result = await supplierLogic.updatesupplier(supplier);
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
        public async Task<Boolean> deletesupplier([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await supplierLogic.deletesupplier(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removEsupplier([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await supplierLogic.removesupplier(id);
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
