// Models/Round.cs
namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

public record RoundTwo(int RoundNumber, string Name, int RowSize, IReadOnlyList<GameTwo> Games);