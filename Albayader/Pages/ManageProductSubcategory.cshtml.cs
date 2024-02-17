using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Text;
using Entity;
using System.Net.Http.Headers;

namespace AlbayaderWeb.Pages
{
    public class ManageProductSubcategoryModel : PageModel
    {
        AppConfiguration AppConfig = new AppConfiguration();
        public string? apiurl { get; set; }
        public string? uploadurl { get; set; }
        public string token { get; set; }
        public string email { get; set; }


        public EProductSubcategory? _ProductSubcategory = new EProductSubcategory();
        public EProductSubcategory? postProductSubcategory = new EProductSubcategory();
        public string errorMessage { get; set; }
        public string pageTitle { get; set; }
        public string PageActionMode { get; set; }
        public string CompanyName { get; set; }
        public int CompanyId { get; set; }
        public bool editMode { get; set; } = false;
        public string role { get; set; }
        public int categoryId { get; set; }



        public async Task<IActionResult> OnGetSmode(string Smode, int id,int catid)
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
            categoryId = catid;
            apiurl = AppConfig.APIUrl;
            uploadurl = AppConfig.UploadURL;


            PageActionMode = Smode;


            if (PageActionMode == "Add")
            {
                pageTitle = "Add Product Subcategory";
                editMode = false;
            }
            else if (PageActionMode == "Edit")
            {
                pageTitle = "Edit Product Subcategory";
                _ProductSubcategory = await getProductSubcategory(id);
                editMode = true;

            }
            return null;
        }


        public async Task<EProductSubcategory> getProductSubcategory(int id)
        {

            apiurl = AppConfig.APIUrl;
            var parameters = new Dictionary<string, int>();
            parameters["id"] = id;
            var json = JsonConvert.SerializeObject(parameters);

            var data = new StringContent(json, Encoding.UTF8, "application/json");


            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "ProductSubcategory/getProductSubcategoryById", data))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseJson = response.Content.ReadAsStringAsync().Result;

                        _ProductSubcategory = JsonConvert.DeserializeObject<EProductSubcategory>(responseJson);
                        //return response.StatusCode.ToString();
                    }
                    else
                    {

                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        //  return response.StatusCode.ToString();
                    }



                }
            }


            return _ProductSubcategory;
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
                    postProductSubcategory.ProductSubcategoryName = Request.Form["ProductSubcategoryName"];

                    postProductSubcategory.productCategoryId = Convert.ToInt32(Request.Form["productCategoryId"]);


                    postProductSubcategory.ProductSubcategoryId = Convert.ToInt16(Request.Form["hdProductSubcategoryId"]);
                    statusCode = await addProductSubcategory(postProductSubcategory);
                    if (statusCode == "OK")
                    {
                        string parameterValue = postProductSubcategory.productCategoryId.ToString(); // replace with your parameter value
                        return RedirectToPage("subcategory", new { id = parameterValue });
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
                    postProductSubcategory.ProductSubcategoryName = Request.Form["ProductSubcategoryName"];
                    postProductSubcategory.productCategoryId =Convert.ToInt32(Request.Form["productCategoryId"]);



                    postProductSubcategory.ProductSubcategoryId = Convert.ToInt16(Request.Form["hdProductSubcategoryId"]);
                    statusCode = await updateProductSubcategory(postProductSubcategory);
                    if (statusCode == "OK")
                    {
                        string parameterValue = postProductSubcategory.productCategoryId.ToString(); // replace with your parameter value
                        return RedirectToPage("subcategory", new { id = parameterValue });
                    }
                }
                catch (Exception ex)
                {

                }

            }
            return null;
        }




        private async Task<string> addProductSubcategory(EProductSubcategory ProductSubcategory)
        {

            string apiurl = AppConfig.APIUrl;

            var json = JsonConvert.SerializeObject(ProductSubcategory);

            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "productSubcategory/add", data))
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





        private async Task<string> updateProductSubcategory(EProductSubcategory ProductSubcategory)
        {

            string apiurl = AppConfig.APIUrl;
            var json = JsonConvert.SerializeObject(ProductSubcategory);

            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "ProductSubcategory/update", data))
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