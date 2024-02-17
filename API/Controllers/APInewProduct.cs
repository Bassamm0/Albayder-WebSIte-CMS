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
    [Route("api/newproduct")]
    [ApiController]
    public class APInewProduct : ControllerBase
    {
        private newProductLogic newProductLogic = new newProductLogic();


        [Route("all")]

        [HttpGet]
        public async Task<List<EnewProduct>> getAllnewProduct()
        {

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            List<EnewProduct> newProduct = new List<EnewProduct>();
            newProduct = await newProductLogic.getAllnewProduct(logeduser);
            return newProduct;
        }


        [Route("getnewProductById")]

        [HttpPost]
        public async Task<EnewProduct> getnewProductById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EnewProduct newProduct = new EnewProduct();
            newProduct = await newProductLogic.getnewProductById(_id);
            if (newProduct == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return newProduct;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addnewProduct([FromBody] EnewProduct newProduct)
        {

            bool result = false;
            try
            {
                result = await newProductLogic.addnewProduct(newProduct);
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
        public async Task<Boolean> updatEnewProduct([FromBody] EnewProduct newProduct)
        {

            bool result = false;

            try
            {

                result = await newProductLogic.updatenewProduct(newProduct);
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
        public async Task<Boolean> deletenewProduct([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await newProductLogic.deletenewProduct(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removEnewProduct([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await newProductLogic.removenewProduct(id);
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
