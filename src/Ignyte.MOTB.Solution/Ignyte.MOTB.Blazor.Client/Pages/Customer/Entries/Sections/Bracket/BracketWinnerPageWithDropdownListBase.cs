using Ignyte.Development.AddressDataTree;
using Microsoft.AspNetCore.Components.Web;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections.Brackets
{
    public abstract class BracketWinnerPageWithDropdownListBase : BracketWinnerPageBase
    {
        protected Address? selectedAddress;

        protected bool isDropdownOpen = false;

        protected int DropdownListPositionX;
        protected int DropdownListPositionY;

        protected void OnTeamBoxClicked((HierarchyCell team, Address address, MouseEventArgs mouseEventArgs) value)
        {
            selectedAddress = value.address;
            isDropdownOpen = true;

            DropdownListPositionX = (int)value.mouseEventArgs.ClientX;
            DropdownListPositionY = (int)value.mouseEventArgs.ClientY;
        }
    }
}
