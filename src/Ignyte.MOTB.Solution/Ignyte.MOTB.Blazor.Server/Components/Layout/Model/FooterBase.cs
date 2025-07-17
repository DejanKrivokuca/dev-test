using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using System.Reflection;

namespace Ignyte.MOTB.Blazor.Server.Components.Layout.Model
{
    public class FooterBase : CustomComponentBase
    {

        public string ApplicationVersion = string.Empty;
        public string ApplicationYear = string.Empty;

        protected override void OnInitialized()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var versionAttribute = assembly.GetCustomAttribute<AssemblyFileVersionAttribute>();
            ApplicationVersion = versionAttribute?.Version ?? "Unknown";
            ApplicationYear = DateTime.Now.Year.ToString();
        }
    }
}
