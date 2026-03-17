using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.EntryView
{
    public partial class EntryViewRandomPick : ComponentBase
    {
        [Parameter] public Entry Entry { get; set; } = default!;
        [Parameter] public Tournament? Tournament { get; set; }
        [Parameter] public CustomComponentBase.MOTBBracketGenerationMode BracketGenerationMode { get; set; }

        private Tournament? _tournament;
        private TournamentToTeam? _selectedTeam;

        private bool _dataLoaded;

        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();

            if (_dataLoaded || Tournament == null) return;

            _tournament = Tournament;
            _dataLoaded = true;

            var tournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(_tournament.Key)).ToList();
            _selectedTeam = tournamentToTeams.FirstOrDefault(t => t.TTeamKey == Entry.TTeamKey);
        }
    }
}
