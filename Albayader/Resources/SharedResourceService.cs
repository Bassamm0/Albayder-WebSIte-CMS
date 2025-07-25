using System.Globalization;
using System.Resources;
using AlbayaderWeb.Resources;

namespace AlbayaderWeb.Services
{
    public class SharedResourceService
    {
        private readonly ResourceManager _resourceManager;
        
        public SharedResourceService()
        {
            _resourceManager = new ResourceManager(
                "AlbayaderWeb.Resources.SharedResource",
                typeof(SharedResource).Assembly);
        }

        // Regular method
        public string GetString(string key, CultureInfo? culture = null)
        {
            culture ??= CultureInfo.CurrentUICulture;
            return _resourceManager.GetString(key, culture) ?? key;
        }

        // Add this indexer to enable [] syntax
        public string this[string key] => GetString(key);
    }
}