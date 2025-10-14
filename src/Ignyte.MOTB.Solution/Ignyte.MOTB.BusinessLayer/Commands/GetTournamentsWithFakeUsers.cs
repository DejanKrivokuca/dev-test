using Csla;
using Csla.Core;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Commands
{
    /// <summary>
    /// Simple DTO for tournament info
    /// </summary>
    [Serializable]
    public class TournamentInfo
    {
        public Guid Key { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Year { get; set; }
    }

    [Serializable]
    public class GetTournamentsWithFakeUsers : CommandBase<GetTournamentsWithFakeUsers>
    {
        public static readonly PropertyInfo<MobileList<TournamentInfo>> TournamentsProperty = RegisterProperty<MobileList<TournamentInfo>>(nameof(Tournaments));
        public MobileList<TournamentInfo> Tournaments
        {
            get => ReadProperty(TournamentsProperty);
            private set => LoadProperty(TournamentsProperty, value);
        }

        [Execute]
        private async Task Execute([Inject] IUserDal userDal, [Inject] ITournamentDal tournamentDal)
        {
            // Get tournament keys that have fake users
            var tournamentKeys = await userDal.GetTournamentsWithFakeUsersAsync();

            if (!tournamentKeys.Any())
            {
                Tournaments = new MobileList<TournamentInfo>();
                return;
            }

            // Fetch only those specific tournaments (not all tournaments)
            var tournamentInfoList = new List<TournamentInfo>();
            foreach (var key in tournamentKeys)
            {
                var tournament = await tournamentDal.FetchAsync(key);
                if (tournament != null)
                {
                    tournamentInfoList.Add(new TournamentInfo
                    {
                        Key = tournament.Key ?? Guid.Empty,
                        Name = tournament.Name ?? "Unknown",
                        Year = tournament.Year
                    });
                }
            }

            Tournaments = new MobileList<TournamentInfo>(tournamentInfoList);
        }
    }
}
