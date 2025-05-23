// Models/Team.cs
namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

public record TeamTwo(
    string Name,
    string Logo,      // "uconn.png"
    int Seed,
    string Record);   // "23-15"