using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LOGIC;
using Entity;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using static DAL.DALException;
using System.Globalization;
using System.Security.Claims;
using DAL.Functions;

namespace API.Controllers
{
    [Route("api/productmedia")]
    [ApiController]
    public class APIproductMedia : ControllerBase
    {
        private readonly IWebHostEnvironment env;
        public APIproductMedia(IWebHostEnvironment webHostEnvironment)
        {
            env = webHostEnvironment;
        }
        private productMediaLogic productMediaLogic = new productMediaLogic();

        [Route("getProductMedia")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]  
        public async Task<List<EproductMedia>> getProductMedia([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            List<EproductMedia> Product = new List<EproductMedia>();
            Product = await productMediaLogic.getProductMedia(_id);

            return Product;
        }

        [Route("all")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpGet]
        public async Task<List<EproductMedia>> getAllProductMedia()
        {

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            List<EproductMedia> Product = new List<EproductMedia>();
            Product = await productMediaLogic.getAllproductMedia(logeduser);

            return Product;
        }
        [Route("getproductmediabyId")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<EproductMedia> getproductMediaById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EproductMedia Product = new EproductMedia();
            Product = await productMediaLogic.getproductMediaById(_id);
            if (Product == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return Product;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addProduct([FromBody] EproductMedia Product)
        {

            bool result = false;
            try
            {
                result = await productMediaLogic.addproductMedia(Product);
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
        public async Task<Boolean> updatEproductMedia([FromBody] EproductMedia Product)
        {

            bool result = false;

            try
            {
                result = await productMediaLogic.updateproductMedia(Product);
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
        public async Task<Boolean> deleteProduct([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await productMediaLogic.deleteproductMedia(Id);

            return result;
        }
     
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removeProductMedia([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();

              
                 EproductMedia productMedia = await productMediaLogic.removeproductMedia(id);

                UtilityHelper.deleteFile(env.ContentRootPath, productMedia.fileName);
                UtilityHelper.deleteFile(env.ContentRootPath, productMedia.thumbFileName);

                if (productMedia.productMediaId > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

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
