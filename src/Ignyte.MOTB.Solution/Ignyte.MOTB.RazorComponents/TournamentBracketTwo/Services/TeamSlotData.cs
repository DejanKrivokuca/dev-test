namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;

public record TeamSlotData(bool IsTopTeam, Guid? BracketKey, int VirtualGameNumber, int RoundNumber);