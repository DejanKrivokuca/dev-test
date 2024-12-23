using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.RazorComponents
{
    public partial class TeamScoreSelector
    {
        [Parameter]
        [EditorRequired]
        public int Value { get; set; }

        [Parameter]
        [EditorRequired]
        public EventCallback<int> OnValueSave { get; set; }

        void SaveValue()
        {
            OnValueSave.InvokeAsync(Value);
        }
    }
}
