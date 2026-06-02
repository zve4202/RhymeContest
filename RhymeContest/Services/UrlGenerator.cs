using System.Web;

namespace RhymeContest
{
    public static class UrlGenerator
    {
        public const string ToggleSidebarName = "toggledSidebar";
        public static string GetUrl(string baseUrl, bool toggledSidebar)
        {
            if (baseUrl.StartsWith("/Account", StringComparison.OrdinalIgnoreCase))
                return baseUrl;

            return $"{baseUrl}?{ToggleSidebarName}={toggledSidebar}";
        }
        public static string GetUrl(bool toggledSidebar, string returnUrl)
        {
            var baseUriBuilder = new UriBuilder(returnUrl);
            var query = HttpUtility.ParseQueryString(baseUriBuilder.Query);
            var baseUrl = baseUriBuilder.Fragment + baseUriBuilder.Host + baseUriBuilder.Path;

            return $"{baseUrl}?{ToggleSidebarName}={toggledSidebar}&{query}";
        }
    }
}