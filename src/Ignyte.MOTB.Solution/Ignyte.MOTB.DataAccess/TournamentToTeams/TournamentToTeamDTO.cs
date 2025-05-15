using Ignyte.MOTB.DataAccess.SharedModels;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.TournamentToTeams
{
    [Serializable]
    public class TournamentToTeamDTO: BaseDTO
    {
        public Guid? Key { get; set; }
        [Required] public Guid TTournamentKey { get; set; }
        [Required] public Guid TTeamKey { get; set; }
        [Required] [StringLength(100)] public string TeamName { get; set; } = "";
        [Required] [StringLength(25)] public string TeamShortName { get; set; } = "";
        [StringLength(100)] public string? TeamIcon { get; set; }
        [Required] [StringLength(50)] public string Conference { get; set; } = "";
        [Required] [StringLength(7)] public string OverallRecord { get; set; } = "";
        [Required] [StringLength(7)] public string ConferenceRecord { get; set; } = "";
        [Required] public int Seed { get; set; }
        [Required] public int FantasyValue { get; set; }

    }
}

