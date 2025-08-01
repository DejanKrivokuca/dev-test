namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.EventArguments;

public sealed class SlotChangedEventArgs : EventArgs
{
    public string SlotId { get; }

    public SlotChangedEventArgs(string slotId)
    {
        SlotId = slotId;
    }
}