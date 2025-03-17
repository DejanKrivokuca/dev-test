using Ignyte.AddressDataTree;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket;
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

        public readonly struct DataProperty
        {
            public const string Timestamp = "timestamp";
            public const string NameOne = "nameone";
            public const string SeedOne = "seedone";
            public const string ConferenceRecordOne = "conferencerecordone";
            public const string OverallRecordOne = "overallrecordone";
            public const string NameTwo = "nametwo";
            public const string SeedTwo = "seedtwo";
            public const string ConferenceRecordTwo = "conferencerecordtwo";
            public const string OverallRecordTwo = "overallrecordtwo";
        }
    }
}
