using Ignyte.MOTB.DataAccess.Games;

namespace Ignyte.MOTB.DataAccess.FantasyDraftedTeams
{
    public interface IFantasyDraftedTeamDal
    {
        Task<List<FantasyDraftedTeamDTO>> FetchAsync();
        List<FantasyDraftedTeamDTO> Fetch();
        FantasyDraftedTeamDTO Fetch(Guid key);
        public Task<List<FantasyDraftedTeamDTO>> FetchListAsync(Guid fantasyEntryKey);
        Task<FantasyDraftedTeamDTO> InsertAsync(FantasyDraftedTeamDTO entry);
        Task<FantasyDraftedTeamDTO> UpdateAsync(FantasyDraftedTeamDTO entry);
        Task<bool> DeleteAsync(Guid key);
    }
}

