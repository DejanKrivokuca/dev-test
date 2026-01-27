using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Caching.Memory;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class EmailConfirmationNeeded : CustomComponentBase
    {
        [SupplyParameterFromForm]
        private InputModel? Input { get; set; }

        private bool ShowSuccessMessage { get; set; }
        private bool IsRateLimited { get; set; }
        private int RemainingCooldownSeconds { get; set; }

        private const int CooldownSeconds = 30;
        private const string RateLimitCacheKeyPrefix = "ResendConfirmation_";

        protected override void OnInitialized()
        {
            Input ??= new();
        }

        private string GetRateLimitCacheKey(string email) => $"{RateLimitCacheKeyPrefix}{email.ToLowerInvariant()}";

        private bool ShowConfirmation => Input?.Step == "confirm";

        private async Task OnSubmit()
        {
            // Handle "confirm" action - show confirmation screen
            if (Input!.Step == "confirm")
            {
                ShowSuccessMessage = false;
                // Step stays "confirm" to show confirmation UI
                return;
            }

            // Handle "change" action - go back to email input
            if (Input.Step == "change")
            {
                // Keep the email but reset step
                var email = Input.Email;
                Input = new InputModel { Email = email, Step = "" };
                return;
            }

            // Handle "send" action
            if (Input.Step == "send")
            {
                await SendConfirmationEmail();
            }
        }

        private async Task SendConfirmationEmail()
        {
            var email = Input?.Email ?? "";
            var cacheKey = GetRateLimitCacheKey(email);

            // Check rate limiting using server-side cache
            if (MemoryCache.TryGetValue<DateTime>(cacheKey, out var lastSubmitTime))
            {
                var elapsed = DateTime.UtcNow - lastSubmitTime;
                if (elapsed.TotalSeconds < CooldownSeconds)
                {
                    RemainingCooldownSeconds = CooldownSeconds - (int)elapsed.TotalSeconds;
                    IsRateLimited = true;
                    Input!.Step = "confirm"; // Stay on confirmation
                    return;
                }
            }

            IsRateLimited = false;
            ShowSuccessMessage = false;

            // Set rate limit in cache IMMEDIATELY to prevent race conditions
            MemoryCache.Set(cacheKey, DateTime.UtcNow, TimeSpan.FromSeconds(CooldownSeconds));

            try
            {
                Logger.LogInformation("Resend confirmation email requested for: {Email}", email);

                var user = await UserManager.FindByEmailAsync(email);

                // Only send email if user exists AND email is not yet confirmed
                // Security: Don't reveal whether user exists or email status
                if (user is not null && !await UserManager.IsEmailConfirmedAsync(user))
                {
                    var code = await UserManager.GenerateEmailConfirmationTokenAsync(user);
                    var callbackUrl = $"{NavigationManager.BaseUri}confirmemail?userId={user.Id}&code={Uri.EscapeDataString(code)}";

                    await EmailSender.SendEmailWithTemplateAsync(
                        user.Email!,
                        "MOTB - Please confirm your email",
                        new EmailData
                        {
                            ReturnURL = callbackUrl,
                            IconURL = $"{NavigationManager.BaseUri}assets/{EnvironmentPath}images/logo.png",
                        });

                    Logger.LogInformation("Confirmation email resent to: {Email}", email);
                }
                else
                {
                    // Log for audit but don't reveal to user
                    Logger.LogInformation("Resend confirmation email: no action taken for {Email} (user not found or already confirmed)", email);
                }

                // Always show success message to prevent user enumeration
                ShowSuccessMessage = true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error resending confirmation email for: {Email}", email);
                // Still show success to prevent enumeration
                ShowSuccessMessage = true;
            }
            finally
            {
                // Reset form for next attempt
                Input = new InputModel();
            }
        }

        private sealed class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = "";

            public string Step { get; set; } = "";
        }
    }
}
