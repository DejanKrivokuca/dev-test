using Csla;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.Groups;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ignyte.MOTB.BusinessLayer.Games
{
    public partial class Game
    {

        [Create]
        [RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [Fetch]
        private async Task FetchAsync(Guid key, [Inject] IGameDal gameDal)
        {
            GameDTO gameDTO = await gameDal.FetchAsync(key);

            using (BypassPropertyChecks)
                Csla.Data.DataMapper.Map(gameDTO, this);
            BusinessRules.CheckRules();

        }

        [Update]
        private async Task UpdateAsync([Inject] IGameDal gameDal)
        {
             GameDTO gameDTO = new GameDTO()
            {
                Key = this.Key,
                TBracketKey = this.TBracketKey,
                Team1TTeamKey = this.Team1TTeamKey,
                Team1PreviousTGameKey = this.Team1PreviousTGameKey,
                Team2TTeamKey = this.Team2TTeamKey,
                Team2PreviousTGameKey = this.Team2PreviousTGameKey,
                WinnerTTeamKey = this.WinnerTTeamKey,
                Team1Score = this.Team1Score,
                Team2Score = this.Team2Score,
                DateTimeStart = this.DateTimeStart,
                RoundNumber = this.RoundNumber,
                GameNumber = this.GameNumber,
                DateLastUpdated = DateTime.Now,
                LastUpdatedBy = UserService.CurrentUserName(this.ApplicationContext)
            };

            await gameDal.UpdateAsync(gameDTO);
        }

        [Insert]
        private async Task InsertAsync([Inject] IGameDal gameDal)
        {
            GameDTO gameDTO = new GameDTO()
            {
                Key = this.Key,
                TBracketKey = this.TBracketKey,
                Team1TTeamKey = this.Team1TTeamKey,
                Team1PreviousTGameKey = this.Team1PreviousTGameKey,
                Team2TTeamKey = this.Team2TTeamKey,
                Team2PreviousTGameKey = this.Team2PreviousTGameKey,
                WinnerTTeamKey = this.WinnerTTeamKey,
                Team1Score = this.Team1Score,
                Team2Score = this.Team2Score,
                DateTimeStart = this.DateTimeStart,
                RoundNumber = this.RoundNumber,
                GameNumber = this.GameNumber,
                CreatedBy = UserService.CurrentUserName(this.ApplicationContext)
            };

            await gameDal.InsertAsync(gameDTO);
        }
        
        [Delete]
        private async Task DeleteAsync(Guid key, [Inject] IGameDal gameDal)
        {
            await gameDal.DeleteAsync(key);
        }

        [DeleteSelf]
        private async Task DeleteSelf([Inject] IGroupDal gameDal)
        {
            await gameDal.DeleteAsync((Guid)Key!);
        }


        [FetchChild]
        private void FetchChild(GameDTO gameDTO)
        {
            Key = gameDTO.Key;
            TBracketKey = gameDTO.TBracketKey;
            Team1TTeamKey = gameDTO.Team1TTeamKey;
            Team1PreviousTGameKey = gameDTO.Team1PreviousTGameKey;
            Team2TTeamKey = gameDTO.Team2TTeamKey;
            Team2PreviousTGameKey = gameDTO.Team2PreviousTGameKey;
            WinnerTTeamKey = gameDTO.WinnerTTeamKey;
            Team1Score = gameDTO.Team1Score;
            Team2Score = gameDTO.Team2Score;
            DateTimeStart = gameDTO.DateTimeStart;
            RoundNumber = gameDTO.RoundNumber;
            GameNumber = gameDTO.GameNumber;
            Team1Name = gameDTO.Team1Name;
            Team2Name = gameDTO.Team2Name;
            DateLastUpdated = gameDTO.DateLastUpdated;
        }

        [UpdateChild]
        private async Task UpdateChild([Inject] IGameDal gameDal)
        {
            using (BypassPropertyChecks)
            {
                var item = new GameDTO()
                {
                    Key = this.Key,
                    TBracketKey = this.TBracketKey,
                    Team1TTeamKey = this.Team1TTeamKey,
                    Team1PreviousTGameKey = this.Team1PreviousTGameKey,
                    Team2TTeamKey = this.Team2TTeamKey,
                    Team2PreviousTGameKey = this.Team2PreviousTGameKey,
                    WinnerTTeamKey = this.WinnerTTeamKey,
                    Team1Score = this.Team1Score,
                    Team2Score = this.Team2Score,
                    DateTimeStart = this.DateTimeStart,
                    RoundNumber = this.RoundNumber,
                    GameNumber = this.GameNumber,
                    DateLastUpdated = DateTime.Now,
                    LastUpdatedBy = UserService.CurrentUserName(this.ApplicationContext)
                };
                await gameDal.UpdateAsync(item);
                Key = item.Key;
            }
        }

        [DeleteSelfChild]
        private async Task DeleteSelfChild([Inject] IGameDal gameDTO)
        {
            using (BypassPropertyChecks)
            {
                if (Key != null)
                {
                    await gameDTO.DeleteAsync((Guid)Key);
                }
            }
        }
    }
}
