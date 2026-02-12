using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Customer.Users
{
    public partial class EmailResendCountdown : ComponentBase, IDisposable
    {
        [Parameter] public bool IsRateLimited { get; set; }
        [Parameter] public int RemainingCooldownSeconds { get; set; }
        [Parameter] public bool ShowChangeEmailButton { get; set; }

        private System.Timers.Timer? _countdownTimer;

        protected override void OnAfterRender(bool firstRender)
        {
            if (firstRender && IsRateLimited && RemainingCooldownSeconds > 0)
            {
                StartCountdownTimer();
            }
        }

        private void StartCountdownTimer()
        {
            _countdownTimer?.Stop();
            _countdownTimer?.Dispose();

            _countdownTimer = new System.Timers.Timer(1000);
            _countdownTimer.Elapsed += OnCountdownTick;
            _countdownTimer.AutoReset = true;
            _countdownTimer.Start();
        }

        private void OnCountdownTick(object? sender, System.Timers.ElapsedEventArgs e)
        {
            RemainingCooldownSeconds--;

            if (RemainingCooldownSeconds <= 0)
            {
                _countdownTimer?.Stop();
                IsRateLimited = false;
                InvokeAsync(StateHasChanged);
                return;
            }

            InvokeAsync(StateHasChanged);
        }

        private void OnResendClicked()
        {
            NavigationManager.NavigateTo("/customer/emailconfirmationneeded?resendEmail=true", forceLoad: true);
        }

        private void OnChangeEmailClicked()
        {
            NavigationManager.NavigateTo("/customer/emailconfirmationneeded?showChangeEmail=true", forceLoad: true);
        }

        public void Dispose()
        {
            if (_countdownTimer != null)
            {
                _countdownTimer.Elapsed -= OnCountdownTick;
                _countdownTimer.Stop();
                _countdownTimer.Dispose();
                _countdownTimer = null;
            }
        }
    }
}
