using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Components;

public class SubscriptionOption
{
    public List<string> ActiveOptions { get; set;  } = new List<string>();
    public string? Description { get; set; }
    public string? SubscriptionType { get; set; }
    public int MembersUpTo { get; set; }
    public MarkupString? Price { get; set; }
    public string PaymentOptionName { get; set; } = "Free";
}