using System.Security.Claims;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Customer.Users
{
    public partial class EmailConfirmationNeeded : CustomComponentBase
    {
        [SupplyParameterFromForm]
        private ChangeEmailInputModel? ChangeEmailModel { get; set; }

        [SupplyParameterFromQuery(Name = "resendEmail")]
        public bool ResendEmail { get; set; }

        [SupplyParameterFromQuery(Name = "showChangeEmail")]
        public bool ShowChangeEmailForm { get; set; }

        [SupplyParameterFromQuery(Name = "emailChanged")]
        public bool EmailChanged { get; set; }

        private string? CurrentEmail { get; set; }
        private bool IsUsernameEmailFormat { get; set; }
        private bool IsRateLimited { get; set; }
        private int RemainingCooldownSeconds { get; set; }
        private string? ErrorMessage { get; set; }

        private const int CooldownSeconds = 30;
        private const string RateLimitCacheKeyPrefix = "ResendConfirmation_";

        private ApplicationUser? _currentUser;

        protected override async Task OnInitializedAsync()
        {
            ChangeEmailModel ??= new ChangeEmailInputModel();

            var httpContext = HttpContextAccessor.HttpContext;
            if (httpContext?.User.Identity?.IsAuthenticated == true)
            {
                // Check claim first — if already confirmed, redirect without DB call
                var emailConfirmedClaim = httpContext.User.FindFirst("EmailConfirmed");
                if (emailConfirmedClaim == null || emailConfirmedClaim.Value == bool.TrueString)
                {
                    httpContext.Response.Redirect("/customer/dashboard");
                    return;
                }

                _currentUser = await UserManager.GetUserAsync(httpContext.User);
                CurrentEmail = _currentUser?.Email;
                IsUsernameEmailFormat = IsValidEmail(_currentUser?.Username);

                // If email was confirmed externally (other tab, DB, etc.), refresh cookie and redirect
                if (_currentUser?.EmailConfirmed == true)
                {
                    var updatedClaims = httpContext.User.Claims
                        .Where(c => c.Type != "EmailConfirmed")
                        .ToList();
                    updatedClaims.Add(new Claim("EmailConfirmed", bool.TrueString, ClaimValueTypes.Boolean));

                    var newIdentity = new ClaimsIdentity(updatedClaims, httpContext.User.Identity!.AuthenticationType);
                    var newPrincipal = new ClaimsPrincipal(newIdentity);

                    await httpContext.SignInAsync(
                        IdentityConstants.ApplicationScheme,
                        newPrincipal,
                        new AuthenticationProperties());

                    httpContext.Response.Redirect("/customer/dashboard");
                    return;
                }

                // Handle resend email request from interactive child component
                if (ResendEmail && _currentUser != null && !CheckRateLimit())
                {
                    SetRateLimit();
                    RemainingCooldownSeconds = CooldownSeconds;
                    IsRateLimited = true;

                    try
                    {
                        await SendConfirmationEmailToUser(_currentUser);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Error resending confirmation email for user {UserId}", _currentUser.Id);
                    }
                }

                // Check rate limit state for child component
                CheckRateLimit();
            }
        }

        /// <summary>
        /// Generates a cache key used to identify the rate limit entry for the current user.
        /// </summary>
        /// <remarks>If the current user is not set, the returned cache key does not include a user
        /// identifier. This may result in rate limits being shared across users without unique
        /// identification.</remarks>
        /// <returns>A string representing the cache key for rate limiting, which includes the current user's identifier if
        /// available.</returns>
        private string GetRateLimitCacheKey() => $"{RateLimitCacheKeyPrefix}{_currentUser?.Id}";

        /// <summary>
        /// Determines whether the rate limit is currently in effect based on the time of the last submission.
        /// </summary>
        /// <remarks>This method checks the last submission time stored in the memory cache and compares
        /// it to the defined cooldown period. If the cooldown has not expired, it updates the remaining cooldown
        /// seconds and indicates that rate limiting is active. Callers can use this method to prevent actions that
        /// should be rate-limited.</remarks>
        /// <returns>true if the rate limit is active and the cooldown period has not yet elapsed; otherwise, false.</returns>
        private bool CheckRateLimit()
        {
            var cacheKey = GetRateLimitCacheKey();
            if (MemoryCache.TryGetValue<DateTime>(cacheKey, out var lastSubmitTime))
            {
                var elapsed = DateTime.UtcNow - lastSubmitTime;
                if (elapsed.TotalSeconds < CooldownSeconds)
                {
                    RemainingCooldownSeconds = CooldownSeconds - (int)elapsed.TotalSeconds;
                    IsRateLimited = true;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Sets the rate limit by caching the current UTC time for a specified cooldown period.
        /// </summary>
        /// <remarks>This method uses a memory cache to store the rate limit, which is identified by a
        /// unique cache key. The cooldown period is defined by the `CooldownSeconds` property, and the cached value
        /// will expire after this duration.</remarks>
        private void SetRateLimit()
        {
            MemoryCache.Set(GetRateLimitCacheKey(), DateTime.UtcNow, TimeSpan.FromSeconds(CooldownSeconds));
        }


        /// <summary>
        /// Handles the process of changing the current user's email address, including validation, uniqueness checks,
        /// and initiating email confirmation.
        /// </summary>
        /// <remarks>This method verifies that the new email address is different from the current one and
        /// not already in use by another user. If the change is valid, it updates the user's email and username (if
        /// applicable), sends a confirmation email to the new address, and refreshes the authentication claims to
        /// reflect the change. If any validation fails or an error occurs, an appropriate error message is set for user
        /// feedback.</remarks>
        /// <returns></returns>
        private async Task OnChangeEmail()
        {
            ErrorMessage = null;

            if (_currentUser is null || string.IsNullOrEmpty(ChangeEmailModel?.NewEmail)) return;
            if (CheckRateLimit()) return;

            var newEmail = ChangeEmailModel.NewEmail.Trim();

            // Validate that the new email is different
            if (string.Equals(newEmail, _currentUser.Email, StringComparison.OrdinalIgnoreCase))
            {
                ErrorMessage = Localizer["Validation_EmailSameAsCurrent"].Value;
                return;
            }

            // Check email uniqueness
            var existingUser = await UserManager.FindByEmailAsync(newEmail);
            if (existingUser != null && existingUser.Id != _currentUser.Id)
            {
                ErrorMessage = Localizer["Validation_EmailAlreadyInUse"].Value;
                return;
            }

            try
            {
                // Update the user's email
                var setEmailResult = await UserManager.SetEmailAsync(_currentUser, newEmail);
                if (!setEmailResult.Succeeded)
                {
                    ErrorMessage = string.Join(", ", setEmailResult.Errors.Select(e => e.Description));
                    return;
                }

                // Update username to match email (if username was the email)
                if (IsUsernameEmailFormat)
                {
                    _currentUser.Username = newEmail;
                    await UserManager.UpdateAsync(_currentUser);
                }

                CurrentEmail = newEmail;

                // Send confirmation email to new address
                await SendConfirmationEmailToUser(_currentUser);
                SetRateLimit();

                // Refresh auth cookie with updated email claim (works in SSR context)
                var httpContext = HttpContextAccessor.HttpContext;
                if (httpContext?.User.Identity?.IsAuthenticated == true)
                {
                    var updatedClaims = httpContext.User.Claims
                        .Where(c => c.Type != "EmailConfirmed" && c.Type != ClaimTypes.Email)
                        .ToList();
                    updatedClaims.Add(new Claim("EmailConfirmed", bool.FalseString, ClaimValueTypes.Boolean));
                    updatedClaims.Add(new Claim(ClaimTypes.Email, newEmail, ClaimValueTypes.Email));

                    var newIdentity = new ClaimsIdentity(updatedClaims, httpContext.User.Identity!.AuthenticationType);
                    var newPrincipal = new ClaimsPrincipal(newIdentity);

                    await httpContext.SignInAsync(
                        IdentityConstants.ApplicationScheme,
                        newPrincipal,
                        new AuthenticationProperties());

                    // Redirect to refresh the page with updated email and show success notification
                    httpContext.Response.Redirect("/customer/emailconfirmationneeded?emailChanged=true");
                    return;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error changing email for user {UserId}", _currentUser.Id);
                ErrorMessage = Localizer["Error_General"].Value;
            }
        }


        /// <summary>
        /// Sends an email to the specified user containing a link to confirm their email address.
        /// </summary>
        /// <remarks>The confirmation email includes a unique link generated for the user. The method logs
        /// the email address to which the confirmation email is sent.</remarks>
        /// <param name="user">The user to whom the confirmation email will be sent. This parameter cannot be null.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        private async Task SendConfirmationEmailToUser(ApplicationUser user)
        {
            var code = await UserManager.GenerateEmailConfirmationTokenAsync(user);
            var callbackUrl = $"{NavigationManager.BaseUri}confirmemail?userId={user.Id}&code={Uri.EscapeDataString(code)}";

            await EmailSender.SendEmailWithTemplateAsync(
                user.Email!,
                Localizer["Email_Subject_ConfirmEmail"].Value,
                new EmailData
                {
                    ReturnURL = callbackUrl,
                    IconURL = $"{NavigationManager.BaseUri}assets/{EnvironmentPath}images/logo.png",
                });

            Logger.LogInformation("Confirmation email sent to: {Email}", user.Email);
        }

        /// <summary>
        /// Determines whether the specified email address is valid according to standard email format rules.
        /// </summary>
        /// <remarks>This method uses the System.Net.Mail.MailAddress class to validate the email address
        /// format. It returns false if the input is null, whitespace, or does not conform to standard email address
        /// formatting.</remarks>
        /// <param name="value">The email address to validate. This parameter can be null or contain only whitespace.</param>
        /// <returns>true if the value is a valid email address format; otherwise, false.</returns>
        private static bool IsValidEmail(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            try { return new System.Net.Mail.MailAddress(value).Address == value.Trim(); }
            catch { return false; }
        }

        private sealed class ChangeEmailInputModel
        {
            [Required]
            [EmailAddress]
            public string NewEmail { get; set; } = "";
        }
    }
}
