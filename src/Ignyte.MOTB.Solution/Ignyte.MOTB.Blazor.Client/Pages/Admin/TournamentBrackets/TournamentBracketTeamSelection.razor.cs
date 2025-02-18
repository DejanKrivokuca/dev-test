using Ignyte.MOTB.BusinessLayer.Teams;
using Ignyte.AddressDataTree;
using Ignyte.TournamentBracket;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.BusinessLayer.Games;
using Telerik.Blazor.Components;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.TournamentBracket.PageBases;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.MOTB.RazorComponents.TournamentBracket;
using Microsoft.AspNetCore.Components;
using Ignyte.TournamentBracket.Blazor;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets
{
    public partial class TournamentBracketTeamSelection : TournamentBracketPageWithDropdownListBase
    {
        List<Team> teams { get; set; } = new List<Team>();
        public TelerikNotification? NotificationReference { get; set; }
        string massage { get; set; } = "";

        public TournamentBracketTeamSelection()
        {
            isSetNullTeamsByRoundPattern = true;
        }

        protected override async Task OnInitializedAsync() 
        {
            await base.OnInitializedAsync();

            EventsCallbacks.Add(TeamBoxCallbacksEnum.OnTeamBoxClicked, EventCallback.Factory.Create<object?>(this, (object? arg) => OpenDropDownList((BoxClickArgs)arg!)));

            foreach (TournamentToTeam tournamentToTeam in tournamentVM.Model.TournamentToTeamItems)
            {
                await teamVM.RefreshAsync(() => teamPortal.FetchAsync(tournamentToTeam.TTeamKey));

                teams.Add(teamVM.Model.Clone());
            }
        }

        void SelectTeamInDropdown(Team team)
        {
            tournamentCell!.GetRound(selectedAddress![0]).GetGame(selectedAddress[1]).SetChildCell(selectedAddress[2], DbTeamToTeamCell(team, Get_TournamentToTeam_By_TTeamKey_FromList((Guid)team.Key!)));
            ClearRepeatingTeamsInRounds(teamSelectionRoundsCount, team.Name, selectedAddress);

            selectedAddress = null;
            isDropdownOpen = false;

            StateHasChanged();
        }

        void ClearRepeatingTeamsInRounds(int roundsCount, string teamName, Address newAddressOfTeam)
        {
            for (int r = 0; r < tournamentCell!.ChildCells.Count; r++)
            { 
                for (int g = 0; g < tournamentCell!.GetRound(r).ChildCells.Count; g++)
                {
                    if (!tournamentCell.GetRound(r).ChildCells[g].IsHierarchyCellNullable())
                    {
                        for (int t = 0; t < tournamentCell.GetRound(r).GetGame(g).ChildCells.Count; t++)
                        {
                            if (!tournamentCell.GetRound(r).GetGame(g).ChildCells[t].IsHierarchyCellNullable())
                            {
                                if (!Address.IsAddressesMatch(tournamentCell.GetRound(r).GetGame(g).GetTeam(t).RequestMyAddress(), selectedAddress!))
                                {
                                    if (tournamentCell.GetRound(r).GetGame(g).GetTeam(t).Data!.TeamName == teamName)
                                    {
                                        tournamentCell.GetRound(r).GetGame(g).SetChildCell(t, new TeamCell(new BracketTeamData()));
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        protected override async Task FillTournamentFormDb()
        {
            for (int i = 0; i < teamSelectionRoundsCount; i++)
            {
                FillRoundEmptyTeams(i);

                await FillEmptyTeamsOfRound(i);
            }
        }

        protected void FillRoundEmptyTeams(int roundIndex)
        {
            List<int?> roundPattern = pattern![roundIndex];

            for (int g = 0; g < tournamentCell!.GetRound(roundIndex).ChildCells.Count; g++)
            {
                if (roundPattern[g] != null)
                {
                    if (roundPattern[g] == 0 || roundPattern[g] == 2)
                    {
                        tournamentCell.GetRound(roundIndex).GetGame(g).SetChildCell(0, new TeamCell(new BracketTeamData()));
                    }

                    if (roundPattern[g] == 1 || roundPattern[g] == 2)
                    {
                        tournamentCell.GetRound(roundIndex).GetGame(g).SetChildCell(1, new TeamCell(new BracketTeamData()));
                    }

                }
                else
                {
                    tournamentCell.GetRound(roundIndex).SetChildCell(g, new NullableHierarchyCell());
                }

            }
        }

        protected async Task FillEmptyTeamsOfRound(int roundIndex)
        {
            // Game list prepearing
            List<Game> dbGamesOfRound = gamesListVM.Model.ToList().Where(f => f.RoundNumber == roundIndex + 1).ToList();
            dbGamesOfRound.Sort((x, y) => x.GameNumber.CompareTo(y.GameNumber));

            // Filling games
            for (int gc = 0, g = 0; gc < tournamentCell!.GetRound(roundIndex).ChildCells.Count; gc++)
            {
                if (!tournamentCell!.GetRound(roundIndex).ChildCells[gc].IsHierarchyCellNullable())
                {
                    if(!tournamentCell!.GetRound(roundIndex).GetGame(gc).ChildCells[0].IsHierarchyCellNullable())
                    {
                        await teamVM.RefreshAsync(() => teamPortal.FetchAsync(dbGamesOfRound[g].Team1TTeamKey));

                        if (teamVM.Model != null)
                        {
                            tournamentCell!.GetRound(roundIndex).GetGame(gc).SetChildCell(0, DbTeamToTeamCell(teamVM.Model, Get_TournamentToTeam_By_TTeamKey_FromList((Guid)teamVM.Model.Key!)));
                        }
                    }

                    if (!tournamentCell!.GetRound(roundIndex).GetGame(gc).ChildCells[1].IsHierarchyCellNullable())
                    {
                        await teamVM.RefreshAsync(() => teamPortal.FetchAsync(dbGamesOfRound[g].Team2TTeamKey));
                        if (teamVM.Model != null)
                        {
                            tournamentCell!.GetRound(roundIndex).GetGame(gc).SetChildCell(1, DbTeamToTeamCell(teamVM.Model, Get_TournamentToTeam_By_TTeamKey_FromList((Guid)teamVM.Model.Key!)));
                        }
                    }

                    g++;
                }
                
            }
        }

        async Task SaveInitialBracketPosition()
        {
            bool isEmptyCell = false;

            for (int r = 0; r < tournamentCell!.ChildCells.Count; r++)
            {     
                for (int g = 0; g < tournamentCell.GetRound(r).ChildCells.Count; g++)
                {
                    if (!tournamentCell.GetRound(r).ChildCells[g].IsHierarchyCellNullable())
                    {

                        for (int t = 0; t < tournamentCell.GetRound(r).GetGame(g).ChildCells.Count; t++)
                        {
                            if (!tournamentCell.GetRound(r).GetGame(g).ChildCells[t].IsHierarchyCellNullable())
                            {
                                if (tournamentCell.GetRound(r).GetGame(g).GetTeam(t).Data!.TeamName == string.Empty)
                                {
                                    isEmptyCell = true;
                                }
                            }
                        }
                    }

                }
            }

            if (isEmptyCell)
            {
                massage = "Unable to save. Please do not leave missing team cells.";
                NotificationReference?.ShowError($"Unable to save. Please do not leave missing team cells.");
            }
            else
            {
                await SaveTournamentInDb();
                NotificationReference?.ShowSuccess($"Initial position of teams is saved.");
                massage = "Initial position of teams saved";
            }
        }

        private void GoToPickWinners() {
            if (Key == Guid.Empty) return;
            NavigationManagerInstance.NavigateTo($"/administrator/tournamentbracket/winnerselection/{Key}");
        }

        private void GoToTournamet()
        {
            if (Key == Guid.Empty) return;
            NavigationManagerInstance.NavigateTo($"/administrator/edittournament/{Key}");
        }

        
    }
}
