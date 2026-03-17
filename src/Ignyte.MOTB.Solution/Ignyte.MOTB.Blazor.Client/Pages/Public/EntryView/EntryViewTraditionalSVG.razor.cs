using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.RazorComponents;
using BracketDto = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.EntryView
{
    public partial class EntryViewTraditionalSVG : ComponentBase
    {
        [Parameter] public Entry Entry { get; set; } = default!;
        [Parameter] public Tournament? Tournament { get; set; }

        BracketDto.BracketData? CurrentBracketData;

        private Tournament? _tournament;
        private bool _dataLoaded;

        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();

            if (_dataLoaded || Tournament == null) return;

            _tournament = Tournament;
            _dataLoaded = true;

            var tournamentTeams = await tournamentToTeamListPortal.FetchAsync(_tournament.Key);

            if (Entry.TBracketKey != null)
            {
                // Traditional entry: load entry bracket games
                var games = (await gameListPortal.FetchAsync(Entry.TBracketKey.Value)).ToList();

                var filler = new BracketGameDBFiller(gameListPortal, gameListVM, gamePortal, gameVM);
                await filler.CheckAndAddNonexistentGamesInDb(_tournament.MasterTBracketKey, BracketDto.BracketService.GetBracketType(_tournament.BracketSize));

                CurrentBracketData = new BracketDto.BracketData()
                {
                    BracketKey = Entry.TBracketKey.Value,
                    BracketType = BracketDto.BracketService.GetBracketType(_tournament.BracketSize),
                    ShowTeamRecords = _tournament.OfficialTraditionalTournamentShowTeamRecords,
                    Games = games.Select(g => new BracketDto.Game()
                    {
                        Key = g.Key ?? Guid.Empty,
                        Team1TTeamKey = g.Team1TTeamKey,
                        Team2TTeamKey = g.Team2TTeamKey,
                        Team1PreviousTGameKey = g.Team1PreviousTGameKey,
                        Team2PreviousTGameKey = g.Team2PreviousTGameKey,
                        WinnerTTeamKey = g.WinnerTTeamKey,
                        Team1Score = g.Team1Score,
                        Team2Score = g.Team2Score,
                        RoundNumber = g.RoundNumber,
                        GameNumber = g.GameNumber
                    }).ToList(),
                    Teams = tournamentTeams.Select(tt => new BracketDto.Team()
                    {
                        Key = tt.TTeamKey,
                        Name = tt.TeamName,
                        ShortName = tt.TeamShortName,
                        Seed = tt.Seed,
                        OverallRecord = tt.OverallRecord,
                        ConferenceRecord = tt.ConferenceRecord
                    }).ToList()
                };
            }
            else
            {
                // Fantasy/RandomPick: show master tournament bracket (actual results)
                var games = (await gameListPortal.FetchAsync(_tournament.MasterTBracketKey)).ToList();

                var filler = new BracketGameDBFiller(gameListPortal, gameListVM, gamePortal, gameVM);
                await filler.CheckAndAddNonexistentGamesInDb(_tournament.MasterTBracketKey, BracketDto.BracketService.GetBracketType(_tournament.BracketSize));

                CurrentBracketData = new BracketDto.BracketData()
                {
                    BracketKey = _tournament.MasterTBracketKey,
                    BracketType = BracketDto.BracketService.GetBracketType(_tournament.BracketSize),
                    ShowTeamRecords = _tournament.OfficialTraditionalTournamentShowTeamRecords,
                    Games = games.Select(g => new BracketDto.Game()
                    {
                        Key = g.Key ?? Guid.Empty,
                        Team1TTeamKey = g.Team1TTeamKey,
                        Team2TTeamKey = g.Team2TTeamKey,
                        Team1PreviousTGameKey = g.Team1PreviousTGameKey,
                        Team2PreviousTGameKey = g.Team2PreviousTGameKey,
                        WinnerTTeamKey = g.WinnerTTeamKey,
                        Team1Score = g.Team1Score,
                        Team2Score = g.Team2Score,
                        RoundNumber = g.RoundNumber,
                        GameNumber = g.GameNumber
                    }).ToList(),
                    Teams = tournamentTeams.Select(tt => new BracketDto.Team()
                    {
                        Key = tt.TTeamKey,
                        Name = tt.TeamName,
                        ShortName = tt.TeamShortName,
                        Seed = tt.Seed,
                        OverallRecord = tt.OverallRecord,
                        ConferenceRecord = tt.ConferenceRecord
                    }).ToList()
                };
            }
        }

        string GetCssUpdate(BracketDto.BracketData bracketData)
        {
            var result = string.Empty;
            switch (bracketData.BracketType)
            {
                case BracketDto.BracketTypeEnum.Teams64:
                case BracketDto.BracketTypeEnum.Teams128:
                    result = "tournamentbracket-bracket-scrollable-64";
                    break;
                default:
                    result = "tournamentbracket-bracket-scrollable-down-lg";
                    break;
            }
            return result;
        }

        private int GetBracketSize()
        {
            return _tournament?.BracketSize ?? 0;
        }
    }
}
