using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using Entity;
using System.Net.Http;
using System.Net;

namespace AlbayaderWeb.Pages
{
    public class qrcodeModel : BasePageModel
    {
        private readonly HttpClient _httpClient;

        public qrcodeModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        AppConfiguration AppConfig = new AppConfiguration();
        public string errorMessage { get; set; }
        public List<EEquipmentqrcode>? qrcode = null;
        public string? title { get; set; }
        public string? apiurl { get; set; }
        public string? uploadurl { get; set; }
        public bool Cloudstore { get; set; }
        public string token { get; set; }

        public string role { get; set; }
        public async Task<IActionResult> OnGet(string sr)
        {
            if (HttpContext.Session.GetString("token") == null || HttpContext.Session.GetString("token") == "")
            {
                return Redirect("Index");
            }
            else
            {
                token = HttpContext.Session.GetString("token");
                role = HttpContext.Session.GetString("Role");

            }
            if (role.ToLower() != "administrator" && role.ToLower() != "manager")
            {
                return Redirect("Index");
            }

        


            apiurl = AppConfig.APIUrl;
            uploadurl = AppConfig.UploadURL;
            Cloudstore = Convert.ToBoolean(AppConfig.Cloudstore);

            qrcode = await gatAllqrcode();

            string serial = HttpContext.Request.Query["sr"].ToString();
            
             ViewData["SerialNumber"] = sr;
            
            return null;
        }

        public IActionResult OnPostAddqrcode()
        {

            return RedirectToPage("Manageqrcode", "Smode", new { Smode = "Add", id = 0 });

        }
        public IActionResult OnPostEditqrcode(string id)
        {

            return RedirectToPage("Manageqrcode", "Smode", new { Smode = "Edit", id = id });

        }

        public async Task<List<EEquipmentqrcode>> gatAllqrcode()
        {

            // if user admin


            apiurl = AppConfig.APIUrl;

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization =
             new AuthenticationHeaderValue("Bearer", token);

                using (var response = await httpClient.GetAsync(apiurl + "qrcode/allequipmentqr"))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseJson = response.Content.ReadAsStringAsync().Result;

                        qrcode = JsonConvert.DeserializeObject<List<EEquipmentqrcode>>(responseJson);
                        //return response.StatusCode.ToString();
                    }
                    else
                    {

                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        //  return response.StatusCode.ToString();
                    }



                }
            }


            return qrcode;
        }
       


        public async Task<IActionResult> OnPostDeleteqrcode(int id)
        {
            //delete 
            // int companyid = Convert.ToInt16(Request.Form["deletedCompanyId"]);

            if (id == 0)
            {
                return Page();
            }
            string statusCode = await deletqrcode(id);

            return null;

        }

        public async Task<string> deletqrcode(int id)
        {
            token = HttpContext.Session.GetString("token");

            string apiurl = AppConfig.APIUrl;
            var parameters = new Dictionary<string, int>();
            parameters["id"] = id;
            var json = JsonConvert.SerializeObject(parameters);

            var data = new StringContent(json, Encoding.UTF8, "application/json");


            using (var httpClient = new HttpClient())
            {

                httpClient.DefaultRequestHeaders.Authorization =
             new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "qrcode/removeequipmentqr", data))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseJson = response.Content.ReadAsStringAsync().Result;

                        //string res = JsonConvert.DeserializeObject<string>(responseJson);
                        return response.StatusCode.ToString();
                    }
                    else
                    {

                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        //  return response.StatusCode.ToString();
                    }



                }
            }


            return "";
        }


        public async Task<IActionResult> OnGetDownload(string serial)
        {
            if (!string.IsNullOrEmpty(serial))
            {
                return await downloadQR(serial);
            }
            else
            {
                return BadRequest("Invalid serial number");
            }
        }

        private async Task<IActionResult> downloadQR(string serial)
        {
            uploadurl = AppConfig.UploadURL;
            string imageURL = uploadurl + serial + "qr.png";
            if (string.IsNullOrEmpty(serial))
            {
                return BadRequest("Invalid image URL");
            }

            try
            {
                // Download image from URL
                var imageBytes = await _httpClient.GetByteArrayAsync(imageURL);

                // Determine content type based on the file extension or other criteria
                var contentType = "image/jpeg"; // Change this based on your image type (e.g., "image/png")
                var FileDownloadName = serial + "qr.png";
                HttpContext.Response.Headers.Add("Content-Disposition", $"attachment; filename={FileDownloadName}");
                var fileContentResult = new FileContentResult(imageBytes, contentType)
                {
                    FileDownloadName = FileDownloadName
                };
                return fileContentResult;

            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                // Handle 404 (Not Found) gracefully
                return null; // You can customize this to return a default image or a message
            }
            catch (Exception ex)
            {

            }
            return null;
        }

    }
}

