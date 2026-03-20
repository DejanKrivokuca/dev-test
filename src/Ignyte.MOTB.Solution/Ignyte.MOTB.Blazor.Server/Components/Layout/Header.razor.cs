using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Layout
{
    public partial class Header : CustomComponentBase
    {
        [Inject]
        private SignupUrlService SignupUrlService { get; set; } = default!;

        private string _signupUrl = "/signup";

        protected override void OnInitialized()
        {
            _signupUrl = SignupUrlService.GetSignupUrl();
        }
    }
}
