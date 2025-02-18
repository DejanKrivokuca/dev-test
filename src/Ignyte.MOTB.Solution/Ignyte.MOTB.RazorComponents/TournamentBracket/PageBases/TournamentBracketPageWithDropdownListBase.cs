using Ignyte.AddressDataTree;
using Ignyte.TournamentBracket.Blazor;
using Microsoft.AspNetCore.Components.Web;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.PageBases
{
    public abstract class TournamentBracketPageWithDropdownListBase : TournamentBracketPageBase
    {
        protected Address? selectedAddress;

        protected bool isDropdownOpen = false;

        protected int DropdownListPositionX;
        protected int DropdownListPositionY;

        protected void OpenDropDownList(BoxClickArgs args)
        {
            selectedAddress = args.HierarchyCell.RequestMyAddress();
            isDropdownOpen = true;

            DropdownListPositionX = (int)args.MouseEventArgs.PageX;
            DropdownListPositionY = (int)args.MouseEventArgs.PageY;
        }
    }
}
