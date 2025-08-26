using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components;

public class SubscriptionOption
{
    public string? SubscriptionType { get; set; }
    public int MembersUpTo { get; set; }
    public MarkupString? Price { get; set; }
}