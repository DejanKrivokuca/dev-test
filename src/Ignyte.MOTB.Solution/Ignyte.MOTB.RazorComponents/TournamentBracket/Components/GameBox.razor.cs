using Ignyte.AddressDataTree;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.TournamentBracket;
using Ignyte.TournamentBracket.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Runtime.CompilerServices;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.Components
{
    public partial class GameBox : Ignyte.TournamentBracket.Blazor.View.AbsolutePosition.BoxesBase.GameBox<GameCell, BracketGameData>
    {
        public GameBox()
        {
            TeamOneData = new BracketTeamData();
            TeamTwoData = new BracketTeamData();
        }

        bool IsWinnerTeamByIndex(int index)
        {
            if ((GameCell as GameCell)!.Data!.WinnerIndex == index)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public BracketTeamData TeamOneData { get; set; }
        public BracketTeamData TeamTwoData { get; set; }

        string GetTooltipText()
        {
            string text = "";

            BracketGameData gameData = (GameCell as GameCell)!.Data!;

            // team 1
            if (GameCell.ChildCells[0] is not NullableHierarchyCell)
            {

                BracketTeamData team1Data = (GameCell.ChildCells[0] as TeamCell)!.Data!;


                text += $"{team1Data.TeamFullName}" + "\r\n";
                text += $"Seed: {team1Data.Seed}" + "\r\n";
                text += $"Conference record: {team1Data.ConferenceRecord}" + "\r\n";
                text += $"Overall record: {team1Data.OverallRecord}" + "\r\n";

                if (gameData.WinnerIndex > -1)
                {
                    text += $"Score: {gameData.Score[0]}" + " ";

                    if (gameData.WinnerIndex == 0)
                    {
                        text += $"Win" + "\r\n";
                    }
                    else
                    {
                        text += $"Lose" + "\r\n";
                    }
                }
            }

            if (GameCell.ChildCells[0] is not NullableHierarchyCell && GameCell.ChildCells[1] is not NullableHierarchyCell)
            {
                text += "\r\nvs\r\n\r\n";
            }

            // team 2
            if (GameCell.ChildCells[1] is not NullableHierarchyCell)
            {
                BracketTeamData team2Data = (GameCell.ChildCells[1] as TeamCell)!.Data!;

                text += $"{team2Data.TeamFullName}" + "\r\n";
                text += $"Seed: {team2Data.Seed}" + "\r\n";
                text += $"Conference record: {team2Data.ConferenceRecord}" + "\r\n";
                text += $"Overall record: {team2Data.OverallRecord}" + "\r\n";

                if (gameData.WinnerIndex > -1)
                {
                    text += $"Score: {gameData.Score[1]}" + " ";

                    if (gameData.WinnerIndex == 1)
                    {
                        text += $"Win" + "\r\n";
                    }
                    else
                    {
                        text += $"Lose" + "\r\n";
                    }
                }
            }


            return text;
        }

        private string FillTeamData()
        {

            if (GameCell.ChildCells[0] is not NullableHierarchyCell)
            {

                TeamOneData = (GameCell.ChildCells[0] as TeamCell)!.Data!;
                ValidateData(TeamOneData);
            }
            else
            {
                TeamOneData = GetEmptyData();
            }

            if (GameCell.ChildCells[1] is not NullableHierarchyCell)
            {
                TeamTwoData = (GameCell.ChildCells[1] as TeamCell)!.Data!;
                ValidateData(TeamTwoData);
            }
            else
            {
                TeamTwoData = GetEmptyData();
            }

            return DateTime.Now.Ticks.ToString();
        }

        private void ValidateData(BracketTeamData teamData)
        {
            if (string.IsNullOrWhiteSpace(teamData.TeamFullName))
            {
                teamData.TeamFullName = NotAvailable;
            }
            if (string.IsNullOrWhiteSpace(teamData.TeamShortName))
            {
                teamData.TeamShortName = NotAvailable;
            }
            if (string.IsNullOrWhiteSpace(teamData.OverallRecord))
            {
                teamData.OverallRecord = NotAvailable;
            }
            if (string.IsNullOrWhiteSpace(teamData.ConferenceRecord))
            {
                teamData.ConferenceRecord = NotAvailable;
            }
        }

        private BracketTeamData GetEmptyData()
        {
            return new BracketTeamData()
            {
                TeamFullName = NotAvailable,
                TeamShortName = NotAvailable,
                Seed = 0,
                OverallRecord = NotAvailable,
                ConferenceRecord = NotAvailable
            };
        }

        private const string NotAvailable = "N/A";
    }
}
