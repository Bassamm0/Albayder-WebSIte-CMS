using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Text;
using Entity;
using System.Net.Http.Headers;

namespace AlbayaderWeb.Pages
{
    public class correctivenewModel : BasePageModel
    {
        AppConfiguration AppConfig = new AppConfiguration();
        public string? apiurl { get; set; }
        public string? uploadurl { get; set; }
        public string token { get; set; }
        public string email { get; set; }
        public bool Cloudstore { get; set; }

        public int _BranchId { get; set; }
        public int _ServiceId { get; set; }
        public string errorMessage { get; set; }
        public string timezone { get; set; }
        public string role { get; set; }
        public int statusId { get; set; }
        public string _sMode { get; set; } = "Save Draft";

        public ECorrectiveServiceModel _service = new ECorrectiveServiceModel();

        public async Task<IActionResult> OnGet(int ServiceId,string sMode)
        {

            if (HttpContext.Session.GetString("token") == null || HttpContext.Session.GetString("token") == "")
            {
                return Redirect("Index");
            }
            else
            {
                token = HttpContext.Session.GetString("token");
                role = HttpContext.Session.GetString("Role");
                timezone = HttpContext.Session.GetString("timezone");

            }
            if (role.ToLower() != "administrator" && role.ToLower() != "manager" && role.ToLower() != "technicion")
            {
                return Redirect("Index");
            }

            apiurl = AppConfig.APIUrl;
            uploadurl = AppConfig.UploadURL;
            Cloudstore = Convert.ToBoolean(AppConfig.Cloudstore);
            _sMode = sMode;
            _ServiceId = ServiceId;
            _service = await getService(ServiceId);
            //convert datetime to timezone          
            _service.CreatedDate = UtilityHelper.convertUTCtoTimeZone(_service.CreatedDate, timezone);

            if (_service.ServiceDetails.Count > 0 && !string.IsNullOrEmpty(_service.ServiceDetails[0].ReportedDate))
            {
                try
                {
                    // Parse the original date string (e.g., "7/20/2025 12:00:00AM")
                    DateTime oDate = DateTime.ParseExact(
                        _service.ServiceDetails[0].ReportedDate.Trim(),
                        "M/d/yyyy h:mm:ss tt",  // Note: "h" instead of "hh" for 12-hour format
                        System.Globalization.CultureInfo.InvariantCulture
                    );

                    // Convert to your desired format (e.g., "20-07-2025")
                    _service.ServiceDetails[0].ReportedDate = oDate.ToString("dd-MM-yyyy");
                }
                catch (FormatException ex)
                {
                    // Fallback to current date if parsing fails
                    _service.ServiceDetails[0].ReportedDate = DateTime.Now.ToString("dd-MM-yyyy");
                    // Consider logging the error

                }
            }


             statusId = _service.StatusId;
            if (sMode == "Edit")
            {
                _sMode = "Update";
            }
            else
            {
                _sMode = "Save Draft";
             }
            if (statusId != 1 && statusId != 3 && sMode != "Edit")
            {
                return Redirect("Dashboard");
            }
            return null;
        }

        public async Task<ECorrectiveServiceModel> getService(int id)
        {

            apiurl = AppConfig.APIUrl;
            var parameters = new Dictionary<string, int>();
            parameters["id"] = id;
            var json = JsonConvert.SerializeObject(parameters);

            var data = new StringContent(json, Encoding.UTF8, "application/json");


            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "service/getcorrectiveservicebyid", data))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseJson = response.Content.ReadAsStringAsync().Result;

                        _service = JsonConvert.DeserializeObject<ECorrectiveServiceModel>(responseJson);
                        //return response.StatusCode.ToString();
                    }
                    else
                    {

                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        //  return response.StatusCode.ToString();
                    }
                }
            }
            return _service;
        }



    }
}
