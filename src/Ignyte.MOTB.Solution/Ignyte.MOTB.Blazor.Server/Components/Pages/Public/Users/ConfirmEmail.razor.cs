using System.Security.Claims;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class ConfirmEmail : CustomComponentBase
    {
        [SupplyParameterFromForm]
        private InputModel? Input { get; set; }

        private ConfirmationStatus _status = ConfirmationStatus.Pending;
        private string? _userEmail;
        private string? _currentUserId;
        private Guid? _joinGroupId;

        private bool ShowSuccessMessage { get; set; }
        private bool IsRateLimited { get; set; }
        private int RemainingCooldownSeconds { get; set; }

        private const int CooldownSeconds = 30;
        private const string RateLimitCacheKeyPrefix = "ResendConfirmation_";

        /// <summary>
        /// Gets the redirect URL after successful email confirmation.
        /// If user was invited to a group, redirects to the group page.
        /// If user is authenticated, redirects to the dashboard.
        /// Otherwise, redirects to login.
        /// </summary>
        private string GetPostConfirmationUrl()
        {
            if (_joinGroupId.HasValue)
            {
                return $"/customer/editgroup/{_joinGroupId.Value}";
            }

            var httpContext = HttpContextAccessor?.HttpContext;
            if (httpContext?.User.Identity?.IsAuthenticated == true)
            {
                return "/customer/dashboard";
            }

            return "/login";
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            Input ??= new InputModel();

            var uri = NavigationManager.ToAbsoluteUri(NavigationManager.Uri);
            var query = QueryHelpers.ParseQuery(uri.Query);

            // Check for joinGroupId from group invitation flow
            if (query.TryGetValue("joinGroupId", out var joinGroupIdValue) && Guid.TryParse(joinGroupIdValue, out var joinGroupId))
            {
                _joinGroupId = joinGroupId;
            }

            if (query.TryGetValue("userId", out var userId) && query.TryGetValue("code", out var code))
            {
                if (userId.IsNullOrEmpty())
                {
                    _status = ConfirmationStatus.Error;
                    Logger.LogError("Email confirmation error. UserId is Null Or Empty in Uri");
                }
                else
                {
                    _currentUserId = userId!;
                    var user = await UserManager.FindByIdAsync(userId!);
                    if (user != null)
                    {
                        _userEmail = user.Email;
                        Input.Email = _userEmail ?? "";

                        if (code.IsNullOrEmpty())
                        {
                            _status = ConfirmationStatus.Error;
                            Logger.LogError("Email confirmation error. User for {UserId} exist in UserManager, but Code is Null Or Empty in Uri", userId!);
                        }
                        else
                        {
                            var result = await UserManager.ConfirmEmailAsync(user, code!);
                            if (result.Succeeded)
                            {
                                _status = ConfirmationStatus.Success;
                                Logger.LogInformation("Email confirmation succeeded for {UserId}", userId!);

                                // Refresh auth cookie with updated EmailConfirmed claim
                                var httpContext = HttpContextAccessor?.HttpContext;
                                if (httpContext?.User.Identity?.IsAuthenticated == true)
                                {
                                    var updatedClaims = httpContext.User.Claims
                                        .Where(c => c.Type != "EmailConfirmed")
                                        .ToList();
                                    updatedClaims.Add(new Claim("EmailConfirmed", bool.TrueString, ClaimValueTypes.Boolean));

                                    var newIdentity = new ClaimsIdentity(updatedClaims, httpContext.User.Identity.AuthenticationType);
                                    var newPrincipal = new ClaimsPrincipal(newIdentity);

                                    await httpContext.SignInAsync(
                                        IdentityConstants.ApplicationScheme,
                                        newPrincipal,
                                        new AuthenticationProperties());
                                }
                            }
                            else
                            {
                                _status = ConfirmationStatus.ErrorWrongConfirmationCode;
                                var errors = result.Errors?.Select(e => new { e.Code, e.Description }).ToArray() ?? Array.Empty<object>();
                                Logger.LogError("Email confirmation error. UserManager unable to confirm email for {UserId}. Errors: {@ConfirmationErrors}", userId!, errors);
                            }
                        }
                    }
                    else
                    {
                        _status = ConfirmationStatus.ErrorNonExistingUser;
                        Logger.LogError("Email confirmation error. User for {UserID} does not exist in UserManager", userId!);
                    }
                }
            }
            else
            {
                _status = ConfirmationStatus.Error;
                Logger.LogError("Email confirmation error. unable to get either userId or code from Uri");
            }
        }

        private string GetRateLimitCacheKey(string email) => $"{RateLimitCacheKeyPrefix}{email.ToLowerInvariant()}";

        private bool ShowConfirmation => Input?.Step == "confirm";

        private async Task OnSubmit()
        {
            if (Input!.Step == "confirm")
            {
                ShowSuccessMessage = false;
                return;
            }

            if (Input.Step == "change")
            {
                var email = Input.Email;
                Input = new InputModel { Email = email, Step = "" };
                return;
            }

            if (Input.Step == "send")
            {
                await SendConfirmationEmail();
            }
        }

        private async Task SendConfirmationEmail()
        {
            var email = Input?.Email ?? "";
            var cacheKey = GetRateLimitCacheKey(email);

            if (MemoryCache.TryGetValue<DateTime>(cacheKey, out var lastSubmitTime))
            {
                var elapsed = DateTime.UtcNow - lastSubmitTime;
                if (elapsed.TotalSeconds < CooldownSeconds)
                {
                    RemainingCooldownSeconds = CooldownSeconds - (int)elapsed.TotalSeconds;
                    IsRateLimited = true;
                    Input!.Step = "confirm";
                    return;
                }
            }

            IsRateLimited = false;
            ShowSuccessMessage = false;

            MemoryCache.Set(cacheKey, DateTime.UtcNow, TimeSpan.FromSeconds(CooldownSeconds));

            try
            {
                Logger.LogInformation("Resend confirmation email requested for: {Email}", email);

                var user = await UserManager.FindByEmailAsync(email);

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
                    Logger.LogInformation("Resend confirmation email: no action taken for {Email} (user not found or already confirmed)", email);
                }

                ShowSuccessMessage = true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error resending confirmation email for: {Email}", email);
                ShowSuccessMessage = true;
            }
            finally
            {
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

        private enum ConfirmationStatus
        {
            Pending,
            Success,
            Error,
            ErrorWrongConfirmationCode,
            ErrorNonExistingUser
        }
    }
}
