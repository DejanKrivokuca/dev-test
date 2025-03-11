using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Model;

public partial class LeaderboardRecordPerRoundListModel : IModel
{
    public int Id { get; set; }
    public int LeaderboardKey { get; set; }
    public int Round { get; set; }
    public int Points { get; set; }
    public int PossiblePoints { get; set; }
}