using Microsoft.Extensions.Configuration;
namespace API
{
    public class AppConfiguration
    {
        public AppConfiguration()
        {
            var configBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configBuilder.AddJsonFile(path, false);
            var root = configBuilder.Build();


            var Bucket = root.GetSection("AWSSettings:BucketName");
            BucketName = Bucket.Value;
            var serviceurl = root.GetSection("AWSSettings:ServiceURL");
            ServiceURL = serviceurl.Value;
            var Credentails = root.GetSection("AWSSettings:wasabiCredentails");
            wasabiCredentails = Credentails.Value;

            var accessKey = root.GetSection("AWSSettings:AccessKey");
            AccessKey = accessKey.Value;
            var secretKey = root.GetSection("AWSSettings:SecretKey");
            SecretKey = secretKey.Value;
            var region = root.GetSection("AWSSettings:Region");
            Region = region.Value;
            var mobileComapnyId = root.GetSection("mobileAppSettings:mobileComapnyId");
            MobileComapnyId = mobileComapnyId.Value;
            var mobileBranchId = root.GetSection("mobileAppSettings:mobileBranchId");
            MobileBranchId = mobileBranchId.Value;
        }
        public string BucketName { get; set; }
        public string ServiceURL { get; set; }
        public string wasabiCredentails { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string Region { get; set; }
        public string MobileComapnyId { get; set;}
        public string MobileBranchId { get; set;}

    }
}
