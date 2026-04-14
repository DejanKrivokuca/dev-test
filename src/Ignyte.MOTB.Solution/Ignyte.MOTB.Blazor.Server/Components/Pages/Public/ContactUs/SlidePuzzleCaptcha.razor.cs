using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.ContactUs
{
    public partial class SlidePuzzleCaptcha : ComponentBase
    {
        private const int _maxX = 280;
        private const int _tolerance = 12;

        [Parameter] public EventCallback<bool> OnVerifiedChanged { get; set; }

        private int _targetX;
        private int _pieceX;
        private bool _isVerified;

        protected override void OnInitialized()
        {
            GenerateTarget();
        }

        private void GenerateTarget()
        {
            // Random target between 15% and 95% of track width — must be far enough
            // from the starting position (0) that it can't be solved by accident.
            _targetX = Random.Shared.Next((int)(_maxX * 0.15), (int)(_maxX * 0.95));
        }

        private async Task OnRangeChanged(ChangeEventArgs e)
        {
            if (_isVerified) return;

            if (!int.TryParse(e.Value?.ToString(), out var value))
                return;

            _pieceX = value;

            if (Math.Abs(_pieceX - _targetX) <= _tolerance)
            {
                _pieceX = _targetX; // snap into the slot
                _isVerified = true;
                await OnVerifiedChanged.InvokeAsync(true);
            }
            else
            {
                // Wrong spot — snap back and regenerate
                _pieceX = 0;
                GenerateTarget();
                if (_isVerified)
                {
                    _isVerified = false;
                    await OnVerifiedChanged.InvokeAsync(false);
                }
            }
        }

        public async Task ResetAsync()
        {
            _pieceX = 0;
            _isVerified = false;
            GenerateTarget();
            await OnVerifiedChanged.InvokeAsync(false);
            StateHasChanged();
        }
    }
}
