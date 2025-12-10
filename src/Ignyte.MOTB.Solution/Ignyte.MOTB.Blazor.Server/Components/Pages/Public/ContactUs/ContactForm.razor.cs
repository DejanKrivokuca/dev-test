using Ignyte.MOTB.Blazor.Server.Services.ContactUs;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.ContactUs
{
    public partial class ContactForm : ComponentBase
    {
        [Parameter] public CustomComponentBase.MOTBEnvironment Environment { get; set; } = CustomComponentBase.MOTBEnvironment.Motb;
        private ContactModel ContactModelData { get; set; } = new();
        private bool _isSubmitting = false;
        private string _submitMessage = string.Empty;
        private bool _isSuccess = false;

        private async Task HandleSubmit()
        {
            _isSubmitting = true;
            _submitMessage = string.Empty;
            StateHasChanged();
            await Task.Yield(); // prikaži "SENDING..." odmah

            try
            {
                var result = await EmailService.SendContactFormEmailAsync(ContactModelData);

                if (result.Success)
                {
                    _isSuccess = true;
                    _submitMessage = "Your message has been sent successfully! We'll get back to you soon.";
                    ContactModelData = new ContactModel(); // reset forme
                }
                else
                {
                    _isSuccess = false;
                    _submitMessage = result.ErrorMessage ?? "Failed to send message. Please try again.";
                }
            }
            catch (Exception ex)
            {
                _isSuccess = false;
                _submitMessage = "An unexpected error occurred. Please try again later.";
                Logger.LogError("Contact form error: {ExceptionObject}", ex.Message);
            }
            finally
            {
                _isSubmitting = false;
                StateHasChanged();
            }
        }
    }
}
