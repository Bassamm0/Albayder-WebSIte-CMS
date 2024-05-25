using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using LOGIC;
using static DAL.DALException;
using Microsoft.AspNetCore.Authorization;
using Entity;
using System.Security.Claims;
using LOGIC.UserLogic;

namespace API.Controllers
{
    [Route("api/fileupload/")]
    [ApiController]
    public class APIUploadFile : ControllerBase
    {
        UploadFileLogic _uploadFileLogic= new UploadFileLogic();
        UserLogic _Buser = new UserLogic();
        private readonly IWebHostEnvironment env;
        public APIUploadFile(IWebHostEnvironment webHostEnvironment)
        {
                env = webHostEnvironment;
        }
        [Route("upload")]
       // [Authorize(Roles = "Administrator,Manager,Technicion,Client Manager,Client User")]
        [HttpPost]
        public IActionResult UploadFile(List<IFormFile> files)
            {

            string fileName = "";
                if (files.Count == 0)
                {
                    return BadRequest();
                }

                //string directoryPath = Path.Combine(AppContext.BaseDirectory, "/Albayader/Uploads");
                
                string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");
                foreach (var file in files)
                {
                    fileName = UtilityHelper.changeFilename(file.FileName);
                    string filePath = Path.Combine(directoryPath, fileName);

                   
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);

                }
            }
                return Ok(fileName);
            }


        [Route("uploadserviceimages")]
        //[Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<List<string>> UploadServiceImages(List<IFormFile> files, [FromForm] int serviceDetailsId, [FromForm]  int pictureTypeId)
        {
      
            List<string> lfileName=new List<string>();
            
            string fileName = "";
            if (files.Count == 0)
            {

                return null;
            }

            //string directoryPath = Path.Combine(AppContext.BaseDirectory, "/Albayader/Uploads");
            try
            {
                bool StoreImage=false;
                string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");
                foreach (var file in files)
                {
                    fileName = UtilityHelper.changeFilename(file.FileName);
                    string filePath = Path.Combine(directoryPath, fileName);
                   
                    if (Path.GetExtension(fileName).ToLower() != ".pdf")
                    {
                        StoreImage = UtilityHelper.comperssImage(file, filePath);
                    }
                    else
                    {
                        using var stream = new FileStream(filePath, FileMode.Create);
                        file.CopyTo(stream);
                        
                    }
                  
                    var result =await _uploadFileLogic.UploadServiceImages(fileName, serviceDetailsId, pictureTypeId);
                    if (result)
                    {
                        lfileName.Add(fileName);
                    }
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
               
            }
           
          
            return lfileName;
        }



        [Route("uploadserviceimagescorrective")]
       // [Authorize(Roles = "Administrator,Manager,Technicion")]
        [HttpPost]
        public async Task<List<string>> UploadServiceImagesCorrective(List<IFormFile> files, [FromForm] int correctiveServiceDetailsId, [FromForm] int pictureTypeId)
        {

            List<string> lfileName = new List<string>();

            string fileName = "";
            if (files.Count == 0)
            {

                return null;
            }

            //string directoryPath = Path.Combine(AppContext.BaseDirectory, "/Albayader/Uploads");
            try
            {
                string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");
                foreach (var file in files)
                {
                    fileName = UtilityHelper.changeFilename(file.FileName);
                    string filePath = Path.Combine(directoryPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                    var result = await _uploadFileLogic.UploadServiceImagesCorrective(fileName, correctiveServiceDetailsId, pictureTypeId);
                    if (result)
                    {
                        lfileName.Add(fileName);
                    }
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

            }


            return lfileName;
        }



        [Route("uploadticketimages")]
       // [Authorize]
        [HttpPost]
        public async Task<List<string>> UploadTicketImages(List<IFormFile> files, [FromForm] int ticketId)
        {

            List<string> lfileName = new List<string>();

            string fileName = "";
            if (files.Count == 0)
            {

                return null;
            }

            string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif",".pdf" };
            string[] videoExtensions = { ".mp4", ".avi", ".mkv", ".mov" };


            try
            {
                string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");
                foreach (var file in files)
                {
                    string strExtn = Path.GetExtension(file.FileName);
                    if (!imageExtensions.Contains(strExtn.ToLower()) && !videoExtensions.Contains(strExtn.ToLower()))
                    {
                        // Not an image or video, handle accordingly (e.g., return an error)
                        throw new DomainValidationFundException("File type not supported.");
                       
                    }

                    fileName = UtilityHelper.changeFilename(file.FileName);
                    string filePath = Path.Combine(directoryPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                    var result = await _uploadFileLogic.UploadTicketImages(fileName, ticketId);
                    if (result)
                    {
                        lfileName.Add(fileName);
                    }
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

            }


            return lfileName;
        }


        [Route("uploadticketLogimages")]
        //[Authorize]
        [HttpPost]
        public async Task<List<string>> UploadTicketLogImages(List<IFormFile> files, [FromForm] int ticketLogId)
        {

            List<string> lfileName = new List<string>();

            string fileName = "";
            if (files.Count == 0)
            {

                return null;
            }
            try
            {
                string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");
                foreach (var file in files)
                {
                    fileName = UtilityHelper.changeFilename(file.FileName);
                    string filePath = Path.Combine(directoryPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                    var result = await _uploadFileLogic.UploadTicketLogImages(fileName, ticketLogId);
                    if (result)
                    {
                        lfileName.Add(fileName);
                    }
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

            }


            return lfileName;
        }




        [Route("uploadproimages")]
       // [Authorize]
        [HttpPost]
        public async Task<List<string>> UploadProImages(List<IFormFile> files, [FromForm] int productId)
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);

            List<string> lfileName = new List<string>();
            bool StoreImage = false;
            string fileName = "";
            string thumbFile = ""
;            if (files.Count == 0)
            {

                return null;
            }

            //string directoryPath = Path.Combine(AppContext.BaseDirectory, "/Albayader/Uploads");
            try
            {
                string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");
                foreach (var file in files)
                {
                    fileName = UtilityHelper.changeFilename(file.FileName);
                    thumbFile = UtilityHelper.changeFilename(file.FileName);

                    string filePath = Path.Combine(directoryPath, fileName);
                    if (Path.GetExtension(fileName).ToLower() != ".pdf")
                    {
                        StoreImage = UtilityHelper.comperssImage(file, filePath);
                    }
                    else
                    {
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }


                    string thumbfilePath = Path.Combine(directoryPath, thumbFile);
                    if (Path.GetExtension(fileName).ToLower() != ".pdf")
                    {
                        StoreImage = UtilityHelper.comperssthumbImage(file, thumbfilePath);
                    }
                    else
                    {
                        using (var stream = new FileStream(thumbfilePath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }


                    var result = await _uploadFileLogic.UploadProductImages(fileName,  thumbFile,  productId, logeduser.UserId);
                    if (result)
                    {
                        lfileName.Add(fileName);
                    }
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

            }


            return lfileName;
        }

        [Route("uploadsparepartimages")]
        [Authorize]
        [HttpPost]
        public async Task<List<string>> UploadSparepartImages(List<IFormFile> files, [FromForm] int sparePartId)
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            EUser logeduser = claimHellper.GetCurrentUser(identity);

            List<string> lfileName = new List<string>();
            bool StoreImage = false;
            string fileName = "";
            string thumbFile = ""
; if (files.Count == 0)
            {

                return null;
            }

            //string directoryPath = Path.Combine(AppContext.BaseDirectory, "/Albayader/Uploads");
            try
            {
                string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");
                foreach (var file in files)
                {
                    fileName = UtilityHelper.changeFilename(file.FileName);
                    thumbFile = UtilityHelper.changeFilename(file.FileName);

                    string filePath = Path.Combine(directoryPath, fileName);
                    if (Path.GetExtension(fileName).ToLower() != ".pdf")
                    {
                        StoreImage = UtilityHelper.comperssImage(file, filePath);
                    }
                    else
                    {
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }


                    string thumbfilePath = Path.Combine(directoryPath, thumbFile);
                    if (Path.GetExtension(fileName).ToLower() != ".pdf")
                    {
                        StoreImage = UtilityHelper.comperssthumbImage(file, thumbfilePath);
                    }
                    else
                    {
                        using (var stream = new FileStream(thumbfilePath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }


                    var result = await _uploadFileLogic.UploadSparepartImages(fileName, thumbFile, sparePartId, logeduser.UserId);
                    if (result)
                    {
                        lfileName.Add(fileName);
                    }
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

            }


            return lfileName;
        }
        [Route("uploadprofileimage")]
        [Authorize]
        [HttpPost]
        public async Task<List<string>> UploadProfileImage(IFormFile file)
        {

            List<string> lfileName = new List<string>();

            string fileName = "";
            EUser eUser = new EUser();
            eUser = GetCurrentUser();

            try
            {
                bool StoreImage = false;
                string directoryPath = Path.Combine(env.ContentRootPath, "Uploads");

                fileName = API.UtilityHelper.changeFilename(file.FileName);
                string filePath = Path.Combine(directoryPath, fileName);

                if (Path.GetExtension(fileName).ToLower() != ".pdf")
                {
                    StoreImage = API.UtilityHelper.comperssImage(file, filePath);
                }
                else
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                }

                var result = await _Buser.updateProfileImage(eUser.UserId, fileName);
                if (result)
                {
                    lfileName.Add(fileName);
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

            }


            return lfileName;
        }
        private EUser GetCurrentUser()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            if (identity != null)
            {
                var userClaims = identity.Claims;
                return new EUser
                {
                    Username = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value,
                    Email = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Email)?.Value,
                    FirstName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.GivenName)?.Value,
                    Lastname = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Surname)?.Value,
                    UserRole = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value,
                    UserId = Convert.ToInt32(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Sid)?.Value),
                    Mobile = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.MobilePhone)?.Value,
                    PositionId = Convert.ToInt32(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Actor)?.Value),
                    NationalityName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Country)?.Value,
                    ResidentContry = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Locality)?.Value,
                    Birthday = Convert.ToDateTime(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.DateOfBirth)?.Value),
                    PictureFileName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Thumbprint)?.Value,
                    City = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.StateOrProvince)?.Value,
                    CompanyId = Convert.ToInt32(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.PrimarySid)?.Value),
                    BranchId = Convert.ToInt32(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.GroupSid)?.Value),
                    CompanyName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.PrimaryGroupSid)?.Value,
                    BranchName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.DenyOnlySid)?.Value,

                };

            }
            return null;
        }

    }
}

