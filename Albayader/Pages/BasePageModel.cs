// In /Pages/BasePageModel.cs
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class BasePageModel : PageModel
{
    [HttpPost]
    public IActionResult OnPostSetLanguage(string culture, string returnUrl)
    {
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { 
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true 
            }
        );

        return LocalRedirect(returnUrl);
    }
}