using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.EntryView
{
    public partial class EntryViewTraditional : ComponentBase
    {
        [Parameter] public Entry Entry { get; set; } = default!;
        [Parameter] public Tournament? Tournament { get; set; }
        [Parameter] public CustomComponentBase.MOTBBracketGenerationMode BracketGenerationMode { get; set; }
    }
}
