namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.EventArguments;

public sealed class GameChangedEventArgs : EventArgs
{
    public int VirtualGameNumber { get; }
    public int RoundNumber { get; }

    public GameChangedEventArgs(int roundNumber, int virtualGameNumber)
    {
        VirtualGameNumber = virtualGameNumber;
        RoundNumber = roundNumber;
    }
}