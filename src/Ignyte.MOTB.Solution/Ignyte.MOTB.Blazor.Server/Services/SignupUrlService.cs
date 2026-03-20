using Microsoft.AspNetCore.WebUtilities;

namespace Ignyte.MOTB.Blazor.Server.Services
{
    public class SignupUrlService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SignupUrlService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetSignupUrl()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null && httpContext.Request.Query.TryGetValue("ReturnUrl", out var returnUrlValues))
            {
                var returnUrl = returnUrlValues.FirstOrDefault();
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    var query = returnUrl.Contains('?') ? returnUrl[returnUrl.IndexOf('?')..] : "";
                    var queryParams = QueryHelpers.ParseQuery(query);
                    if (queryParams.TryGetValue("joinGroupId", out var joinGroupIdValue))
                    {
                        return $"/signup?joinGroupId={joinGroupIdValue}";
                    }
                }
            }

            return "/signup";
        }
    }
}
