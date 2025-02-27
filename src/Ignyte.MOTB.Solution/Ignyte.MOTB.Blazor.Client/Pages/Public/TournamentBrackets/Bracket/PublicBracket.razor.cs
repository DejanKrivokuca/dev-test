namespace Ignyte.MOTB.Blazor.Client.Pages.Public.TournamentBrackets.Bracket
{
    public partial class PublicBracket : PublicBracketBase
    {
        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            await tournamentBracketService.EnsureJsLoadedAsync();
        }
    }
}
