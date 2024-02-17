using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Text;
using Entity;
using System.Net.Http.Headers;

namespace AlbayaderWeb.Pages
{
    public class ManagemainScrollModel : PageModel
    {
        AppConfiguration AppConfig = new AppConfiguration();
        public string? apiurl { get; set; }
        public string? uploadurl { get; set; }
        public string token { get; set; }
        public string email { get; set; }


        public EmainScroll? _mainScroll = new EmainScroll();
        public EmainScroll? postmainScroll = new EmainScroll();
        public string errorMessage { get; set; }
        public string pageTitle { get; set; }
        public string PageActionMode { get; set; }
        public string CompanyName { get; set; }
        public int CompanyId { get; set; }
        public bool editMode { get; set; } = false;
        public string role { get; set; }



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
                pageTitle = "Add mainScroll";
                editMode = false;
            }
            else if (PageActionMode == "Edit")
            {
                pageTitle = "Edit mainScroll";
                _mainScroll = await getmainScroll(id);
                editMode = true;

            }
            return null;
        }


        public async Task<EmainScroll> getmainScroll(int id)
        {

            apiurl = AppConfig.APIUrl;
            var parameters = new Dictionary<string, int>();
            parameters["id"] = id;
            var json = JsonConvert.SerializeObject(parameters);

            var data = new StringContent(json, Encoding.UTF8, "application/json");


            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "mainScroll/getmainScrollById", data))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseJson = response.Content.ReadAsStringAsync().Result;

                        _mainScroll = JsonConvert.DeserializeObject<EmainScroll>(responseJson);
                        //return response.StatusCode.ToString();
                    }
                    else
                    {

                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        //  return response.StatusCode.ToString();
                    }



                }
            }


            return _mainScroll;
        }



        public async Task<IActionResult> OnPost()
        {
            token = HttpContext.Session.GetString("token");
            string statusCode = "";
            PageActionMode = Request.Form["Smode"];
            if (PageActionMode == "Add")
            {
                try
                {
        
                    postmainScroll.mainScrollContent = Request.Form["mainScrollContent"];


                    postmainScroll.mainScrollImage = Request.Form["mainScrollImage"];

                    postmainScroll.mainScrollId = Convert.ToInt16(Request.Form["hdmainScrollId"]);
                    statusCode = await addmainScroll(postmainScroll);
                    if (statusCode == "OK")
                    {
                        return RedirectToPage("mainScroll", null);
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
          
                    postmainScroll.mainScrollContent = Request.Form["mainScrollContent"];

                    postmainScroll.mainScrollImage = Request.Form["mainScrollImage"];


                    postmainScroll.mainScrollId = Convert.ToInt16(Request.Form["hdmainScrollId"]);
                    statusCode = await updatemainScroll(postmainScroll);
                    if (statusCode == "OK")
                    {
                        return RedirectToPage("mainScroll", null);
                    }
                }
                catch (Exception ex)
                {

                }

            }
            return null;
        }




        private async Task<string> addmainScroll(EmainScroll mainScroll)
        {

            string apiurl = AppConfig.APIUrl;

            var json = JsonConvert.SerializeObject(mainScroll);

            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "mainScroll/add", data))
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





        private async Task<string> updatemainScroll(EmainScroll mainScroll)
        {

            string apiurl = AppConfig.APIUrl;
            var json = JsonConvert.SerializeObject(mainScroll);

            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "mainScroll/update", data))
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
