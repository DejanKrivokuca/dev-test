using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

public record GameBracketData(int VirtualGameNumber, int RoundNumber, Team? TopTeam, Team? BottomTeam);