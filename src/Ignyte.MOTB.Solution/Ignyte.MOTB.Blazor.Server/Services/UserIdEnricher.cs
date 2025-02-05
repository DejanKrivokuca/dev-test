using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;
using System.Security.Claims;

namespace Ignyte.MOTB.Blazor.Server.Services
{
    public class UserIdEnricher : ILogEventEnricher
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserIdEnricher(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? UserConstantsClass.Anonymous;
            var userIdProperty = propertyFactory.CreateProperty(UserConstantsClass.UserId, userId);
            logEvent.AddPropertyIfAbsent(userIdProperty);
        }
    }
}


