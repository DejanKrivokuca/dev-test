using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Leaderboards
{
    public partial class ListLeaderboards
    {
        private bool _isIndividualView = true;

        private void OnViewChange(ChangeEventArgs e)
        {
            _isIndividualView = e.Value?.ToString() == "individual";
        }
    }
}
