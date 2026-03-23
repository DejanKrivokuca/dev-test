using Csla;
using Ignyte.MOTB.DataAccess.Teams;

namespace Ignyte.MOTB.BusinessLayer.Commands;

/// <summary>
/// Command to swap a placeholder team with the actual winner team
/// across all tournament data (master bracket, user brackets, fantasy drafts, random picks)
/// </summary>
[Serializable]
public class SwapTeamCommand : CommandBase<SwapTeamCommand>
{
    public static readonly PropertyInfo<Guid> TournamentKeyProperty = RegisterProperty<Guid>(nameof(TournamentKey));
    public Guid TournamentKey
    {
        get => ReadProperty(TournamentKeyProperty);
        private set => LoadProperty(TournamentKeyProperty, value);
    }

    public static readonly PropertyInfo<Guid> OldTeamKeyProperty = RegisterProperty<Guid>(nameof(OldTeamKey));
    public Guid OldTeamKey
    {
        get => ReadProperty(OldTeamKeyProperty);
        private set => LoadProperty(OldTeamKeyProperty, value);
    }

    public static readonly PropertyInfo<Guid> NewTeamKeyProperty = RegisterProperty<Guid>(nameof(NewTeamKey));
    public Guid NewTeamKey
    {
        get => ReadProperty(NewTeamKeyProperty);
        private set => LoadProperty(NewTeamKeyProperty, value);
    }

    public static readonly PropertyInfo<bool> SuccessProperty = RegisterProperty<bool>(nameof(Success));
    public bool Success
    {
        get => ReadProperty(SuccessProperty);
        private set => LoadProperty(SuccessProperty, value);
    }

    [Create]
    [RunLocal]
    private void Create() { }

    [Execute]
    private async Task Execute(Guid tournamentKey, Guid oldTeamKey, Guid newTeamKey,
        [Inject] ITeamDal teamDal)
    {
        TournamentKey = tournamentKey;
        OldTeamKey = oldTeamKey;
        NewTeamKey = newTeamKey;
        Success = await teamDal.SwapTeamInTournamentAsync(tournamentKey, oldTeamKey, newTeamKey);
    }
}
