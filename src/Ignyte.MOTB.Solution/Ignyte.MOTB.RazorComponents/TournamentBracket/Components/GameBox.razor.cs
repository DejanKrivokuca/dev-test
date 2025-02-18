using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.TournamentBracket;
using Ignyte.TournamentBracket.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.Components
{
    public partial class GameBox : Ignyte.TournamentBracket.Blazor.View.AbsolutePosition.BoxesBase.GameBox<GameCell, BracketGameData>
    {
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
    }
}
