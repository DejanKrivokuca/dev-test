using Ignyte.MOTB.DataAccess.Users.Model;
using Ignyte.MOTB.DataAccess.Users.Query;

namespace Ignyte.MOTB.DataAccess.Users
{
    public interface IUserDal
    {
        Task<UserDTO> FetchAsync(string? username);
        Task<ApplicationUser?> FetchAsync(string? username, string? password);

        Task<UserDTO> FetchAsync(Guid? id);

        UserDTO Fetch(Guid? id);


        Task<List<UserDTO>> FetchListAsync();
        Task<List<UserDTO>> FetchListAsync(string? username);
        Task<List<UserDTO>> FetchListAsync(Guid? id);

        /// <summary>
        /// Fetches only usernames and emails for duplicate prevention.
        /// Optimized to avoid expensive UserManager calls per user.
        /// </summary>
        /// <returns>List of tuples containing (Username, Email)</returns>
        Task<List<(string Username, string Email)>> FetchUsernamesAndEmailsAsync();

        List<UserDTO> FetchList();
        List<UserDTO> FetchList(string? username);
        List<UserDTO> FetchList(Guid? id);
        
        Task<UserListWithTotalCountModel> FetchPagedAsync(UserListQueryPageObject userListQueryPageObject);
        UserListWithTotalCountModel FetchPaged(UserListQueryPageObject userListQueryPageObject);

        Task<int> FetchPagedTotalCountAsync(UserListQueryPageObject userListQueryPageObject);
        int FetchPagedTotalCount(UserListQueryPageObject userListQueryPageObject);

        Task<UserDTO> UpdateAsync(UserDTO user);

        List<UserDTO> FetchGroupMembers(Guid groupId);

        /// <summary>
        /// Deep deletes a user and all associated data
        /// </summary>
        /// <param name="userId">The user ID to delete</param>
        /// <param name="deleteOwnedGroups">If true, deletes all groups owned by the user. If false, reassigns ownership.</param>
        /// <param name="reassignLeaderToUserId">Required when deleteOwnedGroups is false. The new owner for the groups.</param>
        /// <param name="useUserManager">Should UserManager be used to delete User Object</param>
        /// <returns>True if user was deleted, false if user doesn't exist</returns>
        Task<bool> DeleteAsync(Guid userId, bool deleteOwnedGroups = true, Guid? reassignLeaderToUserId = null, bool useUserManager = false);

        /// <summary>
        /// Deletes all fake users from the system
        /// </summary>
        /// <returns>Number of users deleted</returns>
        Task<int> DeleteAllFakeUsersAsync();

        /// <summary>
        /// Deletes all fake users associated with a specific tournament
        /// </summary>
        /// <param name="tournamentKey">The tournament key</param>
        /// <returns>Number of users deleted</returns>
        Task<int> DeleteFakeUsersForTournamentAsync(Guid tournamentKey);

        /// <summary>
        /// Gets all tournament keys that have fake users participating
        /// </summary>
        /// <returns>List of tournament keys with fake users</returns>
        Task<List<Guid>> GetTournamentsWithFakeUsersAsync();

        /// <summary>
        /// Unlocks a locked-out user by clearing LockoutEnd and resetting AccessFailedCount
        /// </summary>
        Task<bool> UnlockUserAsync(Guid userId);
    }
}
