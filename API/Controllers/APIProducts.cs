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
using Microsoft.Identity.Client;
using Amazon.S3;

using Amazon.Runtime;
using Amazon.S3.Model;


namespace API.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class APIProducts : ControllerBase
    {

		private static IAmazonS3 _s3Client;

		private readonly IWebHostEnvironment env;
        public APIProducts(IWebHostEnvironment webHostEnvironment)
        {
            env = webHostEnvironment;
        }
        private ProductLogic ProductLogic = new ProductLogic();

        [Route("all")]

        [HttpGet]
        public async Task<List<EProducts>> getAllProduct()
        {

            List<EProducts> Product = new List<EProducts>();
            Product = await ProductLogic.getAllProduct();

            return Product;
        }


        [Route("getProductById")]

        [HttpPost]
        public async Task<EProducts> getProductById([FromBody] JsonElement objData)
        {
            int _id = objData.GetProperty("id").GetInt16();
            EProducts Product = new EProducts();
            Product = await ProductLogic.getProductById(_id);
            if (Product == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return Product;
        }

		[Route("getProductByIdaws")]

		[HttpPost]
		public async Task<EProducts> getProductByIdaws([FromBody] JsonElement objData)
		{
			int _id = objData.GetProperty("id").GetInt16();
			EProducts Product = new EProducts();
			Product = await ProductLogic.getProductById(_id);


			double timeoutDuration = 12;
			AppConfiguration AppConfig = new AppConfiguration();
			var config = new AmazonS3Config
			{
				ServiceURL = AppConfig.ServiceURL,
				ForcePathStyle = true
			};
			_s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

			foreach (EproductMedia eproductMedia in Product.lProductMedia)
			{
				eproductMedia.fileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eproductMedia.fileName);
				eproductMedia.thumbFileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eproductMedia.thumbFileName);

			}

			if (Product == null)
			{
				throw new DomainValidationFundException("No data");
			}
			return Product;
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

		[Route("add")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<Boolean> addProduct([FromBody] EProducts Product)
        {

            bool result = false;
            try
            {
                result = await ProductLogic.addProduct(Product);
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
        public async Task<Boolean> updateProducts([FromBody] EProducts Product)
        {

            bool result = false;

            try
            {

                result = await ProductLogic.updateProduct(Product);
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
            result = await ProductLogic.deleteProduct(Id);

            return result;
        }
        [Route("remove")]
        [Authorize(Roles = "Administrator,Manager")]
        [HttpPost]
        public async Task<Boolean> removeProduct([FromBody] JsonElement objData)
        {

            bool result = false;

            try
            {
                var id = objData.GetProperty("id").GetInt16();


                result = await ProductLogic.removeProducts(id);

                productMediaLogic productMediaLogic = new productMediaLogic();
                List<EproductMedia> lProMedia = new List<EproductMedia>();

                lProMedia =await productMediaLogic.getProductMedia(id);
                foreach (EproductMedia media in lProMedia)
                {
                   await removeProductMedia(media.productMediaId);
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

        private async Task<Boolean> removeProductMedia(int id)
        {

            bool result = false;

            try
            {
                productMediaLogic productMediaLogic = new productMediaLogic();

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

		[Route("search")]

		[HttpPost]
		public async Task<List<ESearchRes>> search([FromBody] JsonElement objData)
		{
			string keyword = objData.GetProperty("keyword").GetString();
			List<ESearchRes> Product = new List<ESearchRes>();
			Product = await ProductLogic.search(keyword);
			if (Product == null)
			{
				throw new DomainValidationFundException("No data");
			}
			return Product;
		}

        [Route("searchaws")]

        [HttpPost]
        public async Task<List<ESearchRes>> searchaws([FromBody] JsonElement objData)
        {
            string keyword = objData.GetProperty("keyword").GetString();
            List<ESearchRes> Product = new List<ESearchRes>();
            Product = await ProductLogic.search(keyword);

            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();
            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };
            _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

            foreach (ESearchRes searchRes in Product)
            {
                searchRes.fileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, searchRes.fileName);

            }



            if (Product == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return Product;
        }
    }
}
