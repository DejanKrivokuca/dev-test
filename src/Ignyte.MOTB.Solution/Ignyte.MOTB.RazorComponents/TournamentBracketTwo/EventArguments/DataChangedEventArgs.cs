namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.EventArguments;

public sealed class DataChangedEventArgs : EventArgs
{
    public string DestinationId { get; }
    public int DestinationVirtualGameNumber { get; }
    public int DestinationRoundNumber { get; }

    public string SourceId { get; }
    public int SourceVirtualGameNumber { get; }
    public int SourceRoundNumber { get; }


    public DataChangedEventArgs(string destinationId, int destinationRoundNumber, int destinationVirtualGameNumber, string sourceId, int sourceRoundNumber, int sourceVirtualGameNumber)
    {
        DestinationId = destinationId;
        DestinationRoundNumber = destinationRoundNumber;
        DestinationVirtualGameNumber = destinationVirtualGameNumber;
        SourceId = sourceId;
        SourceRoundNumber = sourceRoundNumber;
        SourceVirtualGameNumber = sourceVirtualGameNumber;
    }
}