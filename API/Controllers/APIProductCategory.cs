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
using Amazon.S3.Model;
using DAL.Functions;

namespace API.Controllers
{
    [Route("api/productcategory")]
    [ApiController]
    public class APIProductCategory : ControllerBase
    {
        private ProductCategoryLogic ProductCategoryLogic = new ProductCategoryLogic();
		private static IAmazonS3 _s3Client;

		[Route("all")]
        
        [HttpGet]
        public async Task<List<EProductCategory>> getAllProductCategory()
        {

     
            List<EProductCategory> ProductCategory = new List<EProductCategory>();
            ProductCategory = await ProductCategoryLogic.getAllProductCategory();

            return ProductCategory;
        }
		[Route("productsbyCategory")]
		[HttpPost]
		public async Task<List<EProductCategory>> getALlProductsByCategory([FromBody] JsonElement objData)
		{

			int _id = objData.GetProperty("id").GetInt16();
			List<EProductCategory> ProductCategory = new List<EProductCategory>();
			ProductCategory = await ProductCategoryLogic.getALlProductsByCategory(_id);


			return ProductCategory;
		}

		[Route("productsbyCategoryaws")]
        [HttpPost]
        public async Task<List<EProductCategory>> getALlProductsByCategoryaws([FromBody]JsonElement objData)
        {

            int _id = objData.GetProperty("id").GetInt16();
            List<EProductCategory> ProductCategory = new List<EProductCategory>();
            ProductCategory = await ProductCategoryLogic.getALlProductsByCategory(_id);



			double timeoutDuration = 12;
			AppConfiguration AppConfig = new AppConfiguration();
			var config = new AmazonS3Config
			{
				ServiceURL = AppConfig.ServiceURL,
				ForcePathStyle = true
			};
			_s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);


			foreach (EProductCategory eProductCategory in ProductCategory)
			{
				foreach (EProducts eproduct in eProductCategory.lProducts)
				{
					foreach (EproductMedia eproductMedia in eproduct.lProductMedia)
					{
						eproductMedia.fileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eproductMedia.fileName);
						eproductMedia.thumbFileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eproductMedia.thumbFileName);

					}
				}
			}


			return ProductCategory;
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

		[Route("getProductCategoryById")]
       
        [HttpPost]
        public async Task<EProductCategory> getProductCategoryById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EProductCategory ProductCategory = new EProductCategory();
            ProductCategory = await ProductCategoryLogic.getProductCategoryById(_id);
            if (ProductCategory == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return ProductCategory;
        }

        [Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addProductCategory([FromBody] EProductCategory ProductCategory)
        {

            bool result = false;
            try
            {
                result = await ProductCategoryLogic.addProductCategory(ProductCategory);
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
        public async Task<Boolean> updateProductCategory([FromBody] EProductCategory ProductCategory)
        {

            bool result = false;

            try
            {
                
                result = await ProductCategoryLogic.updateProductCategory( ProductCategory);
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
        public async Task<Boolean> deleteProductCategory([FromBody] JsonElement objData)

        {
            var Id = objData.GetProperty("id").GetInt16();

            bool result = false;
            result = await ProductCategoryLogic.deleteProductCategory(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removeProductCategory([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await ProductCategoryLogic.removeProductCategory(id);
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
