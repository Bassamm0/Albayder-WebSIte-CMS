using Microsoft.AspNetCore.Mvc;

namespace AlbayaderWeb.Pages
{
    public static class FileResultExtensions
    {
        public static ObjectResult AddPageLink(this ObjectResult result, string pageLink)
        {
            result.Value = pageLink;
            return result;
        }
    }
}
