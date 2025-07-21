using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.DTO
{
    public class BracketNode
    {
        public required GameTwo Data { get; set; }
        public BracketNode? Left { get; set; }
        public BracketNode? Right { get; set; }
        
        public BracketNode? Parent { get; set; }
    }
}
