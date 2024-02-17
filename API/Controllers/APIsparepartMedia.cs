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
    [Route("api/sparepartmedia")]
    [ApiController]
    public class APIsparepartMedia : ControllerBase
    {
        private sparepartMediaLogic sparepartMediaLogic = new sparepartMediaLogic();



        private readonly IWebHostEnvironment env;
        public APIsparepartMedia(IWebHostEnvironment webHostEnvironment)
        {
            env = webHostEnvironment;
        }

        [Route("getSparePartMedia")]

        [HttpPost]
        public async Task<List<EsparepartMedia>> getSparePartMedia([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            List<EsparepartMedia> sparepart = new List<EsparepartMedia>();

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
           
            sparepart = await sparepartMediaLogic.getSparePartMedia(_id);

            return sparepart;
        }

        [Route("all")]

        [HttpGet]
        public async Task<List<EsparepartMedia>> getAllsparepart()
        {

            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);
            List<EsparepartMedia> sparepart = new List<EsparepartMedia>();
            sparepart = await sparepartMediaLogic.getAllsparepartMedia(logeduser);

            return sparepart;
        }


        [Route("getsparepartmediabyId")]

        [HttpPost]
        public async Task<EsparepartMedia> getsparepartMediaById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EsparepartMedia sparepart = new EsparepartMedia();
            sparepart = await sparepartMediaLogic.getsparepartMediaById(_id);
            if (sparepart == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return sparepart;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addsparepart([FromBody] EsparepartMedia sparepart)
        {

            bool result = false;
            try
            {
                result = await sparepartMediaLogic.addsparepartMedia(sparepart);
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
        public async Task<Boolean> updatEsparepartMedia([FromBody] EsparepartMedia sparepart)
        {

            bool result = false;

            try
            {

                result = await sparepartMediaLogic.updatesparepartMedia(sparepart);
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
        public async Task<Boolean> deletesparepart([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await sparepartMediaLogic.deletesparepartMedia(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removEsparepart([FromBody] JsonElement objData)
        {

            bool result = false;


            EsparepartMedia spareMedia = new EsparepartMedia();

            try
            {
                var id = objData.GetProperty("id").GetInt16();



                spareMedia = await sparepartMediaLogic.removesparepartMedia(id);
                UtilityHelper.deleteFile(env.ContentRootPath, spareMedia.fileName);
                UtilityHelper.deleteFile(env.ContentRootPath, spareMedia.thumbFileName);
                if (spareMedia.sparepartId > 0)
                {
                    result =true;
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
