using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class ForgotPassword : CustomComponentBase
    {
        [SupplyParameterFromForm]
        private InputModel? Input { get; set; }

        protected override void OnInitialized() => Input ??= new();

        private async Task OnValidSubmitAsync()
        {
            var user = await UserManager.FindByEmailAsync(Input!.Email);
            if (user is null || !(await UserManager.IsEmailConfirmedAsync(user)))
            {
                // Don't reveal that the user does not exist or is not confirmed
                RedirectManager.RedirectTo("ForgotPasswordConfirmation");
            }

            // For more information on how to enable account confirmation and password reset please
            // visit https://go.microsoft.com/fwlink/?LinkID=532713
            var code = await UserManager.GeneratePasswordResetTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = NavigationManager.GetUriWithQueryParameters(
                NavigationManager.ToAbsoluteUri("ResetPassword").AbsoluteUri,
                new Dictionary<string, object?> { ["code"] = code });

            // await EmailSender.SendPasswordResetLinkAsync(user, Input.Email, HtmlEncoder.Default.Encode(callbackUrl));
            // await EmailSender.SendEmailAsync(Input.Email, "Reset Your password", $"Please reset your password by <a href='{callbackUrl}'>clicking here</a>.");

            // Send email
            await EmailSender.SendResetEmailWithTemplateAsync(user.Email,
                "MOTB - Reset Your password", new EmailData
                {
                    ReturnURL = callbackUrl,
                    IconURL = $"{NavigationManager.BaseUri}assets/{EnvironmentPath}images/logo.png",
                });


            RedirectManager.RedirectTo("ForgotPasswordConfirmation");
        }

        private sealed class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = "";
        }
    }
}
