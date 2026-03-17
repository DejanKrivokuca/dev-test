using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.FantasyEntries;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Microsoft.AspNetCore.Components;
using System.Linq;
using Constants = Ignyte.MOTB.RazorComponents.SharedClasses.Constants;
using iSolModels = iSolutions.TournamentBracket.Models;
using iSolSharedClasses = iSolutions.TournamentBracket.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.EntryView
{
    public partial class EntryViewTraditionalHtml : ComponentBase
    {
        [Parameter] public Entry Entry { get; set; } = default!;
        [Parameter] public Tournament? Tournament { get; set; }

        iSolSharedClasses.BracketData? CurrentBracketData;

        private Tournament? _tournament;
        private bool _dataLoaded;
        private List<TournamentToTeam> _selectedTeams = [];

        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();

            if (_dataLoaded || Tournament == null) return;

            _tournament = Tournament;
            _dataLoaded = true;

            var tournamentTeams = await tournamentToTeamListPortal.FetchAsync(_tournament.Key);

            if (Entry.TBracketKey != null)
            {
                // Traditional entry: load entry bracket games + master games for comparison
                var games = (await gameListPortal.FetchAsync(Entry.TBracketKey.Value)).ToList();
                var masterBracketGames = (await gameListPortal.FetchAsync(_tournament.MasterTBracketKey)).ToList();

                CurrentBracketData = new iSolSharedClasses.BracketData()
                {
                    BracketKey = Entry.TBracketKey.Value,
                    BracketType = iSolSharedClasses.BracketSizeToType.GetBracketType(_tournament.BracketSize),
                    ShowTeamRecords = _tournament.OfficialTraditionalTournamentShowTeamRecords,
                    Games = games.Select(g =>
                    {
                        var masterGame = masterBracketGames.FirstOrDefault(mg =>
                            mg.RoundNumber == g.RoundNumber && mg.GameNumber == g.GameNumber);
                        return new iSolModels.Game()
                        {
                            Key = g.Key ?? Guid.Empty,
                            Team1TTeamKey = g.Team1TTeamKey,
                            Team2TTeamKey = g.Team2TTeamKey,
                            Team1PreviousTGameKey = g.Team1PreviousTGameKey,
                            Team2PreviousTGameKey = g.Team2PreviousTGameKey,
                            WinnerTTeamKey = g.WinnerTTeamKey,
                            Team1Score = masterGame?.Team1Score,
                            Team2Score = masterGame?.Team2Score,
                            RoundNumber = g.RoundNumber,
                            GameNumber = g.GameNumber,
                            MasterBracketWinnerTTeamKey = masterGame?.WinnerTTeamKey ?? Guid.Empty,
                            ShowScores = (g.WinnerTTeamKey != null)
                                         && (g.Team1TTeamKey == masterGame?.Team1TTeamKey)
                                         && (g.Team2TTeamKey == masterGame?.Team2TTeamKey)
                        };
                    }).ToList(),
                    Teams = tournamentTeams.Select(tt => new iSolModels.Team()
                    {
                        Key = tt.TTeamKey,
                        Name = tt.TeamName,
                        ShortName = tt.TeamShortName,
                        Seed = tt.Seed,
                        OverallRecord = tt.OverallRecord,
                        ConferenceRecord = tt.ConferenceRecord,
                        Icon = UrlService.GetTeamLogoUrl(tt.TeamIcon)
                    }).ToList()
                };
            }
            else
            {
                // Fantasy/RandomPick: show master tournament bracket (actual results)
                var games = (await gameListPortal.FetchAsync(_tournament.MasterTBracketKey)).ToList();
                var draftedTeamKeys = await LoadDraftedTeamKeysAsync(tournamentTeams);

                CurrentBracketData = new iSolSharedClasses.BracketData()
                {
                    BracketKey = _tournament.MasterTBracketKey,
                    BracketType = iSolSharedClasses.BracketSizeToType.GetBracketType(_tournament.BracketSize),
                    ShowTeamRecords = _tournament.OfficialTraditionalTournamentShowTeamRecords,
                    Games = games.Select(g => new iSolModels.Game()
                    {
                        Key = g.Key ?? Guid.Empty,
                        Team1TTeamKey = g.Team1TTeamKey,
                        Team2TTeamKey = g.Team2TTeamKey,
                        Team1PreviousTGameKey = g.Team1PreviousTGameKey,
                        Team2PreviousTGameKey = g.Team2PreviousTGameKey,
                        WinnerTTeamKey = GetWinnerKey(g, draftedTeamKeys),
                        Team1Score = g.Team1Score,
                        Team2Score = g.Team2Score,
                        RoundNumber = g.RoundNumber,
                        GameNumber = g.GameNumber,
                        ShowScores = g.WinnerTTeamKey != null,
                        MasterBracketWinnerTTeamKey = GetMasterWinnerKey(g, draftedTeamKeys),

                    }).ToList(),
                    Teams = tournamentTeams.Select(tt => new iSolModels.Team()
                    {
                        Key = tt.TTeamKey,
                        Name = tt.TeamName,
                        ShortName = tt.TeamShortName,
                        Seed = tt.Seed,
                        OverallRecord = tt.OverallRecord,
                        ConferenceRecord = tt.ConferenceRecord,
                        Icon = UrlService.GetTeamLogoUrl(tt.TeamIcon)
                    }).ToList()
                };
            }
        }

        /// <summary>
        /// Returns the master bracket winner for display only when at least one of the
        /// game's teams was drafted/selected by the entry. Hides results for games
        /// that don't involve any of the user's teams.
        /// </summary>
        private Guid? GetMasterWinnerKey(Game game, List<Guid> draftedTeamKeys)
        {

            var result = null as Guid?;
            if ((draftedTeamKeys.Contains(game.Team1TTeamKey ?? Guid.Empty)) || (draftedTeamKeys.Contains(game.Team2TTeamKey ?? Guid.Empty)))
            {
                // One of teams drafted is game winner - show actual winner
                result = game.WinnerTTeamKey;
            }
            else
            {
                result = null;
            }


            return result;
        }
        /// <summary>
        /// Determines the displayed winner for a Fantasy/RandomPick bracket game.
        /// If both teams are drafted, shows the actual winner. If only one team is
        /// drafted, that team is shown as the winner (auto-advance). If neither team
        /// is drafted, falls back to the actual master bracket winner.
        /// </summary>
        private Guid? GetWinnerKey(Game game, List<Guid> draftedTeamKeys)
        {
            var result = null as Guid?;
            if ((draftedTeamKeys.Contains(game.Team1TTeamKey ?? Guid.Empty)) && (draftedTeamKeys.Contains(game.Team2TTeamKey ?? Guid.Empty)))
            {
                // Both teams drafted - show actual winner
                result = game.WinnerTTeamKey;
            }
            else if (draftedTeamKeys.Contains(game.Team1TTeamKey ?? Guid.Empty))
            {
                result = game.Team1TTeamKey;
            }
            else if (draftedTeamKeys.Contains(game.Team2TTeamKey ?? Guid.Empty))
            {
                result = game.Team2TTeamKey;
            }
            else
            {
                result = game.WinnerTTeamKey;
            }


            return result;
        }

        /// <summary>
        /// Loads the team keys that were drafted or selected for this entry.
        /// For RandomPick entries, returns the single selected team key.
        /// For Fantasy entries, fetches the full drafted team list via the data portal.
        /// </summary>
        private async Task<List<Guid>> LoadDraftedTeamKeysAsync(TournamentToTeamList tournamentTeams)
        {
            var result = new List<Guid>();
            // Load selected teams for Fantasy/RandomPick
            if (Entry.TTeamKey != null)
            {
                // RandomPick: single selected team
                var selectedTeam = tournamentTeams.FirstOrDefault(t => t.TTeamKey == Entry.TTeamKey);
                if (selectedTeam != null)
                {
                    result.Add(selectedTeam.TTeamKey);
                }
            }
            else
            {
                // Fantasy: load drafted team list
                var fantasyEntry = await fantasyEntryPortal.FetchAsync(Entry.Key);
                if (fantasyEntry != null)
                {
                    var selectedKeys = fantasyEntry.FantasyDraftedTeamList.Select(x => x.TeamKey).ToList();
                    result.AddRange(selectedKeys);
                }
            }

            return result;
        }

        string GetCssUpdate(iSolSharedClasses.BracketData bracketData)
        {
            var result = string.Empty;
            switch (bracketData.BracketType)
            {
                case iSolSharedClasses.BracketTypeEnum.Teams64:
                case iSolSharedClasses.BracketTypeEnum.Teams128:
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
