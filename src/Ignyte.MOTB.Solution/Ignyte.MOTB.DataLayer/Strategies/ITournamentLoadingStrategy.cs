using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ignyte.MOTB.DataLayer.Strategies
{
    /// <summary>
    /// Strategy interface for loading tournament information for users.
    ///
    /// Different implementations provide different logic for determining which tournaments
    /// a user should see based on group membership, entries, or hybrid approaches.
    /// </summary>
    public interface ITournamentLoadingStrategy
    {
        /// <summary>
        /// Asynchronously loads tournament information for multiple users.
        /// </summary>
        /// <param name="userIds">List of user IDs to get tournaments for</param>
        /// <returns>Dictionary mapping userId to comma-separated tournament string "Name (Year), Name2 (Year2)"</returns>
        Task<Dictionary<Guid, string>> GetTournamentsForUsersAsync(List<Guid> userIds);

        /// <summary>
        /// Synchronously loads tournament information for multiple users.
        /// </summary>
        /// <param name="userIds">List of user IDs to get tournaments for</param>
        /// <returns>Dictionary mapping userId to comma-separated tournament string "Name (Year), Name2 (Year2)"</returns>
        Dictionary<Guid, string> GetTournamentsForUsers(List<Guid> userIds);

        /// <summary>
        /// Gets a description of this strategy for logging and debugging purposes.
        /// </summary>
        string StrategyName { get; }

        /// <summary>
        /// Gets a detailed description of how this strategy determines tournament visibility.
        /// </summary>
        string StrategyDescription { get; }
    }
}
