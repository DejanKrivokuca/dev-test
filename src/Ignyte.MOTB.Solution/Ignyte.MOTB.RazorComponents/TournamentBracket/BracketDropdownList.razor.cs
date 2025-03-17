using Ignyte.AddressDataTree;
using Ignyte.TournamentBracket.Blazor;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket
{
	public partial class BracketDropdownList<TItem> : ComponentBase
	{
        public IEnumerable<TItem> Items { get; set; } = Array.Empty<TItem>();
        
        public EventCallback<TItem> OnItemSelected { get; set; }
        
        public Func<TItem, string> ItemTemplate { get; set; } = item => item?.ToString() ?? "N/A";
        

        public bool IsOpen { get; private set; } = false;

        public int PositionX { get; private set; } = 0;
        
        public int PositionY { get; private set; } = 0;

        public RenderFragment? ChildContent { get; set; } = null;


        public Address? SelectedAddress;

        public void Open(BoxClickArgs args)
        {
            SelectedAddress = args.HierarchyCell.RequestMyAddress();
            IsOpen = true;

            PositionX = (int)args.MouseEventArgs.PageX;
            PositionY = (int)args.MouseEventArgs.PageY;

            StateHasChanged();
        }

        public void Close()
        {
            IsOpen = false;
            SelectedAddress = null;
        }

        private async Task SelectItem(TItem item)
        {
            if (OnItemSelected.HasDelegate)
            {
                await OnItemSelected.InvokeAsync(item);
            }
        }

        string GetPositionAsCssString_X()
        {
            return $"{PositionX}px";
        }

        string GetPositionAsCssString_Y()
        {
            return $"{PositionY}px";
        }
    }
}
