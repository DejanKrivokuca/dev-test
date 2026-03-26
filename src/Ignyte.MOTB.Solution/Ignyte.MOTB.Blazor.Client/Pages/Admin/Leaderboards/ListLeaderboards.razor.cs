using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Leaderboards
{
    public partial class ListLeaderboards
    {
        [SupplyParameterFromQuery]
        public Guid? tournamentId { get; set; }

        private bool _isIndividualView = true;

        private void OnViewChange(ChangeEventArgs e)
        {
            _isIndividualView = e.Value?.ToString() == "individual";
        }
    }
}
