using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.RazorComponents
{
	public partial class DropdownList<TItem>
	{
        [Parameter]
        public IEnumerable<TItem> Items { get; set; } = Array.Empty<TItem>();

        [Parameter]
        public EventCallback<TItem> OnItemSelected { get; set; }

        [Parameter]
        public Func<TItem, string> ItemTemplate { get; set; } = item => item?.ToString() ?? "";

        [Parameter]
        public bool IsOpen { get; set; } = false;

        [Parameter]
        public EventCallback<bool> IsOpenChanged { get; set; }

        [Parameter]
        public int PositionX { get; set; } = 0;
        
        [Parameter]
        public int PositionY { get; set; } = 0;

        [Parameter]
        public RenderFragment? ChildContent { get; set; } = null;

        private async Task SelectItem(TItem item)
        {
            if (OnItemSelected.HasDelegate)
            {
                await OnItemSelected.InvokeAsync(item);
            }
        }

        string GetPositionAsStringX()
        {
            return $"{PositionX}px";
        }

        string GetPositionAsStringY()
        {
            return $"{PositionY}px";
        }

        void Close()
        {
            IsOpen = false;
        }
    }
}
