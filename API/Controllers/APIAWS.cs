using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using System.Globalization;
using System.Security.Claims;
using Amazon.S3;
using Amazon.Runtime;
using Amazon.S3.Model;
using System.Text;
using Amazon;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Security.AccessControl;
using Amazon.Runtime.Internal.Endpoints.StandardLibrary;
using LOGIC;
using Entity;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Web;
using Org.BouncyCastle.Crypto.Tls;
using static Org.BouncyCastle.Math.EC.ECCurve;
using System.Net;
using DAL.Functions;
using static DAL.DALException;

namespace API.Controllers
{
    [Route("api/AWS")]
    [ApiController]
    public class APIAWS : ControllerBase
    {
        UploadFileLogic _uploadFileLogic = new UploadFileLogic();
        private ServiceDetialsLogic serviceDetailsLogic = new ServiceDetialsLogic();
        private qrcodeLogic qrcodeLogic=new qrcodeLogic();

        private readonly IWebHostEnvironment env;
        public APIAWS(IWebHostEnvironment webHostEnvironment)
        {
            env = webHostEnvironment;
        }
        private static IAmazonS3 _s3Client;

        [Route("getawsfiles")]
        [HttpGet]
        public async Task<List<string>> ListBucketContentsAsync()
        {
            List<string> lObjects = new List<string>();
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };
            
            // this will allow you to call whatever profile you have
           // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);
            _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

            try
            {
                var request = new ListObjectsV2Request
                {
                    BucketName = AppConfig.BucketName,
                    MaxKeys = 5,
                };

                Console.WriteLine("--------------------------------------");
                Console.WriteLine($"Listing the contents of {AppConfig.BucketName}:");
                Console.WriteLine("--------------------------------------");

                ListObjectsV2Response response;

                do
                {
                    response = await _s3Client.ListObjectsV2Async(request);

                    response.S3Objects
                        .ForEach(obj =>
                        //Console.WriteLine($"{obj.Key,-35}{obj.LastModified.ToShortDateString(),10}{obj.Size,10}")
                        lObjects.Add(obj.Key)
                        );

                    // If the response is truncated, set the request ContinuationToken
                    // from the NextContinuationToken property of the response.
                    request.ContinuationToken = response.NextContinuationToken;
                }
                while (response.IsTruncated);

                return lObjects;
            }
            catch (AmazonS3Exception ex)
            {
                Console.WriteLine($"Error encountered on server. Message:'{ex.Message}' getting list of objects.");

                throw (ex);
            }
        }

        //******************************************************  upload files
        [Route("uploadobjects")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<IActionResult> UploadFiles([FromForm] List<IFormFile> files)
        {
            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };

            // this will allow you to call whatever profile you have
           // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);

           List<string> fileNames = new List<string>();
           
            try
            {
                if (files is null || files.Count <= 0)
                    throw new("file is required to upload");

                foreach (var file in files)
                {
                    if (file is null || file.Length <= 0)
                        throw new("file is required to upload");
                    _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

                    string ObjectName = file.FileName;
                    await UploadObjectFromFileAsync(_s3Client, AppConfig.BucketName, file);

                  string fileNewName= await copyObject(ObjectName, AppConfig.BucketName, AppConfig.BucketName);
                   


                   var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileNewName);
                   fileNames.Add(url);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Ok(fileNames);
        }


        [Route("uploadserviceimages")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<IActionResult> UploadServiceImages([FromForm] List<IFormFile> files, [FromForm] int serviceDetailsId, [FromForm] int pictureTypeId)
        {
            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };


            // this will allow you to call whatever profile you have
           // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);
            List<fileNameAndUrl> fileNames = new List<fileNameAndUrl>();
            fileNameAndUrl ofileNames =new  fileNameAndUrl();

            string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");

            try
            {
                if (files is null || files.Count <= 0)
                    throw new("file is required to upload");

                foreach (var file in files)
                {
                    ofileNames = new fileNameAndUrl();

                    string fileName = UtilityHelper.changeFilename(file.FileName);
                    
                    if (file is null || file.Length <= 0)
                        throw new("file is required to upload");
                    _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

                    if (Path.GetExtension(file.Name).ToLower() != ".pdf")
                    {

                        string filePath = Path.Combine(directoryPath, fileName);
                        string StoreImage = UtilityHelper.comperssImage2(file, filePath);
                        await UploadFileAsync(_s3Client, AppConfig.BucketName, fileName, StoreImage);
             
                        //UtilityHelper.deleteFile(env.ContentRootPath, fileName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        ofileNames.URL = url;
                        ofileNames.fileName= fileName;
                        fileNames.Add(ofileNames);

                    }
                    else
                    {

                        string ObjectName = file.FileName;
                        await UploadObjectFromFileAsync(_s3Client, AppConfig.BucketName, file);
                         fileName = await copyObject(ObjectName, AppConfig.BucketName, AppConfig.BucketName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        ofileNames.URL = url;
                        ofileNames.fileName = fileName;
                        fileNames.Add(ofileNames);

                    }

                    var result = await _uploadFileLogic.UploadServiceImages(fileName, serviceDetailsId, pictureTypeId);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Ok(fileNames);
        }



        [Route("uploadserviceimagescorrective")]
          [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<IActionResult> UploadServiceImagesCorrective(List<IFormFile> files, [FromForm] int correctiveServiceDetailsId, [FromForm] int pictureTypeId)
        {
            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };


            // this will allow you to call whatever profile you have
            // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);
            List<fileNameAndUrl> fileNames = new List<fileNameAndUrl>();
            fileNameAndUrl ofileNames = new fileNameAndUrl();

            string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");

            try
            {
                if (files is null || files.Count <= 0)
                    throw new("file is required to upload");

                foreach (var file in files)
                {
                    ofileNames = new fileNameAndUrl();
                    string fileName = UtilityHelper.changeFilename(file.FileName);

                    if (file is null || file.Length <= 0)
                        throw new("file is required to upload");
                    _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

                    if (Path.GetExtension(file.Name).ToLower() != ".pdf")
                    {

                        string filePath = Path.Combine(directoryPath, fileName);
                        string StoreImage = UtilityHelper.comperssImage2(file, filePath);
                        await UploadFileAsync(_s3Client, AppConfig.BucketName, fileName, StoreImage);
                       
                       // UtilityHelper.deleteFile(env.ContentRootPath, fileName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        ofileNames.URL = url;
                        ofileNames.fileName = fileName;
                        fileNames.Add(ofileNames);

                    }
                    else
                    {
                        string ObjectName = file.FileName;
                        await UploadObjectFromFileAsync(_s3Client, AppConfig.BucketName, file);
						fileName = await copyObject(ObjectName, AppConfig.BucketName, AppConfig.BucketName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        ofileNames.URL = url;
                        ofileNames.fileName = fileName;
                        fileNames.Add(ofileNames);

                    }

                    var result = await _uploadFileLogic.UploadServiceImagesCorrective(fileName, correctiveServiceDetailsId, pictureTypeId);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Ok(fileNames);
        }



        //*************************************************** ticket

        [Route("uploadticketimages")]
        [Authorize()]
        [HttpPost]
        public async Task<List<fileNameAndUrl>> UploadTicketImages(List<IFormFile> files, [FromForm] int ticketId)
        {
            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };

            string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
            string[] videoExtensions = { ".mp4", ".avi", ".mkv", ".mov" };
            string[] otherExtensions = { ".pdf" };


            List<fileNameAndUrl> fileNames = new List<fileNameAndUrl>();
            fileNameAndUrl ofileNames = new fileNameAndUrl();

            string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");

            try
            {
                if (files is null || files.Count <= 0)
                    throw new("file is required to upload");

                foreach (var file in files)
                {


                    string strExtn = Path.GetExtension(file.FileName);
                    if (!imageExtensions.Contains(strExtn.ToLower()) && !videoExtensions.Contains(strExtn.ToLower())&&!otherExtensions.Contains(strExtn.ToLower()))
                    {
                        // Not an image or video, handle accordingly (e.g., return an error)
                        throw new DomainValidationFundException("File type not supported.");

                    }

                    ofileNames = new fileNameAndUrl();

                    string fileName = UtilityHelper.changeFilename(file.FileName);

                    if (file is null || file.Length <= 0)
                        throw new("file is required to upload");
                    _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

                    if (imageExtensions.Contains(strExtn.ToLower()))
                    {

                        string filePath = Path.Combine(directoryPath, fileName);
                        string StoreImage = UtilityHelper.comperssImage2(file, filePath);
                        await UploadFileAsync(_s3Client, AppConfig.BucketName, fileName, StoreImage);

                        //UtilityHelper.deleteFile(env.ContentRootPath, fileName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        ofileNames.URL = url;
                        ofileNames.fileName = fileName;
                        fileNames.Add(ofileNames);

                    }
                    else
                    {


                        string ObjectName = file.FileName;

                        await UploadObjectFromFileAsync(_s3Client, AppConfig.BucketName, file);
                        fileName = await copyObject(ObjectName, AppConfig.BucketName, AppConfig.BucketName);
                        
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        ofileNames.URL = url;
                        ofileNames.fileName = fileName;
                        fileNames.Add(ofileNames);

                    }

                    var result = await _uploadFileLogic.UploadTicketImages(fileName, ticketId);


                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return fileNames;
        }


        //*************************************************** ticket

        [Route("uploadimage")]
        [Authorize()]
        [HttpPost]
        public async Task<fileNameAndUrl> Uploadimage(List<IFormFile> files)
        {
            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };


            // this will allow you to call whatever profile you have
            // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);
            fileNameAndUrl ofileNames = new fileNameAndUrl();

            string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");

            try
            {
                if (files[0] is null )
                    throw new("file is required to upload");

                    ofileNames = new fileNameAndUrl();

                    string fileName = UtilityHelper.changeFilename(files[0].FileName);

                    if (files is null )
                        throw new("file is required to upload");
                    _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

                    if (Path.GetExtension(files[0].Name).ToLower() != ".pdf")
                    {

                        string filePath = Path.Combine(directoryPath, fileName);
                        string StoreImage = UtilityHelper.comperssImage2(files[0], filePath);
                        await UploadFileAsync(_s3Client, AppConfig.BucketName, fileName, StoreImage);

                        //UtilityHelper.deleteFile(env.ContentRootPath, fileName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        ofileNames.URL = url;
                        ofileNames.fileName = fileName;
                       

                    }
                    else
                    {

                        string ObjectName = files[0].FileName;
                        await UploadObjectFromFileAsync(_s3Client, AppConfig.BucketName, files[0]);
                        fileName = await copyObject(ObjectName, AppConfig.BucketName, AppConfig.BucketName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        ofileNames.URL = url;
                        ofileNames.fileName = fileName;
                      

                    }

                  

                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return ofileNames;
        }

        [Route("uploadticketLogimages")]
        [Authorize]
        [HttpPost]
        public async Task<List<fileNameAndUrl>> UploadTicketLogImages(List<IFormFile> files, [FromForm] int ticketLogId)
        {
            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };

            string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
            string[] videoExtensions = { ".mp4", ".avi", ".mkv", ".mov" };
            string[] otherExtensions = { ".pdf" };


            List<fileNameAndUrl> fileNames = new List<fileNameAndUrl>();
            fileNameAndUrl ofileNames = new fileNameAndUrl();

            string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");

            try
            {
                if (files is null || files.Count <= 0)
                    throw new("file is required to upload");

                foreach (var file in files)
                {


                    string strExtn = Path.GetExtension(file.FileName);
                    if (!imageExtensions.Contains(strExtn.ToLower()) && !videoExtensions.Contains(strExtn.ToLower()) && !otherExtensions.Contains(strExtn.ToLower()))
                    {
                        // Not an image or video, handle accordingly (e.g., return an error)
                        throw new DomainValidationFundException("File type not supported.");

                    }


                    ofileNames = new fileNameAndUrl();

                    string fileName = UtilityHelper.changeFilename(file.FileName);

                    if (file is null || file.Length <= 0)
                        throw new("file is required to upload");
                    _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

                    if (imageExtensions.Contains(strExtn.ToLower()))
                    {




                        string filePath = Path.Combine(directoryPath, fileName);
                        string StoreImage = UtilityHelper.comperssImage2(file, filePath);
                        await UploadFileAsync(_s3Client, AppConfig.BucketName, fileName, StoreImage);

                        //UtilityHelper.deleteFile(env.ContentRootPath, fileName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        ofileNames.URL = url;
                        ofileNames.fileName = fileName;
                        fileNames.Add(ofileNames);

                    }
                    else
                    {

                        string ObjectName = file.FileName;
                        await UploadObjectFromFileAsync(_s3Client, AppConfig.BucketName, file);
                        fileName = await copyObject(ObjectName, AppConfig.BucketName, AppConfig.BucketName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        ofileNames.URL = url;
                        ofileNames.fileName = fileName;
                        fileNames.Add(ofileNames);

                    }

                    var result = await _uploadFileLogic.UploadTicketLogImages(fileName, ticketLogId);


                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return fileNames;
        }


        private ticketLogic ticketLogic = new ticketLogic();

        [Route("ticketdetails")]
        [Authorize]
        [HttpPost]
        public async Task<EticketViewsDetails> getticketById([FromBody] JsonElement objData)
        {

            int ticketId = objData.GetProperty("ticketId").GetInt16();
            EticketViewsDetails ticket = new EticketViewsDetails();
            ticket = await ticketLogic.getticketById(ticketId);
            if (ticket == null)
            {
                throw new DomainValidationFundException("No data");
            }
            try
            {


                double timeoutDuration = 12;
                AppConfiguration AppConfig = new AppConfiguration();

                var config = new AmazonS3Config
                {
                    ServiceURL = AppConfig.ServiceURL,
                    ForcePathStyle = true
                };

                // // this will allow you to call whatever profile you have
                // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);
                //// _s3Client = new AmazonS3Client(credentials, config);
                _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);


                

                foreach (EticketFiles picture in ticket.lticketfile)
                    {
                    picture.url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, picture.fileName);
                    }


                foreach (EticketLog ticketlogs in ticket.lticketLog)
                {
                    foreach (EticketLogFiles ticketlogfiless in ticketlogs.lticketLogFiles)
                    {

                        ticketlogfiless.url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, ticketlogfiless.fileName);

                    }

                }

                //EticketLogFiles

            }
            catch (Exception ex)
            {
                string applicationPath = env.ContentRootPath;
                UtilityHelper.openLogTextFile(applicationPath, ex.Message);

            }


            return ticket;
        }


        ////******************************************************  single upload file
        [Route("uploadobject")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<IActionResult> UploadFile([FromForm] IFormFile file)
        {
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config { ServiceURL = AppConfig.ServiceURL };

            // this will allow you to call whatever profile you have
           // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);

            try
            {

                if (file is null || file.Length <= 0)
                    throw new("file is required to upload");
                _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);


                // string ObjectName = UtilityHelper.changeFilename(file.FileName);
                await UploadObjectFromFileAsync(_s3Client, AppConfig.BucketName, file);
                string ObjectName = file.FileName;
                await copyObject(ObjectName, AppConfig.BucketName, AppConfig.BucketName);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Ok(file);
        }

        private static async Task UploadObjectFromFileAsync(
       IAmazonS3 client,
       string bucketName,
       IFormFile file)
        {
            try

            {
                using (var newMemoryStream = new MemoryStream())
                {
                    file.CopyTo(newMemoryStream);

                    var putRequest = new PutObjectRequest
                    {
                        InputStream = newMemoryStream,
                        BucketName = bucketName,
                        Key = file.FileName,
                        ContentType = file.ContentType,
                    };


                    putRequest.Metadata.Add("x-amz-meta-title", "someTitle");
                    await client.PutObjectAsync(putRequest);
                }
            }
            catch (AmazonS3Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }

        //************************************************* upload end
        //************************************************* genrat presign URL 
        [Route("getobjecturl")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<string> getobjecturl([FromBody] JsonElement objData)
        {

            var file = objData.GetProperty("file").GetString();
            string url = "";
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };


            // this will allow you to call whatever profile you have
           // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);

            double timeoutDuration = 12;
            try
            {
                // create s3 connection with credential files and config.
                _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);


                url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, file);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return url;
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
        //************************************************* download 

        [Route("downloadobject")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<response> downloadFile([FromBody] JsonElement objData)

        {

            var file = objData.GetProperty("file").GetString();
            response res = new response();

            Stream returnBody = null;
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config { ServiceURL = AppConfig.ServiceURL };

            // this will allow you to call whatever profile you have
           // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);


            try
            {


                // create s3 connection with credential files and config.
                _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);


                return res = await ReadObjectDataAsync(file);


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return res;

        }


        static async Task<response> ReadObjectDataAsync(string keyName)
        {
            string responseBody = "";
            response res = new response();

            AppConfiguration AppConfig = new AppConfiguration();
            try
            {
                GetObjectRequest request = new GetObjectRequest
                {
                    BucketName = AppConfig.BucketName,
                    Key = keyName
                };
                using (GetObjectResponse response = await _s3Client.GetObjectAsync(request))
                using (Stream responseStream = response.ResponseStream)
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    string title = response.Metadata["x-amz-meta-title"]; // Assume you have "title" as medata added to the object.
                    string contentType = response.Headers["Content-Type"];
                    Console.WriteLine("Object metadata, Title: {0}", title);
                    Console.WriteLine("Content type: {0}", contentType);


                    responseBody = reader.ReadToEnd(); // Now you process the response body.
                    byte[] bytes = Encoding.UTF8.GetBytes(responseBody);

                    res.responseStream = responseStream;
                    res.headers = contentType;
                    res.responseBody = bytes;



                    return res;
                }
            }

            catch (AmazonS3Exception e)
            {
                // If bucket or object does not exist
                Console.WriteLine("Error encountered ***. Message:'{0}' when reading object", e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Unknown encountered on server. Message:'{0}' when reading object", e.Message);
            }
            return res;
        }

        //********************************************************** delet object


        [Route("deleteimage")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<IActionResult> deleteimage([FromBody] JsonElement objData)
        {

            var file = objData.GetProperty("image").GetString();


            try
            {
                var result = await serviceDetailsLogic.deleteImage(file);
                DeleteObjectNonVersionedBucketAsync(file).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Ok(file);

        }

        [Route("deleteobject")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<IActionResult> deletobject([FromBody] JsonElement objData)
        {

            var file = objData.GetProperty("file").GetString();
                

            try
            {
            
                DeleteObjectNonVersionedBucketAsync(file).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Ok(file);

        }

        private async Task DeleteObjectNonVersionedBucketAsync(string key)
        {

            AppConfiguration AppConfig = new AppConfiguration();
            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };



           // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);


            _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

            // _s3Client = new AmazonS3Client(bucketRegion);

            try
            {
                var deleteObjectRequest = new DeleteObjectRequest
                {
                    BucketName = AppConfig.BucketName,
                    Key = key
                };

                Console.WriteLine("Deleting an object");
                await _s3Client.DeleteObjectAsync(deleteObjectRequest);
            }
            catch (AmazonS3Exception e)
            {
                Console.WriteLine("Error encountered on server. Message:'{0}' when deleting an object", e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Unknown encountered on server. Message:'{0}' when deleting an object", e.Message);
            }
        }

        private  async Task<string> copyObject(string key, string sourceBucketName, string destinationBucketName)
        {

            AppConfiguration AppConfig = new AppConfiguration();
            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };



            //var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);



            _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

            string filename = Path.GetFileNameWithoutExtension(key);
            
            string strExtn = Path.GetExtension(key);

            string newKey = UtilityHelper.changeFilename(filename + strExtn);
            var copyObjectRequest = new CopyObjectRequest
            {
                SourceBucket = sourceBucketName,
                SourceKey = key,
                DestinationBucket = destinationBucketName,
                DestinationKey = newKey
            };
            var copyObjectResponse = await _s3Client.CopyObjectAsync(copyObjectRequest);

            DeleteObjectNonVersionedBucketAsync(key).Wait();

            return newKey;
        }


        public static async Task<bool> UploadFileAsync(
           IAmazonS3 client,
           string bucketName,
           string objectName,
           string filePath)
        {
            var request = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = objectName,
                FilePath = filePath,
            };

            var response = await client.PutObjectAsync(request);
            if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                Console.WriteLine($"Successfully uploaded {objectName} to {bucketName}.");
                return true;
            }
            else
            {
                Console.WriteLine($"Could not upload {objectName} to {bucketName}.");
                return false;
            }

        }
        private ServiceLogic serviceLogic = new ServiceLogic();


        [Route("getservicebyid")]
        [Authorize()]
        [HttpPost]
        public async Task<EServiceModel> getSingleService(JsonElement objData)
        {

           

            int _id = objData.GetProperty("id").GetInt16();
            EServiceModel services = new EServiceModel();
            services = await serviceLogic.getSingleService(_id);
            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();
            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };


            // this will allow you to call whatever profile you have
            //var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);
            _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);
            services.SupervisourIdCopy = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, services.SupervisourIdCopy);


            foreach (EServiceDetails eServiceDetails in services.ServiceDetails)
                {
                  foreach(EServicePictures eServicePictures in eServiceDetails.servicePictures)
                {
                   eServicePictures.URL= await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eServicePictures.FileName);
                }
              }
            

            return services;
        }



        [Route("getcorrectiveservicebyid")]
        [Authorize()]
        [HttpPost]
        public async Task<ECorrectiveServiceModel> getCorrectiveSingleService(JsonElement objData)
        {

            int _id = objData.GetProperty("id").GetInt16();
            ECorrectiveServiceModel services = new ECorrectiveServiceModel();
            services = await serviceLogic.getCorrectiveSingleService(_id);
            try
            {

           
            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();
              
            var config = new AmazonS3Config { ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };

           // // this will allow you to call whatever profile you have
           // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);
           //// _s3Client = new AmazonS3Client(credentials, config);
             _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);
                services.SupervisourIdCopy = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, services.SupervisourIdCopy);



                foreach (ECorrectiveServiceDetails eCorrectiveServiceDetails in services.ServiceDetails)
            {
                foreach (EServicePictures eServicePictures in eCorrectiveServiceDetails.servicePictures)
                {
                    eServicePictures.URL = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eServicePictures.FileName);
                }
            }
            }
            catch (Exception ex)
            {
                string applicationPath = env.ContentRootPath;
                UtilityHelper.openLogTextFile(applicationPath, ex.Message);

            }


            return services;
        }
        //qr

        [Route("getequipmentqrcodebyid")]
        [HttpPost]
        public async Task<EEquipmentqrcode> getEquipmentqrcodeById([FromBody] JsonElement objData)
        {

            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };

            int _id = objData.GetProperty("id").GetInt16();
            EEquipmentqrcode qrcode = new EEquipmentqrcode();
            qrcode = await qrcodeLogic.getEquipmentqrcodeById(_id);

            _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);
            qrcode.EquipmentPicture  = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, qrcode.EquipmentPicture);

           
            if (qrcode == null)
            {
                throw new DomainValidationFundException("No data");
            }
            return qrcode;
        }

        //*************************** Products ****************************

        [Route("uploadproimages")]
		[Authorize(Roles = "Administrator,Manager,Technicion")]
		[HttpPost]
		public async Task<IActionResult> UploadProductImages([FromForm] List<IFormFile> files, [FromForm] int productId, [FromForm] int pictureTypeId)
		{
			double timeoutDuration = 12;
			AppConfiguration AppConfig = new AppConfiguration();

			var config = new AmazonS3Config
			{
				ServiceURL = AppConfig.ServiceURL,
				ForcePathStyle = true
			};


			// this will allow you to call whatever profile you have
			// var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);
			List<string> fileNames = new List<string>();
			string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");

			try
			{
				if (files is null || files.Count <= 0)
					throw new("file is required to upload");

				foreach (var file in files)
				{

					string fileName = UtilityHelper.changeFilename(file.FileName);
					string thumbFile = UtilityHelper.changeFilename(file.FileName);

					if (file is null || file.Length <= 0)
						throw new("file is required to upload");
					_s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

					if (Path.GetExtension(file.Name).ToLower() != ".pdf")
					{

						string filePath = Path.Combine(directoryPath, fileName);
						string StoreImage = UtilityHelper.comperssImage2(file, filePath);
						await UploadFileAsync(_s3Client, AppConfig.BucketName, fileName, StoreImage);
						//UtilityHelper.deleteFile(env.ContentRootPath, fileName);
						var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
						fileNames.Add(url);

						string thumbfilePath = Path.Combine(directoryPath, thumbFile);
					     UtilityHelper.comperssthumbImage(file, thumbfilePath);
						await UploadFileAsync(_s3Client, AppConfig.BucketName, thumbFile, thumbfilePath);
						//UtilityHelper.deleteFile(env.ContentRootPath, thumbFile);
					    var thumburl = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, thumbFile);
                        fileNames.Add(thumburl);

                        //thumb image

                    }
                    else
					{

						string ObjectName = file.FileName;
						await UploadObjectFromFileAsync(_s3Client, AppConfig.BucketName, file);
						fileName = await copyObject(ObjectName, AppConfig.BucketName, AppConfig.BucketName);
						var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
						fileNames.Add(url);
                        thumbFile = fileName;
					

					}
					var identity = HttpContext.User.Identity as ClaimsIdentity;
					EUser logeduser = claimHellper.GetCurrentUser(identity);
	
					var result = await _uploadFileLogic.UploadProductImages(fileName, thumbFile, productId, logeduser.UserId);

				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
			}

			return Ok(fileNames);
		}



		private productMediaLogic productMediaLogic = new productMediaLogic();

		[Route("getProductMedia")]
		[Authorize(Roles = "Administrator,CMSAdmin")]
		[HttpPost]
		public async Task<List<EproductMedia>> getProductMedia(JsonElement objData)
		{

			int _id = objData.GetProperty("id").GetInt16();
			List<EproductMedia> Product = new List<EproductMedia>();
			Product = await productMediaLogic.getProductMedia(_id);

			double timeoutDuration = 12;
			AppConfiguration AppConfig = new AppConfiguration();
			var config = new AmazonS3Config
			{
				ServiceURL = AppConfig.ServiceURL,
				ForcePathStyle = true
			};
			_s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);


			
				foreach (EproductMedia eproductMedia in Product)
				{
				eproductMedia.fileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eproductMedia.fileName);
				eproductMedia.thumbFileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, eproductMedia.thumbFileName);
				}
			


			return Product;
		}




        [Route("deleteProimage")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<IActionResult> deleteProimage([FromBody] JsonElement objData)
        {

            var id = objData.GetProperty("id").GetInt16();

            EproductMedia productMedia=new EproductMedia();
            try
            {
                 productMedia = await productMediaLogic.removeproductMedia(id);

                DeleteObjectNonVersionedBucketAsync(productMedia.fileName).Wait();
                DeleteObjectNonVersionedBucketAsync(productMedia.thumbFileName).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Ok(productMedia);

        }




        //**************************************** 



        //*****************************************  spare part

        [Route("uploadsparepartimages")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<IActionResult> uploadsparepartimages([FromForm] List<IFormFile> files, [FromForm] int sparePartId)
        {


            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();

            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };


            // this will allow you to call whatever profile you have
            // var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);
            List<string> fileNames = new List<string>();
            string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");

            try
            {
                if (files is null || files.Count <= 0)
                    throw new("file is required to upload");

                foreach (var file in files)
                {

                    string fileName = UtilityHelper.changeFilename(file.FileName);
                    string thumbFile = UtilityHelper.changeFilename(file.FileName);

                    if (file is null || file.Length <= 0)
                        throw new("file is required to upload");
                    _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);

                    if (Path.GetExtension(file.Name).ToLower() != ".pdf")
                    {

                        string filePath = Path.Combine(directoryPath, fileName);
                        string StoreImage = UtilityHelper.comperssImage2(file, filePath);
                        await UploadFileAsync(_s3Client, AppConfig.BucketName, fileName, StoreImage);
                       // UtilityHelper.deleteFile(env.ContentRootPath, fileName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        fileNames.Add(url);

                        string thumbfilePath = Path.Combine(directoryPath, thumbFile);
                        UtilityHelper.comperssthumbImage(file, thumbfilePath);
                        await UploadFileAsync(_s3Client, AppConfig.BucketName, thumbFile, thumbfilePath);
                        //UtilityHelper.deleteFile(env.ContentRootPath, thumbFile);
                        var thumburl = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, thumbFile);
                        fileNames.Add(thumburl);

                        //thumb image

                    }
                    else
                    {

                        string ObjectName = file.FileName;
                        await UploadObjectFromFileAsync(_s3Client, AppConfig.BucketName, file);
                        fileName = await copyObject(ObjectName, AppConfig.BucketName, AppConfig.BucketName);
                        var url = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, fileName);
                        fileNames.Add(url);
                        thumbFile = fileName;


                    }
                    var identity = HttpContext.User.Identity as ClaimsIdentity;
                    EUser logeduser = claimHellper.GetCurrentUser(identity);

           
                    var result = await _uploadFileLogic.UploadSparepartImages(fileName, thumbFile, sparePartId, logeduser.UserId);


                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Ok(fileNames);
        }


        private sparepartMediaLogic sparepartMediaLogic = new sparepartMediaLogic();

        [Route("getSparePartMedia")]
        [Authorize(Roles = "Administrator,CMSAdmin")]
        [HttpPost]
        public async Task<List<EsparepartMedia>> getSparePartMedia(JsonElement objData)
        {

            int _id = objData.GetProperty("id").GetInt16();
            List<EsparepartMedia> sparepart = new List<EsparepartMedia>();
            sparepart = await sparepartMediaLogic.getSparePartMedia(_id);

            double timeoutDuration = 12;
            AppConfiguration AppConfig = new AppConfiguration();
            var config = new AmazonS3Config
            {
                ServiceURL = AppConfig.ServiceURL,
                ForcePathStyle = true
            };


            // this will allow you to call whatever profile you have
            //var credentials = new StoredProfileAWSCredentials(AppConfig.wasabiCredentails);
            _s3Client = new AmazonS3Client(AppConfig.AccessKey, AppConfig.SecretKey, config);



            foreach (EsparepartMedia esparepartMedia in sparepart)
            {
                esparepartMedia.fileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, esparepartMedia.fileName);
                esparepartMedia.thumbFileName = await GeneratePreSignedURL(_s3Client, AppConfig.BucketName, timeoutDuration, esparepartMedia.thumbFileName);
            }



            return sparepart;
        }




        [Route("deleteSpareimage")]
        [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<IActionResult> deleteSpareimage([FromBody] JsonElement objData)
        {

            var id = objData.GetProperty("id").GetInt16();

            EsparepartMedia spareMedia = new EsparepartMedia();
            try
            {
                spareMedia = await sparepartMediaLogic.removesparepartMedia(id);

                DeleteObjectNonVersionedBucketAsync(spareMedia.fileName).Wait();
                DeleteObjectNonVersionedBucketAsync(spareMedia.thumbFileName).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Ok(spareMedia);

        }

    }





	public class response
    {
        public Stream responseStream { get; set; }
        public string headers { get; set; }
        public byte[] responseBody { get; set; }
    }

    public class fileNameAndUrl
    {
        public string fileName { get; set; }
        public string URL { get; set; }
    }
}
