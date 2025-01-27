using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Ignyte.MOTB.Blazor.Server.Services
{
    public class ServerHostEnvironment(IWebHostEnvironment env, NavigationManager nav) : 
        IWebAssemblyHostEnvironment
    {
        public string Environment => env.EnvironmentName;
        public string BaseAddress => nav.BaseUri;
    }
}
