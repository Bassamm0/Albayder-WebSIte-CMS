using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LOGIC;
using Entity;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using static DAL.DALException;
using System.Globalization;

namespace API.Controllers
{
    [Route("api/SparepartCategory")]
    [ApiController]
    public class APISpareparteCategory : ControllerBase
    {

        private SpareparteCategoryLogic _SpareparteCategoryLogic = new SpareparteCategoryLogic();

        [Route("all")]
       
        [HttpGet]
        public async Task<List<ESpareparteCategory>> getSpareparteCategory()
        {
            List<ESpareparteCategory> SpareparteCategory = new List<ESpareparteCategory>();
            SpareparteCategory = await _SpareparteCategoryLogic.getSpareparteCategory();

            return SpareparteCategory;
        }

        [Route("getSpareparteCategory")]
       
        [HttpPost]
        public async Task<ESpareparteCategory> getSingleSpareparteCategory(JsonElement objData)
        {

            int _id = objData.GetProperty("id").GetInt16();
            ESpareparteCategory SpareparteCategory = new ESpareparteCategory();
            SpareparteCategory = await _SpareparteCategoryLogic.getSpareparteCategoryById(_id);

            return SpareparteCategory;
        }


        [Route("add")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<ESpareparteCategory> addSpareparteCategory([FromBody] ESpareparteCategory SpareparteCategory)
        {

            var result = new ESpareparteCategory();

            try
            {
                result = await _SpareparteCategoryLogic.addSpareparteCategory(SpareparteCategory);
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
        public async Task<Boolean> updateSpareparteCategory([FromBody] ESpareparteCategory updatedSpareparteCategory)

        {

            bool result = false;

            try
            {
                if (updatedSpareparteCategory != null)
                {
                    result = await _SpareparteCategoryLogic.updateSpareparteCategory(updatedSpareparteCategory);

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
        public async Task<Boolean> removeSpareparteCategory([FromBody] JsonElement objData)
        {

            bool result = false;
            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await _SpareparteCategoryLogic.removeSpareparteCategory(id);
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
