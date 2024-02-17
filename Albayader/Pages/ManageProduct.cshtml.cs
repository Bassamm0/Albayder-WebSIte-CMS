using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Text;
using Entity;
using System.Net.Http.Headers;
namespace AlbayaderWeb.Pages
{
    public class ManageProductModel : PageModel
    {
        AppConfiguration AppConfig = new AppConfiguration();
        public string? apiurl { get; set; }
        public string? uploadurl { get; set; }
        public string token { get; set; }
        public string email { get; set; }


        public EProducts? _Product = new EProducts();
        public EProducts? postProduct = new EProducts();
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
                pageTitle = "Add Product";
                editMode = false;
            }
            else if (PageActionMode == "Edit")
            {
                pageTitle = "Edit Product";
                _Product = await getProduct(id);
                editMode = true;

            }
            return null;
        }


        public async Task<EProducts> getProduct(int id)
        {

            apiurl = AppConfig.APIUrl;
            var parameters = new Dictionary<string, int>();
            parameters["id"] = id;
            var json = JsonConvert.SerializeObject(parameters);

            var data = new StringContent(json, Encoding.UTF8, "application/json");


            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "Products/getProductById", data))
                {
                    // string apiResponse = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode.ToString() == "OK")
                    {
                        string responseJson = response.Content.ReadAsStringAsync().Result;

                        _Product = JsonConvert.DeserializeObject<EProducts>(responseJson);
                        //return response.StatusCode.ToString();
                    }
                    else
                    {

                        errorMessage = response.Content.ReadAsStringAsync().Result;
                        //  return response.StatusCode.ToString();
                    }



                }
            }


            return _Product;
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
                    postProduct.productName = Request.Form["productName"];
                    postProduct.productDescription = Request.Form["productDescription"];
                    postProduct.productCode = Request.Form["productCode"];
                    postProduct.brief = Request.Form["txtbrief"];
                    postProduct.productCategoryId = Convert.ToInt32(Request.Form["ddcategory"]);
                    if (!String.IsNullOrEmpty(Request.Form["ddsubcategory"]))
                    {
                        postProduct.ProductSubcategoryId = Convert.ToInt32(Request.Form["ddsubcategory"]);

                    }
                    postProduct.supplierId = Convert.ToInt32(Request.Form["ddsupplier"]);

                    if (!String.IsNullOrEmpty(Request.Form["Price"]))
                    {
                        postProduct.Price = Convert.ToDecimal(Request.Form["Price"]);
                    }

                    postProduct.productId = Convert.ToInt16(Request.Form["hdproductId"]);
                    statusCode = await addProduct(postProduct);
                    if (statusCode == "OK")
                    {
                        return RedirectToPage("Products", null);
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
                    postProduct.productName = Request.Form["productName"];
                    postProduct.productDescription = Request.Form["productDescription"];
                    postProduct.brief = Request.Form["txtbrief"];
                    postProduct.productCode = Request.Form["productCode"];
                    postProduct.productCategoryId =Convert.ToInt32(Request.Form["ddcategory"]);
                    if (!String.IsNullOrEmpty(Request.Form["ddsubcategory"]))
                    {
                        postProduct.ProductSubcategoryId = Convert.ToInt32(Request.Form["ddsubcategory"]);

                    }
                    postProduct.supplierId =Convert.ToInt32(Request.Form["ddsupplier"]);

                    if (!String.IsNullOrEmpty(Request.Form["Price"]))
                    {
                        postProduct.Price = Convert.ToDecimal(Request.Form["Price"]);
                    }

                    postProduct.productId = Convert.ToInt16(Request.Form["hdproductId"]);
                    statusCode = await updateProduct(postProduct);
                    if (statusCode == "OK")
                    {
                        return RedirectToPage("Products", null);
                    }
                }
                catch (Exception ex)
                {

                }

            }
            return null;
        }




        private async Task<string> addProduct(EProducts Product)
        {

            string apiurl = AppConfig.APIUrl;

            var json = JsonConvert.SerializeObject(Product);

            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "Products/add", data))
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





        private async Task<string> updateProduct(EProducts Product)
        {

            string apiurl = AppConfig.APIUrl;
            var json = JsonConvert.SerializeObject(Product);

            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (var response = await httpClient.PostAsync(apiurl + "Products/update", data))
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
