using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Text;
using Entity;
using System.Net.Http.Headers;
using System.Net.Http;
using AlbayaderWeb.Services;


namespace AlbayaderWeb.Pages
{
    public class ManageqrcodeModel : BasePageModel
    {

        private readonly HttpClient _httpClient;

      

        public ManageqrcodeModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        AppConfiguration AppConfig = new AppConfiguration();
        public string? apiurl { get; set; }
        public string? uploadurl { get; set; }
        public string token { get; set; }
        public string email { get; set; }


        public EEquipmentqrcode? _qrcode = new EEquipmentqrcode();
        public EEquipmentqrcode? postqrcode = new EEquipmentqrcode();
        public string errorMessage { get; set; }
        public string pageTitle { get; set; }
        public string PageActionMode { get; set; }
        public string CompanyName { get; set; }
        public int CompanyId { get; set; }
        public bool editMode { get; set; } = false;
        public string role { get; set; }



        private readonly SharedResourceService _localizer;

        public ManageqrcodeModel(SharedResourceService localizer)
        {
            _localizer = localizer;
        }
        public async Task<IActionResult> OnGetSmode(string Smode, int id)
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


            PageActionMode = Smode;


            if (PageActionMode == "Add")
            {
                pageTitle = _localizer.GetString("Add_QR_Code");
                editMode = false;
            }
            else if (PageActionMode == "Edit")
            {
                pageTitle = _localizer.GetString("Edit_QR_Code");
                _qrcode = await getqrcode(id);
                editMode = true;

            }
            return null;
        }


        public async Task<EEquipmentqrcode> getqrcode(int id)
        {

            apiurl = AppConfig.APIUrl;
            var parameters = new Dictionary<string, int>();
            parameters["id"] = id;
            var json = JsonConvert.SerializeObject(parameters);

            var data = new StringContent(json, Encoding.UTF8, "application/json");


            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "aws/getequipmentqrcodebyid", data))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseJson = response.Content.ReadAsStringAsync().Result;

                        _qrcode = JsonConvert.DeserializeObject<EEquipmentqrcode>(responseJson);
                        //return response.StatusCode.ToString();
                    }
                    else
                    {

                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        //  return response.StatusCode.ToString();
                    }



                }
            }


            return _qrcode;
        }

       

        public async Task<IActionResult> OnPost()
        {


            token = HttpContext.Session.GetString("token");
            string statusCode = "";
            PageActionMode = Request.Form["Smode"];

            uploadurl = AppConfig.UploadURL;


            //postqrcode.SerialNo = $"{DateTime.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N").Substring(0, 4)}";
            var timestamp = DateTime.UtcNow.ToString("yyMMddHHmmssfff"); // e.g., "250708112355123"
            var random = new Random().Next(1000, 9999);                   // 4-digit random number
            postqrcode.SerialNo = $"{timestamp}{random}";                // e.g., "2507081123551236789"

            if (PageActionMode == "Add")
            {
                try
                {
                    postqrcode.EquipmentId = Convert.ToInt32(Request.Form["ddequipment"]);
                    postqrcode.Model = Request.Form["model"];
                   postqrcode.EquipmentPicture = Request.Form["uploadedfile"];


                    postqrcode.EquipmentqrcodeId = Convert.ToInt16(Request.Form["hdqrcodeId"]);
                    statusCode = await addqrcode(postqrcode);
                    if (statusCode == "OK")
                    {
                 
                        return RedirectToPage("/qrcode", new { sr = postqrcode.EquipmentId + postqrcode.SerialNo });


                    }
                }
                catch (Exception ex)
                {

                }


            }
            else if (PageActionMode == "Edit")
            {
                try
                {
                    postqrcode.EquipmentId = Convert.ToInt32(Request.Form["ddequipment"]);
                 
                    postqrcode.Model = Request.Form["model"];

                    postqrcode.EquipmentqrcodeId = Convert.ToInt16(Request.Form["hdqrcodeId"]);
                    postqrcode.EquipmentPicture = Request.Form["uploadedfile"];

                    statusCode = await updateqrcode(postqrcode);
                    if (statusCode == "OK")
                    {

                        return RedirectToPage("/qrcode", new { sr = postqrcode.EquipmentId + postqrcode.SerialNo });



                    }
                }
                catch (Exception ex)
                {

                }

            }
            return null;
        }



        private async Task<string> addqrcode(EEquipmentqrcode qrcode)
        {

            string apiurl = AppConfig.APIUrl;

            var json = JsonConvert.SerializeObject(qrcode);

            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "qrcode/addequipmentqr", data))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseMssage = response.Content.ReadAsStringAsync().Result;
                        return response.StatusCode.ToString();
                    }
                    else
                    {
                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        return response.StatusCode.ToString();
                    }

                }
            }
            return errorMessage;
        }



        // edit company





        private async Task<string> updateqrcode(EEquipmentqrcode qrcode)
        {

            string apiurl = AppConfig.APIUrl;
            var json = JsonConvert.SerializeObject(qrcode);

            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "qrcode/updateequipmentqr", data))
                {
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseMssage = response.Content.ReadAsStringAsync().Result;
                        return response.StatusCode.ToString();
                    }
                    else
                    {
                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        return response.StatusCode.ToString();
                    }

                }
            }
            return errorMessage;
        }
    }
}