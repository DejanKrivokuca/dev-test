namespace Ignyte.MOTB.RazorComponents.TournamentBracket.Boxes
{
    public class TeamBoxInputSettings
    {
        public OnTeamBoxClickBehaviorEnum OnTeamBoxClickBehavior { get; set; } = OnTeamBoxClickBehaviorEnum.None;

        public bool IsScoreChangeble { get; set; } = false;
        
        public bool IsSeedChangeble { get; set; } = false;

        public TeamBoxInputSettings() 
        { }

        public enum OnTeamBoxClickBehaviorEnum
        {
            None,
            AutomaticWinnerControl,
            OpenDropDownListForWinnerChose
        }
    }
}
