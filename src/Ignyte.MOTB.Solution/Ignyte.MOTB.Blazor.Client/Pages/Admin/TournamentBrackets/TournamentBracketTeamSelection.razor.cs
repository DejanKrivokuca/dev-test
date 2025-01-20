using Ignyte.MOTB.BusinessLayer.Teams;
using Ignyte.Development.AddressDataTree;
using Ignyte.TournamentBracket;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.BusinessLayer.Games;
using Telerik.Blazor.Components;
using Ignyte.MOTB.Blazor.Client.Services;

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

            foreach(TournamentToTeam tournamentToTeam in tournamentVM.Model.TournamentToTeamItems)
            {
                await teamVM.RefreshAsync(() => teamPortal.FetchAsync(tournamentToTeam.TTeamKey));

                teams.Add(teamVM.Model.Clone());
            }
        }

        void SelectTeamInDropdown(Team team)
        {
            tournamentCell!.GetRound(selectedAddress![0]).GetGame(selectedAddress[1]).SetChildCell(selectedAddress[2], DbTeamToTeamCell(team));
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
                    if (!tournamentCell.GetRound(r).ChildCells[g].IsHierarchyCellEmpty())
                    {
                        for (int t = 0; t < tournamentCell.GetRound(r).GetGame(g).ChildCells.Count; t++)
                        {
                            if (!tournamentCell.GetRound(r).GetGame(g).ChildCells[t].IsHierarchyCellEmpty())
                            {
                                if (!Address.IsAddressesMatch(tournamentCell.GetRound(r).GetGame(g).GetTeam(t).RequestMyAddress(), selectedAddress!))
                                {
                                    if (tournamentCell.GetRound(r).GetGame(g).GetTeam(t).TeamData.Name == teamName)
                                    {
                                        tournamentCell.GetRound(r).GetGame(g).SetChildCell(t, new TeamCell(new TeamData()));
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
                        tournamentCell.GetRound(roundIndex).GetGame(g).SetChildCell(0, new TeamCell(new TeamData()));
                    }

                    if (roundPattern[g] == 1 || roundPattern[g] == 2)
                    {
                        tournamentCell.GetRound(roundIndex).GetGame(g).SetChildCell(1, new TeamCell(new TeamData()));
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
                if (!tournamentCell!.GetRound(roundIndex).ChildCells[gc].IsHierarchyCellEmpty())
                {
                    if(!tournamentCell!.GetRound(roundIndex).GetGame(gc).ChildCells[0].IsHierarchyCellEmpty())
                    {
                        await teamVM.RefreshAsync(() => teamPortal.FetchAsync(dbGamesOfRound[g].Team1TTeamKey));

                        if (teamVM.Model != null)
                        {
                            tournamentCell!.GetRound(roundIndex).GetGame(gc).SetChildCell(0, DbTeamToTeamCell(teamVM.Model));
                        }
                    }

                    if (!tournamentCell!.GetRound(roundIndex).GetGame(gc).ChildCells[1].IsHierarchyCellEmpty())
                    {
                        await teamVM.RefreshAsync(() => teamPortal.FetchAsync(dbGamesOfRound[g].Team2TTeamKey));
                        if (teamVM.Model != null)
                        {
                            tournamentCell!.GetRound(roundIndex).GetGame(gc).SetChildCell(1, DbTeamToTeamCell(teamVM.Model));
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
                    if (!tournamentCell.GetRound(r).ChildCells[g].IsHierarchyCellEmpty())
                    {

                        for (int t = 0; t < tournamentCell.GetRound(r).GetGame(g).ChildCells.Count; t++)
                        {
                            if (!tournamentCell.GetRound(r).GetGame(g).ChildCells[t].IsHierarchyCellEmpty())
                            {
                                if (tournamentCell.GetRound(r).GetGame(g).GetTeam(t).TeamData.Name == string.Empty)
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
