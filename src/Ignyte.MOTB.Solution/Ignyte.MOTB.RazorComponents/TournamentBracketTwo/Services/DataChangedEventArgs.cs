namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;

public sealed class DataChangedEventArgs : EventArgs
{
    public string DestinationId { get; }
    public int DestinationVirtualGameNumber { get; }
    public int DestinationRoundNumber { get; }

    public string SourceId { get; }
    public int SourceVirtualGameNumber { get; }
    public int SourceRoundNumber { get; }


    public DataChangedEventArgs(string destinationId, int destinationVirtualGameNumber, int destinationRoundNumber, string sourceId, int sourceVirtualGameNumber, int sourceRoundNumber)
    {
        DestinationId = destinationId;
        DestinationVirtualGameNumber = destinationVirtualGameNumber;
        DestinationRoundNumber = destinationRoundNumber;
        SourceId = sourceId;
        SourceVirtualGameNumber = sourceVirtualGameNumber;
        SourceRoundNumber = sourceRoundNumber;
    }
}