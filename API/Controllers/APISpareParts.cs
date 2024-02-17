using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LOGIC;
using Entity;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using static DAL.DALException;
using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using Amazon.S3;
using Amazon.S3.Model;

namespace API.Controllers
{
    [Route("api/spareparts")]
    [ApiController]
    public class APISpareParts : ControllerBase
    {
		private static IAmazonS3 _s3Client;
		private SparePartsLogic SparePartLogic = new SparePartsLogic();

        [Route("all")]

        [HttpGet]
        public async Task<List<ESpareParts>> getAllSparePart()
        {

            List<ESpareParts> SparePart = new List<ESpareParts>();
            SparePart = await SparePartLogic.getAllSpareParts();

            return SparePart;
        }

		[Route("getsparepartbycategory")]

		[HttpPost]
		public async Task<List<ESpareParts>> getsparepartbycategory([FromBody] JsonElement objData)
		{
			int _id = objData.GetProperty("id").GetInt16();

			List<ESpareParts> SparePart = new List<ESpareParts>();
			SparePart = await SparePartLogic.getsparepartbycategory(_id);
			

			return SparePart;
		}

		[Route("getsparepartbycategoryaws")]

		[HttpPost]
		public async Task<List<ESpareParts>> getsparepartbycategoryaws([FromBody]JsonElement objData)
		{
            int _id = objData.GetProperty("id").GetInt16();
			
			List<ESpareParts> SparePart = new List<ESpareParts>();
			SparePart = await SparePartLogic.getsparepartbycategory(_id);
			double timeoutDuration = 12;
			AppConfiguration AppConfig = new AppConfiguration();
			var config = new AmazonS3Config
			{
				ServiceURL = AppConfig.ServiceURL,
				ForcePathStyle = true
			};
			_s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);
            foreach (ESpareParts eSpare in SparePart)
            {
                foreach (EsparepartMedia esparepartMedia in eSpare.lSpareMedia)
                {
					esparepartMedia.fileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, esparepartMedia.fileName);
					esparepartMedia.thumbFileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, esparepartMedia.thumbFileName);

                }
            }


			return SparePart;
		}

		private async Task<string> GeneratePreSignedURL(IAmazonS3 client,
		string bucketName, double duration, string objectKey)
		{
			string urlString = "";
			try
			{
				GetPreSignedUrlRequest request1 = new GetPreSignedUrlRequest
				{
					BucketName = bucketName,
					Key = objectKey,
					Expires = DateTime.UtcNow.AddHours(duration)
				};
				urlString = client.GetPreSignedURL(request1);
			}
			catch (AmazonS3Exception e)
			{
				Console.WriteLine("Error encountered on server. Message:'{0}' when writing an object", e.Message);
			}
			catch (Exception e)
			{
				Console.WriteLine("Unknown encountered on server. Message:'{0}' when writing an object", e.Message);
			}
			return urlString;
		}


		[Route("getsparepartbycategorypage")]
		
		[HttpPost]
		public async Task<IActionResult> getSpareparts([FromBody] JsonElement objData)
		{
	
			List<ESpareParts> SparePart = new List<ESpareParts>();

			var _id = objData.GetProperty("id").GetInt16(); ;
			SparePart = await SparePartLogic.getsparepartbycategory(_id);

			var draw = objData.GetProperty("draw").GetInt16();  
			var start = objData.GetProperty("start").GetInt16();
            var length = objData.GetProperty("length").GetInt16();

            var searchValue = objData.GetProperty("search").GetString();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
			int skip = start != null ? Convert.ToInt32(start) : 0;
			int recordsTotal = 0;

			var result = from s in SparePart select s; ;

			

			
			if (!string.IsNullOrEmpty(searchValue))
			{
				result = result.Where(m => m.sparepartId.ToString().Contains(searchValue.ToLower())
											|| m.sparepartCode.ToLower().Contains(searchValue.ToLower())
											|| m.brief.ToLower().Contains(searchValue.ToLower())
                                            || m.sparepartName.ToLower().Contains(searchValue.ToLower())
											|| m.supplierName.ToLower().Contains(searchValue.ToLower())
											|| m.sparepartDescription.ToLower().Contains(searchValue.ToLower())
											|| m.SpareparteCategoryName.ToLower().Contains(searchValue.ToLower()));
			}


			recordsTotal = result.Count();
			var data = result.Skip(skip).Take(pageSize).ToList();
			var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data };

			return Ok(jsonData);
		}
		[Route("getsparepartbycategorypageaws")]

		[HttpPost]
		public async Task<IActionResult> getSparepartsaws([FromBody] JsonElement objData)
		{

			List<ESpareParts> SparePart = new List<ESpareParts>();

			var _id = objData.GetProperty("id").GetInt16(); ;
			SparePart = await SparePartLogic.getsparepartbycategory(_id);
			double timeoutDuration = 12;
			AppConfiguration AppConfig = new AppConfiguration();
			var config = new AmazonS3Config
			{
				ServiceURL = AppConfig.ServiceURL,
				ForcePathStyle = true
			};
			_s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);
			foreach (ESpareParts eSpare in SparePart)
			{
				foreach (EsparepartMedia esparepartMedia in eSpare.lSpareMedia)
				{
					esparepartMedia.fileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, esparepartMedia.fileName);
					esparepartMedia.thumbFileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, esparepartMedia.thumbFileName);

				}
			}

			var draw = objData.GetProperty("draw").GetInt16();
			var start = objData.GetProperty("start").GetInt16();
			var length = objData.GetProperty("length").GetInt16();


			var searchValue = objData.GetProperty("search").GetString();

			int pageSize = length != null ? Convert.ToInt32(length) : 0;
			int skip = start != null ? Convert.ToInt32(start) : 0;
			int recordsTotal = 0;

			var result = from s in SparePart select s; ;




			if (!string.IsNullOrEmpty(searchValue))
			{
				result = result.Where(m => m.sparepartId.ToString().Contains(searchValue.ToLower())
											|| m.sparepartCode.ToLower().Contains(searchValue.ToLower())
											|| m.brief.ToLower().Contains(searchValue.ToLower())
                                            || m.sparepartName.ToLower().Contains(searchValue.ToLower())
											|| m.supplierName.ToLower().Contains(searchValue.ToLower())
											|| m.sparepartDescription.ToLower().Contains(searchValue.ToLower())
											|| m.SpareparteCategoryName.ToLower().Contains(searchValue.ToLower()));
			}


			recordsTotal = result.Count();
			var data = result.Skip(skip).Take(pageSize).ToList();
			var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data };



			return Ok(jsonData);
		}








		[Route("getSparePartById")]

        [HttpPost]
        public async Task<ESpareParts> getSparePartById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            ESpareParts SparePart = new ESpareParts();
            SparePart = await SparePartLogic.getSparePartsById(_id);
            if (SparePart == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return SparePart;
        }

		[Route("getSparePartByIdaws")]

		[HttpPost]
		public async Task<ESpareParts> getSparePartByIdaws([FromBody] JsonElement objData)
		{
			int _id = objData.GetProperty("id").GetInt16();
			ESpareParts SparePart = new ESpareParts();
			SparePart = await SparePartLogic.getSparePartsById(_id);


			double timeoutDuration = 12;
			AppConfiguration AppConfig = new AppConfiguration();
			var config = new AmazonS3Config
			{
				ServiceURL = AppConfig.ServiceURL,
				ForcePathStyle = true
			};
			_s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

			foreach (EsparepartMedia eSpareParts in SparePart.lSpareMedia)
			{
				eSpareParts.fileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eSpareParts.fileName);
				eSpareParts.thumbFileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eSpareParts.thumbFileName);

			}


			if (SparePart == null)
			{
				throw new DomainValidationFundException("No data");
			}


			return SparePart;
		}


		[Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addSparePart([FromBody] ESpareParts SparePart)
        {

            bool result = false;
            try
            {
                result = await SparePartLogic.addSpareParts(SparePart);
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
        public async Task<Boolean> updatESpareParts([FromBody] ESpareParts SparePart)
        {

            bool result = false;

            try
            {

                result = await SparePartLogic.updateSpareParts(SparePart);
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
        public async Task<Boolean> deleteSparePart([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await SparePartLogic.deleteSpareParts(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removESparePart([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await SparePartLogic.removeSpareParts(id);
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
