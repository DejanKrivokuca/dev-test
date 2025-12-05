using Ignyte.MOTB.RazorComponents.SharedClasses;
using System.Reflection;

namespace Ignyte.MOTB.Blazor.Server.Components
{
    public partial class App : CustomComponentBase
    {
        private string applicationVersion = string.Empty;

        protected override void OnInitialized()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var versionAttribute = assembly.GetCustomAttribute<AssemblyFileVersionAttribute>();
            applicationVersion = (versionAttribute?.Version ?? "Unknown").Replace(".", string.Empty);
        }
    }
}
