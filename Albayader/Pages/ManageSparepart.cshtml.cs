using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Text;
using Entity;
using System.Net.Http.Headers;

namespace AlbayaderWeb.Pages
{
    public class ManageSparepartModel : PageModel
    {
        AppConfiguration AppConfig = new AppConfiguration();
        public string? apiurl { get; set; }
        public string? uploadurl { get; set; }
        public string token { get; set; }
        public string email { get; set; }


        public ESpareParts? _SparePart = new ESpareParts();
        public ESpareParts? postSparePart = new ESpareParts();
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
                pageTitle = "Add SparePart";
                editMode = false;
            }
            else if (PageActionMode == "Edit")
            {
                pageTitle = "Edit SparePart";
                _SparePart = await getSparePart(id);
                editMode = true;

            }
            return null;
        }


        public async Task<ESpareParts> getSparePart(int id)
        {

            apiurl = AppConfig.APIUrl;
            var parameters = new Dictionary<string, int>();
            parameters["id"] = id;
            var json = JsonConvert.SerializeObject(parameters);

            var data = new StringContent(json, Encoding.UTF8, "application/json");


            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "SpareParts/getSparePartById", data))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseJson = response.Content.ReadAsStringAsync().Result;

                        _SparePart = JsonConvert.DeserializeObject<ESpareParts>(responseJson);
                        //return response.StatusCode.ToString();
                    }
                    else
                    {

                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        //  return response.StatusCode.ToString();
                    }



                }
            }


            return _SparePart;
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
                    postSparePart.sparepartName = Request.Form["sparepartName"];
                    postSparePart.sparepartDescription = Request.Form["sparepartDescription"];
                    postSparePart.sparepartCode = Request.Form["sparepartCode"];
                    postSparePart.brief = Request.Form["txtbrief"];
                    postSparePart.SpareparteCategoryId = Convert.ToInt32(Request.Form["ddcategory"]);
                  
            
                    postSparePart.supplierId = Convert.ToInt32(Request.Form["ddsupplier"]);

                    if (!String.IsNullOrEmpty(Request.Form["Price"]))
                    {
                        postSparePart.Price = Convert.ToDecimal(Request.Form["Price"]);
                    }

                    postSparePart.sparepartId = Convert.ToInt16(Request.Form["hdsparepartId"]);
                    statusCode = await addSparePart(postSparePart);
                    if (statusCode == "OK")
                    {
                        return RedirectToPage("SpareParts", null);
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
                    postSparePart.sparepartName = Request.Form["sparepartName"];
                    postSparePart.sparepartDescription = Request.Form["sparepartDescription"];
                    postSparePart.sparepartCode = Request.Form["sparepartCode"];
                    postSparePart.brief = Request.Form["txtbrief"];

                    postSparePart.supplierId = Convert.ToInt32(Request.Form["ddsupplier"]);
                    postSparePart.SpareparteCategoryId = Convert.ToInt32(Request.Form["ddcategory"]);

                    if (!String.IsNullOrEmpty(Request.Form["Price"]))
                    {
                        postSparePart.Price = Convert.ToDecimal(Request.Form["Price"]);
                    }

                    postSparePart.sparepartId = Convert.ToInt16(Request.Form["hdsparepartId"]);
                    statusCode = await updateSparePart(postSparePart);
                    if (statusCode == "OK")
                    {
                        return RedirectToPage("SpareParts", null);
                    }
                }
                catch (Exception ex)
                {

                }

            }
            return null;
        }




        private async Task<string> addSparePart(ESpareParts SparePart)
        {

            string apiurl = AppConfig.APIUrl;

            var json = JsonConvert.SerializeObject(SparePart);

            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "spareparts/add", data))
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





        private async Task<string> updateSparePart(ESpareParts SparePart)
        {

            string apiurl = AppConfig.APIUrl;
            var json = JsonConvert.SerializeObject(SparePart);

            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "spareparts/update", data))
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
