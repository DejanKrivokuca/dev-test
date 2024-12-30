using Csla;
using Csla.Data;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.Countries;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntry;
using Ignyte.MOTB.DataAccess.Games;

namespace Ignyte.MOTB.BusinessLayer.TraditionalEntry
{
    public partial class TraditionalEntry
    {

        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(TraditionalEntryDTO data, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            var childDataPortal = childPortalFactory.GetPortal<GameList>();

            Key = data.Key;
            TIdentityUserId = data.TIdentityUserId;
            TBracketKey = data.TBracketKey;
            TOfficialTournamentToGameTypeKey = data.TOfficialTournamentToGameTypeKey;
            TGroupToTournamentKey = data.TGroupToTournamentKey;
            Name = data.Name;
            DateTimeEntered = data.DateTimeEntered;
            DateTimeUpdated = data.DateTimeUpdated;
            LoadProperty(GameListProperty, childDataPortal.FetchChild(data.Key));
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] ITraditionalEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
            {
                DataMapper.Map(data, this, ignoreList: ["GameList"]);

                var childDataPortal = childPortalFactory.GetPortal<GameList>();
                LoadProperty(GameListProperty, childDataPortal.FetchChild(data.Key));
            }
            BusinessRules.CheckRules();
        }

        [Insert]
        private async Task Insert([Inject] ITraditionalEntryDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new TraditionalEntryDTO()
                {
                    TIdentityUserId = TIdentityUserId,
                    TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = TGroupToTournamentKey,
                    Name = Name,
                    DateTimeEntered = DateTime.Now,
                    DateTimeUpdated = DateTime.Now,
                    CreatedBy = CreatedBy,
                    GameList = GameList.Select(g => new DataAccess.Games.GameDTO()
                    {
                        Key = g.Key,
                        Team1TTeamKey = g.Team1TTeamKey,
                        Team2TTeamKey = g.Team2TTeamKey,
                        Team1PreviousTGameKey = g.Team1PreviousTGameKey,
                        Team2PreviousTGameKey = g.Team2PreviousTGameKey,
                        WinnerTTeamKey = g.WinnerTTeamKey,
                        Team1Score = g.Team1Score, 
                        Team2Score = g.Team2Score,
                        DateTimeStart = DateTime.Now,
                        RoundNumber =  g.RoundNumber,
                        GameNumber = g.GameNumber
                    }).ToList()

                };
                var result = await dal.InsertAsync(data);
                Key = result.Key;
            }
        }

        [Update]
        private void Update([Inject] ITraditionalEntryDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new TraditionalEntryDTO()
                {
                    Key = Key,
                    TIdentityUserId = TIdentityUserId,
                    TBracketKey = TBracketKey,
                    TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = TGroupToTournamentKey,
                    Name = Name,
                    DateTimeEntered = DateTimeEntered,
                    DateTimeUpdated = DateTimeUpdated,
                    GameList = GetGameList()
                };
                dal.UpdateAsync(data);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] ITraditionalEntryDal dal)
        {
            Delete(ReadProperty(KeyProperty), dal);
        }

        [Delete]
        private void Delete(Guid key, [Inject] ITraditionalEntryDal dal)
        {
            dal.DeleteAsync(key);
        }

        [DeleteSelfChild]
        private async Task DeleteSelfChild([Inject] ITraditionalEntryDal dal)
        {
            using (BypassPropertyChecks)
            {
                if (Key is not null) await dal.DeleteAsync(Key.Value);
            }
        }

        [UpdateChild]
        private async Task UpdateChild([Inject] ITraditionalEntryDal dal)
        {
            using (BypassPropertyChecks)
            {
                var item = new TraditionalEntryDTO()
                {
                    Key = Key,
                    TIdentityUserId = TIdentityUserId,
                    TBracketKey = TBracketKey,
                    TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = TGroupToTournamentKey,
                    Name = Name,
                    DateTimeEntered = DateTimeEntered,
                    DateTimeUpdated = DateTimeUpdated
                };
                await dal.UpdateAsync(item);
                Key = item.Key;
            }
        }

private List<GameDTO> GetGameList()
        {
            return GameList.Select(g => new DataAccess.Games.GameDTO()
            {
                Key = g.Key,
                TBracketKey = g.TBracketKey,
                Team1TTeamKey = g.Team1TTeamKey,
                Team2TTeamKey = g.Team2TTeamKey,
                Team1PreviousTGameKey = g.Team1PreviousTGameKey,
                Team2PreviousTGameKey = g.Team2PreviousTGameKey,
                WinnerTTeamKey = g.WinnerTTeamKey,
                Team1Score = g.Team1Score,
                Team2Score = g.Team2Score,
                DateTimeStart = DateTime.Now,
                RoundNumber = g.RoundNumber,
                GameNumber = g.GameNumber
            }).ToList();
        }
    }
}
