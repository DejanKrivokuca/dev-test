namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

public class TeamSlotInGameData(string? topTeamSlot, string? bottomTeamSlot)
{
    public string? TopTeamSlot { get; set; } = topTeamSlot;
    public string? BottomTeamSlot { get; set; } = bottomTeamSlot;
}