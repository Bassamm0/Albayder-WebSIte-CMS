using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LOGIC;
using Entity;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using static DAL.DALException;
using System.Globalization;
using System.Security.Claims;
using Amazon.S3;
using Amazon.Runtime;
using Amazon.S3.Model;
using System.Text;

namespace API.Controllers
{
    [Route("api/productSubcategory")]
    [ApiController]
    public class APIProductSubcategory : ControllerBase
    {
        private ProductSubcategoryLogic ProductSubcategoryLogic = new ProductSubcategoryLogic();
		private static IAmazonS3 _s3Client;

		[Route("all")]
        [HttpGet]
        public async Task<List<EProductSubcategory>> getAllProductSubcategory()
        {

            
            List<EProductSubcategory> ProductSubcategory = new List<EProductSubcategory>();
            ProductSubcategory = await ProductSubcategoryLogic.getAllProductSubcategory();

            return ProductSubcategory;
        }
        [Route("getProductBySubcategory")]
        [HttpPost]
        public async Task<List<EProductSubcategory>> getProductBySubcategory([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            List<EProductSubcategory> ProductSubcategory = new List<EProductSubcategory>();
            ProductSubcategory = await ProductSubcategoryLogic.getProductBySubcategory(_id);

            return ProductSubcategory;
        }
		[Route("getProductBySubcategoryaws")]
		[HttpPost]
		public async Task<List<EProductSubcategory>> getProductBySubcategoryaws([FromBody] JsonElement objData)
		{
			int _id = objData.GetProperty("id").GetInt16();
			List<EProductSubcategory> ProductSubcategory = new List<EProductSubcategory>();
			ProductSubcategory = await ProductSubcategoryLogic.getProductBySubcategory(_id);


			double timeoutDuration = 12;
			AppConfiguration AppConfig = new AppConfiguration();
			var config = new AmazonS3Config
			{
				ServiceURL = AppConfig.ServiceURL,
				ForcePathStyle = true
			};
			_s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);


            foreach(EProductSubcategory eProductSubcategory in ProductSubcategory)
            {
                foreach(EProducts eproduct in eProductSubcategory.lProducts)
                {
                    foreach(EproductMedia eproductMedia in eproduct.lProductMedia)
                    {
						eproductMedia.fileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eproductMedia.fileName);
						eproductMedia.thumbFileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eproductMedia.thumbFileName);

					}
				}
            }

			return ProductSubcategory;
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

		[Route("getactivesubcategory")]
        [HttpPost]
        public async Task<List<EProductSubcategory>> getActiveSubcategory([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            List<EProductSubcategory> ProductSubcategory = new List<EProductSubcategory>();
            ProductSubcategory = await ProductSubcategoryLogic.getActiveSubcategory(_id);

            return ProductSubcategory;
        }


        [Route("subcategoryproducts")]

        [HttpPost]
        public async Task<List<EProductSubcategory>> getProductForSubcategory([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            List<EProductSubcategory> ProductSubcategory = new List<EProductSubcategory>();
            ProductSubcategory = await ProductSubcategoryLogic.getProductForSubcategory(_id);
            if (ProductSubcategory == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return ProductSubcategory;
        }
        [Route("getCategoryProductSubcategory")]

        [HttpPost]
        public async Task<List<EProductSubcategory>> getAllCategoryProductSubcategory([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            List<EProductSubcategory> ProductSubcategory = new List<EProductSubcategory>();
            ProductSubcategory = await ProductSubcategoryLogic.getAllCategoryProductSubcategory(_id);
            if (ProductSubcategory == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return ProductSubcategory;
        }

        [Route("getProductSubcategoryById")]

        [HttpPost]
        public async Task<EProductSubcategory> getProductSubcategoryById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EProductSubcategory ProductSubcategory = new EProductSubcategory();
            ProductSubcategory = await ProductSubcategoryLogic.getProductSubcategoryById(_id);
            if (ProductSubcategory == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return ProductSubcategory;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addProductSubcategory([FromBody] EProductSubcategory ProductSubcategory)
        {

            bool result = false;
            try
            {
                result = await ProductSubcategoryLogic.addProductSubcategory(ProductSubcategory);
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
        public async Task<Boolean> updateProductSubcategory([FromBody] EProductSubcategory ProductSubcategory)
        {

            bool result = false;

            try
            {

                result = await ProductSubcategoryLogic.updateProductSubcategory(ProductSubcategory);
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
        public async Task<Boolean> deleteProductSubcategory([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await ProductSubcategoryLogic.deleteProductSubcategory(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removeProductSubcategory([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await ProductSubcategoryLogic.removeProductSubcategory(id);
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