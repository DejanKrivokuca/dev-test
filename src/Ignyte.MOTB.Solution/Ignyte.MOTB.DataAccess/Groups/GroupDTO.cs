using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.Groups
{
    public class GroupDTO
    {
        public Guid? Key { get; set; }
        public Guid MessageBoardKey { get; set; }
        public string Name { get; set; } = "";
        public bool? IsPublic { get; set; }
        public string ShortName { get; set; } = "";
        public int NumberOfMembers { get; set; }
        public int NumberOfTournaments { get; set; }
        public string TournamentName { get; set; } = "";
    }
}
