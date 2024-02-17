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
	[Route("api/news")]
	[ApiController]
	public class APINews : ControllerBase
	{


		private NewsLogic NewsLogic = new NewsLogic();

		[Route("all")]

		[HttpGet]
		public async Task<List<ENews>> getAllNews()
		{


			List<ENews> News = new List<ENews>();
			News = await NewsLogic.getAllNews();

			return News;
		}




		[Route("getallnews")]

		[HttpPost]
		public async Task<IActionResult> getSpareparts([FromBody] JsonElement objData)
		{

			List<ENews> news = new List<ENews>();



			news = await NewsLogic.getAllNews();

			var draw = objData.GetProperty("draw").GetInt16();
			var start = objData.GetProperty("start").GetInt16();
			var length = objData.GetProperty("length").GetInt16();


			var searchValue = objData.GetProperty("search").GetString();

			int pageSize = length != null ? Convert.ToInt32(length) : 0;
			int skip = start != null ? Convert.ToInt32(start) : 0;
			int recordsTotal = 0;

			var result = from s in news select s; ;




			if (!string.IsNullOrEmpty(searchValue))
			{
				result = result.Where(m => m.newsId.ToString().Contains(searchValue.ToLower())
											|| m.title.ToLower().Contains(searchValue.ToLower())
											|| m.brief.ToLower().Contains(searchValue.ToLower())
											|| m.details.ToLower().Contains(searchValue.ToLower()));
			}


			recordsTotal = result.Count();
			var data = result.Skip(skip).Take(pageSize).ToList();
			var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data };



			return Ok(jsonData);
		}



		[Route("getNewsById")]

		[HttpPost]
		public async Task<ENews> getNewsById([FromBody] JsonElement objData)
		{
			int _id = objData.GetProperty("id").GetInt16();
			ENews News = new ENews();
			News = await NewsLogic.getNewsById(_id);
			if (News == null)
			{
				throw new DomainValidationFundException("No data");
			}
			return News;
		}
        [Route("getTopNews")]

        [HttpGet]
        public async Task<ENews> getTopNews()
        {
           
            ENews News = new ENews();
            News = await NewsLogic.getTopNews();
            if (News == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return News;
        }


		[Route("getTopThreeNews")]

		[HttpGet]
		public async Task<List<ENews>> getTopThreeNews()
		{


			List<ENews> News = new List<ENews>();
			News = await NewsLogic.getTopThreeNews();

			return News;
		}
		[Route("add")]
		[Authorize(Roles = "Administrator,CMSAdmin")]
		[HttpPost]
		public async Task<Boolean> addNews([FromBody] ENews News)
		{

			bool result = false;
			try
			{
				result = await NewsLogic.addNews(News);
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
		public async Task<Boolean> updateNews([FromBody] ENews News)
		{

			bool result = false;

			try
			{

				result = await NewsLogic.updateNews(News);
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
		public async Task<Boolean> deleteNews([FromBody] JsonElement objData)

		{
			var Id = objData.GetProperty("id").GetInt16();

			bool result = false;
			result = await NewsLogic.deleteNews(Id);

			return result;
		}
		[Route("remove")]
		[Authorize(Roles = "Administrator,Manager")]
		[HttpPost]
		public async Task<Boolean> removeNews([FromBody] JsonElement objData)
		{

			bool result = false;

			try
			{
				var id = objData.GetProperty("id").GetInt16();


				result = await NewsLogic.removeNews(id);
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
