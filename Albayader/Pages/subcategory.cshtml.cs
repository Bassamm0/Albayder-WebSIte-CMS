using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using Entity;
namespace AlbayaderWeb.Pages
{
    public class subcategoryModel : PageModel
    {
        AppConfiguration AppConfig = new AppConfiguration();
        public string errorMessage { get; set; }
        public List<EProductSubcategory>? ProductSubcategory = null;
        public string? title { get; set; }
        public string? apiurl { get; set; }
        public string? uploadurl { get; set; }
        public string token { get; set; }

        public string role { get; set; }
        public int productCategoryId { get; set; }
        public async Task<IActionResult> OnGet(int id)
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
            productCategoryId = id;
            apiurl = AppConfig.APIUrl;
            uploadurl = AppConfig.UploadURL;
            ProductSubcategory = await gatAllProductSubcategory(id);
            return null;
        }

        public IActionResult OnPostAddProductSubcategory(string catid)
        {

            return RedirectToPage("ManageProductSubcategory", "Smode", new { Smode = "Add", id = 0,catid= catid });

        }
        public IActionResult OnPostEditProductSubcategory(string id, string catid)
        {

            return RedirectToPage("ManageProductSubcategory", "Smode", new { Smode = "Edit", id = id, catid= catid });

        }

        public async Task<List<EProductSubcategory>> gatAllProductSubcategory(int id)
        {

            token = HttpContext.Session.GetString("token");

            string apiurl = AppConfig.APIUrl;
            var parameters = new Dictionary<string, int>();
            parameters["id"] = id;
            var json = JsonConvert.SerializeObject(parameters);

            var data = new StringContent(json, Encoding.UTF8, "application/json");



            apiurl = AppConfig.APIUrl;

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization =
             new AuthenticationHeaderValue("Bearer", token);

                using (var response = await httpClient.PostAsync(apiurl + "productSubcategory/getCategoryProductSubcategory",data))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseJson = response.Content.ReadAsStringAsync().Result;

                        ProductSubcategory = JsonConvert.DeserializeObject<List<EProductSubcategory>>(responseJson);
                        //return response.StatusCode.ToString();
                    }
                    else
                    {

                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        //  return response.StatusCode.ToString();
                    }



                }
            }


            return ProductSubcategory;
        }
        public async Task<IActionResult> OnPost()
        {
            //delete 
            int id = Convert.ToInt16(Request.Form["deletedProductSubcategoryId"]);

            if (id == 0)
            {
                return Page();
            }
            string statusCode = await deletProductSubcategory(id);



            return Page();

        }


        public async Task<IActionResult> OnPostDeleteProductSubcategory(int id)
        {
            //delete 
            // int companyid = Convert.ToInt16(Request.Form["deletedCompanyId"]);

            if (id == 0)
            {
                return Page();
            }
            string statusCode = await deletProductSubcategory(id);

            return null;

        }

        public async Task<string> deletProductSubcategory(int id)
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
                using (var response = await httpClient.PostAsync(apiurl + "ProductSubcategory/remove", data))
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
    }
}
