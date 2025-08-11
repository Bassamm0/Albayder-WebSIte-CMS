using AlbayaderWeb.Services;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;


namespace AlbayaderWeb.Pages
{
    public class PreventiveViewawsModel : BasePageModel
    {
        AppConfiguration AppConfig = new AppConfiguration();
        public string? apiurl { get; set; }
        public string? uploadurl { get; set; }
        public string token { get; set; }
        public string email { get; set; }
        public string role { get; set; }
        public int _BranchId { get; set; }
        public int _ServiceId { get; set; }
        public string errorMessage { get; set; }
        public string timezone { get; set; }

        public EServiceModel _service = new EServiceModel();
        public int statusId { get; set; }
        public async Task<IActionResult> OnGet(int BranchId, int ServiceId)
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
            if (role.ToLower() != "administrator" && role.ToLower() != "manager" && role.ToLower() != "client manager" && role.ToLower() != "branch manager")
            {
                return Redirect("Index");
            }

            apiurl = AppConfig.APIUrl;
            uploadurl = AppConfig.UploadURL;



            _service = await getService(ServiceId);
            //convert datetime to timezone          
            _service.CreatedDate = UtilityHelper.convertUTCtoTimeZone(_service.CreatedDate, timezone);

            //if (_service.CompletionDate != null)
            //{

            //    _service.CompletionDate = UtilityHelper.convertUTCtoTimeZone(DateTime.Parse(_service.CompletionDate), timezone).ToString();
            //}


            if (!string.IsNullOrEmpty(_service.CompletionDate))
            {
                // Accept multiple input formats to avoid FormatException
                var date = DateTime.ParseExact(
                    _service.CompletionDate,
                    new[] { "M/d/yyyy h:mm:ss tt", "MM/dd/yyyy h:mm:ss tt", "dd/MM/yyyy h:mm:ss tt" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None
                );

                // Convert to timezone and format to desired pattern
                _service.CompletionDate = UtilityHelper
                    .convertUTCtoTimeZone(date, timezone)
                    .ToString("dd/MM/yyyy h:mm:ss tt");
            }


            int statusId = _service.StatusId;
            if (statusId != 5 && statusId != 7)
            {
                return Redirect("Dashboard");
            }
            // get service details by id
            return null;
        }
        public async Task<EServiceModel> getService(int id)
        {
            apiurl = AppConfig.APIUrl;
            var parameters = new Dictionary<string, int>();
            parameters["id"] = id;
            var json = JsonConvert.SerializeObject(parameters);

            var data = new StringContent(json, Encoding.UTF8, "application/json");


            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                using (var response = await httpClient.PostAsync(apiurl + "aws/getservicebyid", data))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseJson = response.Content.ReadAsStringAsync().Result;

                        _service = JsonConvert.DeserializeObject<EServiceModel>(responseJson);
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
