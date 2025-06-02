// Models/Team.cs
namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

public record TeamTwo(
    string Name,
    string ShortName,
    string Logo,      // "uconn.png"
    int Seed,
    string ConferenceRecord, 
    string OverallRecord);   // "23-15"