using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.RazorComponents
{
    public partial class RenderModeComponent : CustomComponentBase
    {
        [Parameter] public RenderFragment? ChildContent { get; set; }
    }
}
