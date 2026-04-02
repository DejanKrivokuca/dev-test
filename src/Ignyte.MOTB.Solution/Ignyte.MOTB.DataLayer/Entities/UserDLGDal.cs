using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Users.Model;
using Ignyte.MOTB.DataAccess.Users.Query;
using Ignyte.MOTB.DataLayer.Strategies;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class UserDLGDal : IUserDal
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITournamentLoadingStrategy _tournamentLoadingStrategy;
        private ILogger<UserDLGDal> _logger;

        public UserDLGDal(
            UserManager<ApplicationUser> userManager,
            ITournamentLoadingStrategy tournamentLoadingStrategy,
            ILogger<UserDLGDal> logger)
        {
            _userManager = userManager;
            _tournamentLoadingStrategy = tournamentLoadingStrategy;
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userIdFilter"></param>
        /// <returns></returns>
        public List<UserDTO> FetchGroupMembers(Guid groupId)
        {
            var dbGroupsToUser = TGroupToUser.SelectAll();
            var dbIdentityUsers = TIdentityUser.SelectAll();

            var groupToUserEntries = dbGroupsToUser
                .Where(gu => gu.TGroupKey == groupId)
                .ToList();

            var users =
                from gu in groupToUserEntries
                join user in dbIdentityUsers
                on gu.TIdentityUserId equals user.Id
                select new UserDTO
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    EmailConfirmed = user.EmailConfirmed,
                    PhoneNumber = user.PhoneNumber,
                    PhoneNumberConfirmed = user.PhoneNumberConfirmed,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    StreetAddress1 = user.StreetAddress1,
                    StreetAddress2 = user.StreetAddress2,
                    City = user.City,
                    ZipPostalCode = user.ZipPostalCode,
                    TStateProvinceKey = user.TStateProvinceKey,
                    TCountryKey = user.TCountryKey,
                    DateJoined = user.DateJoined,
                    DateLastAccessed = user.DateLastAccessed,
                    TwoFactorEnabled = user.TwoFactorEnabled,
                    IsLockedOut = user.LockoutEnd.HasValue,
                    TermsAccepted = user.TermsAccepted ?? false,
                };

            return users.ToList();
            }

        public async Task<ApplicationUser?> FetchAsync(string? identifier, string? password)
        {
            try
            {
                if (identifier != null)
                {
                    // check if identifier is valid email or username
                    // We are using that email is Unique and Username is Unique in the database
                    var isEmail = IsValidEmail(identifier);
                    var user = isEmail
                        ? await _userManager.FindByEmailAsync(identifier)
                        : await _userManager.FindByNameAsync(identifier);
                
                    if (user == null)
                    {
                        // Perform dummy hash to normalize response timing (prevent user enumeration)
                        if (password != null)
                        {
                            _userManager.PasswordHasher.VerifyHashedPassword(
                                new ApplicationUser(), string.Empty, password);
                        }
                        _logger.LogWarning("Login attempt for non-existent identifier {Identifier}", identifier);
                        return new ApplicationUser();
                    }

                    if (password != null)
                    {
                        var passwordValid = await _userManager.CheckPasswordAsync(user, password);

                        if (passwordValid)
                        {
                            await _userManager.ResetAccessFailedCountAsync(user);

                            if (!user.EmailConfirmed)
                            {
                                return new ApplicationUser { IsNotAllowed = true, Succeeded = false };
                            }

                            if (await _userManager.IsLockedOutAsync(user))
                            {
                                return new ApplicationUser { IsLockedOut = true, Succeeded = false };
                            }

                            var activeRole = user.Roles.FirstOrDefault()?.Name ?? string.Empty;
                            user.ActiveRole = activeRole;
                            user.Succeeded = true;
                            return user;
                        }

                        // Wrong password — increment lockout counter, do not leak account state
                        await _userManager.AccessFailedAsync(user);
                        return new ApplicationUser { Succeeded = false };
                    }

                    _logger.LogError("Value for password is null");
                    return await Task.FromResult(new ApplicationUser());
                }

                _logger.LogError("Value for identifier is null");
                return await Task.FromResult(new ApplicationUser());
            }
            catch (Exception ex)
            { 
                _logger.LogError("Error on Fetch Async for {Identifier}, with {ExceptionObject}", identifier, ex);
                return await Task.FromResult(new ApplicationUser());
            }



        }

        /// <summary>
        /// Validates whether the provided email address is in a correct format.
        /// </summary>
        /// <param name="email">The email address to validate.</param>
        /// <returns>
        /// <c>true</c> if the email address is valid; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidEmail(string email)
        {
            var trimmedEmail = email.Trim();

            if (trimmedEmail.EndsWith("."))
            {
                return false; // suggested by @TK-421
            }
            try
            {
                var mailAddress = new System.Net.Mail.MailAddress(email);
                return mailAddress.Address == trimmedEmail;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<UserDTO> FetchAsync(Guid? id)
        {
            TIdentityUsers dbUsers = await TIdentityUser.SelectByFieldAsync("Id", id);

            if (dbUsers.Count > 1)
            {
                _logger.LogError("More than 1 user found in the database");
                throw new Exception($"More than 1 user found in the database");
            }

            return CreateDTOForFetch(dbUsers[0]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<UserDTO> FetchAsync(string? username)
        {
            TIdentityUsers dbUsers = await TIdentityUser.SelectByFieldAsync("Username", username);

            if (dbUsers.Count > 1)
            {
                _logger.LogError("More than 1 user found in the database");
                throw new Exception($"More than 1 user found in the database");
            }

            return CreateDTOForFetch(dbUsers[0]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public UserDTO Fetch(Guid? id)
        {
            TIdentityUsers dbUsers = TIdentityUser.SelectByField("Id", id);

            if (dbUsers.Count > 1)
            {
                _logger.LogError("More than 1 user found in the database");
                throw new Exception($"More than 1 user found in the database");
            }

            return CreateDTOForFetch(dbUsers[0]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public UserDTO Fetch(string? username)
        {
            TIdentityUsers dbUsers = TIdentityUser.SelectByField("Username", username);

            if (dbUsers.Count > 1)
            {
                _logger.LogError("More than 1 user found in the database");
                throw new Exception($"More than 1 user found in the database");
            }

            return CreateDTOForFetch(dbUsers[0]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<UserDTO>> FetchListAsync()
        {
            var dbUsers = await TIdentityUser.SelectAllAsync();
            var userDTOs = dbUsers.Select(CreateDTOForFetch).ToList();
            
            // Batch load tournaments
            var userIds = userDTOs.Where(u => u.Id.HasValue).Select(u => u.Id.Value).ToList();
            if (userIds.Any())
            {
                var tournamentsByUser = await _tournamentLoadingStrategy.GetTournamentsForUsersAsync(userIds);
                foreach (var dto in userDTOs)
                {
                    if (dto.Id.HasValue && tournamentsByUser.TryGetValue(dto.Id.Value, out var tournaments))
                    {
                        dto.Tournaments = tournaments;
                    }
                }
            }

            return userDTOs;
        }

        /// <summary>
        /// Fetches only usernames and emails for duplicate prevention.
        /// Optimized to avoid expensive UserManager calls (FindByNameAsync, GetRolesAsync) per user.
        /// Directly queries TIdentityUser table without CreateDTOForFetch transformation.
        /// For 5,000 users: 1 query instead of 10,001 queries.
        /// </summary>
        public async Task<List<(string Username, string Email)>> FetchUsernamesAndEmailsAsync()
        {
            var dbUsers = await TIdentityUser.SelectAllAsync();

            return dbUsers
                .Select(u => (
                    Username: u.Username ?? string.Empty,
                    Email: u.Email ?? string.Empty
                ))
                .ToList();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public async Task<List<UserDTO>> FetchListAsync(string? username)
        {
            var dbUsers = await TIdentityUser.SelectByFieldAsync("Username", username);
            var userDTOs = dbUsers.Select(CreateDTOForFetch).ToList();
            
            // Batch load tournaments
            var userIds = userDTOs.Where(u => u.Id.HasValue).Select(u => u.Id.Value).ToList();
            if (userIds.Any())
            {
                var tournamentsByUser = await _tournamentLoadingStrategy.GetTournamentsForUsersAsync(userIds);
                foreach (var dto in userDTOs)
                {
                    if (dto.Id.HasValue && tournamentsByUser.TryGetValue(dto.Id.Value, out var tournaments))
                    {
                        dto.Tournaments = tournaments;
                    }
                }
            }
            
            return userDTOs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<UserDTO>> FetchListAsync(Guid? id)
        {
            var dbUsers = await TIdentityUser.SelectByFieldAsync("Id", id);
            var userDTOs = dbUsers.Select(CreateDTOForFetch).ToList();
            
            // Batch load tournaments
            var userIds = userDTOs.Where(u => u.Id.HasValue).Select(u => u.Id.Value).ToList();
            if (userIds.Any())
            {
                var tournamentsByUser = await _tournamentLoadingStrategy.GetTournamentsForUsersAsync(userIds);
                foreach (var dto in userDTOs)
                {
                    if (dto.Id.HasValue && tournamentsByUser.TryGetValue(dto.Id.Value, out var tournaments))
                    {
                        dto.Tournaments = tournaments;
                    }
                }
            }
            
            return userDTOs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<UserDTO> FetchList()
        {
            var dbUsers = TIdentityUser.SelectAll();
            var userDTOs = dbUsers.Select(CreateDTOForFetch).ToList();
            
            // Batch load tournaments
            var userIds = userDTOs.Where(u => u.Id.HasValue).Select(u => u.Id.Value).ToList();
            if (userIds.Any())
            {
                var tournamentsByUser = _tournamentLoadingStrategy.GetTournamentsForUsers(userIds);
                foreach (var dto in userDTOs)
                {
                    if (dto.Id.HasValue && tournamentsByUser.TryGetValue(dto.Id.Value, out var tournaments))
                    {
                        dto.Tournaments = tournaments;
                    }
                }
            }
            
            return userDTOs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public List<UserDTO> FetchList(string? username)
        {
            var dbUsers = TIdentityUser.SelectByField("Username", username);
            var userDTOs = dbUsers.Select(CreateDTOForFetch).ToList();
            
            // Batch load tournaments
            var userIds = userDTOs.Where(u => u.Id.HasValue).Select(u => u.Id.Value).ToList();
            if (userIds.Any())
            {
                var tournamentsByUser = _tournamentLoadingStrategy.GetTournamentsForUsers(userIds);
                foreach (var dto in userDTOs)
                {
                    if (dto.Id.HasValue && tournamentsByUser.TryGetValue(dto.Id.Value, out var tournaments))
                    {
                        dto.Tournaments = tournaments;
                    }
                }
            }
            
            return userDTOs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<UserDTO> FetchList(Guid? id)
        {
            var dbUsers = TIdentityUser.SelectByField("Id", id);
            var userDTOs = dbUsers.Select(CreateDTOForFetch).ToList();
            
            // Batch load tournaments
            var userIds = userDTOs.Where(u => u.Id.HasValue).Select(u => u.Id.Value).ToList();
            if (userIds.Any())
            {
                var tournamentsByUser = _tournamentLoadingStrategy.GetTournamentsForUsers(userIds);
                foreach (var dto in userDTOs)
                {
                    if (dto.Id.HasValue && tournamentsByUser.TryGetValue(dto.Id.Value, out var tournaments))
                    {
                        dto.Tournaments = tournaments;
                    }
                }
            }
            
            return userDTOs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public UserListWithTotalCountModel FetchPaged(UserListQueryPageObject userListQueryPageObject)
        {
            if (userListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (userListQueryPageObject.Take <= 0)
                {
                    return new UserListWithTotalCountModel();
                }
                else
                {
                    var predict = CreatePredict(userListQueryPageObject);

                    var dbUserTotalCount = GetCountOverPredict(predict);

                    // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                    var sortByWithDirection = GetSortByWithDirection(userListQueryPageObject);

                    var defaultTake = 10;
                    if (userListQueryPageObject.Take != null)
                    {
                        defaultTake = userListQueryPageObject.Take.Value;
                    }

                    // Calculate total pages
                    var totalPages = (int)Math.Ceiling((double)dbUserTotalCount / defaultTake);

                    var pageSize = defaultTake;
                    var goToPage = (defaultTake + userListQueryPageObject.Skip) / defaultTake;

                    if (goToPage > totalPages || goToPage <= 0)
                    {
                        goToPage = 1;
                    }

                    var dbUserDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                    return new UserListWithTotalCountModel() { TotalCount = dbUserTotalCount, UserList = dbUserDTOList };
                }
            }
            else
            {
                _logger.LogError("pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter.Take: {Take}, Skip: {Skip}", userListQueryPageObject.Take, userListQueryPageObject.Skip);

                throw new Exception($"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {userListQueryPageObject.Take}, pageCountParameter: {userListQueryPageObject.Skip}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<UserListWithTotalCountModel> FetchPagedAsync(UserListQueryPageObject userListQueryPageObject)
        {
            if (userListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (userListQueryPageObject.Take <= 0)
                {
                    return new UserListWithTotalCountModel();
                }
                else
                {
                    var predict = CreatePredict(userListQueryPageObject);

                    var dbUserTotalCount = await GetCountOverPredictAsync(predict);

                    // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                    var sortByWithDirection = GetSortByWithDirection(userListQueryPageObject);

                    var defaultTake = 10;
                    if (userListQueryPageObject.Take != null)
                    {
                        defaultTake = userListQueryPageObject.Take.Value;
                    }

                    // Calculate total pages
                    var totalPages = (int)Math.Ceiling((double)dbUserTotalCount / defaultTake);

                    var pageSize = defaultTake;
                    var goToPage = (defaultTake + userListQueryPageObject.Skip) / defaultTake;

                    if (goToPage > totalPages || goToPage <= 0)
                    {
                        goToPage = 1;
                    }

                    var dbUserDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                    return new UserListWithTotalCountModel() { TotalCount = dbUserTotalCount, UserList = dbUserDTOList };
                }
            }
            else
            {
                _logger.LogError("pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter.Take: {Take}, Skip: {Skip}", userListQueryPageObject.Take, userListQueryPageObject.Skip);

                throw new Exception($"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {userListQueryPageObject.Take}, pageCountParameter: {userListQueryPageObject.Skip}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(UserListQueryPageObject userListQueryPageObject)
        {
            if (userListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (userListQueryPageObject.Take <= 0)
                {
                    return 0;
                }

                var predict = CreatePredict(userListQueryPageObject);

                return GetCountOverPredict(predict);
            }
            else
            {
                _logger.LogError("pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter.Take: {Take}, Skip: {Skip}", userListQueryPageObject.Take, userListQueryPageObject.Skip);

                throw new Exception($"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {userListQueryPageObject.Take}, pageCountParameter: {userListQueryPageObject.Skip}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(UserListQueryPageObject userListQueryPageObject)
        {
            if (userListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (userListQueryPageObject.Take <= 0)
                {
                    return 0;
                }

                var predict = CreatePredict(userListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }
            else
            {
                _logger.LogError("pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter.Take: {Take}, Skip: {Skip}", userListQueryPageObject.Take, userListQueryPageObject.Skip);

                throw new Exception($"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {userListQueryPageObject.Take}, pageCountParameter: {userListQueryPageObject.Skip}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<UserDTO> UpdateAsync(UserDTO user)
        {
            if (TIdentityUser.ExistsByField("Id", user.Id))
            {
                var dbUser = await TIdentityUser.SelectOneAsync(new TIdentityUserPrimaryKey(user.Id));

                if (dbUser != null)
                {
                    // Identity
                    dbUser.Id = user.Id;
                    dbUser.Username = user.Username;
                    dbUser.Email = user.Email;
                    dbUser.EmailConfirmed = user.EmailConfirmed;
                    dbUser.PhoneNumber = user.PhoneNumber;
                    dbUser.PhoneNumberConfirmed = user.PhoneNumberConfirmed;
                    dbUser.TwoFactorEnabled = user.TwoFactorEnabled;
                    dbUser.LastUpdatedBy = user.LastUpdatedBy;

                    // CSLA
                    dbUser.TStateProvinceKey = user.TStateProvinceKey;
                    dbUser.TCountryKey = user.TCountryKey;
                    dbUser.StreetAddress1 = user.StreetAddress1;
                    dbUser.StreetAddress2 = user.StreetAddress2;
                    dbUser.FirstName = user.FirstName;
                    dbUser.LastName = user.LastName;
                    dbUser.City = user.City;
                    dbUser.ZipPostalCode = user.ZipPostalCode;
                    dbUser.DateLastAccessed = user.DateLastAccessed;
                    dbUser.DateJoined = user.DateJoined;

                    await dbUser.UpdateAsync();
                }

                return user;
            }
            else
            {
                _logger.LogError("User not found in database");
                throw new Exception("User not found in database");
            }
        }

        /// <summary>
        /// Create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private List<UserDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            TIdentityUsers dbUsers;
            if (string.IsNullOrEmpty(predict))
            {
                dbUsers = TIdentityUser.SelectAllPaged(goToPage, pageSize, sortByWithDirection);
            }
            else
            {
                dbUsers = TIdentityUser.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize,
                    sortByWithDirection);
            }

            // Create DTOs without tournaments first
            var userDTOs = dbUsers.Select(element => CreateDTOForFetch(element)).ToList();
            
            // Batch load tournaments for all users
            var userIds = userDTOs.Where(u => u.Id.HasValue).Select(u => u.Id.Value).ToList();
            if (userIds.Any())
            {
                var tournamentsByUser = _tournamentLoadingStrategy.GetTournamentsForUsers(userIds);
                
                // Populate Tournaments property
                foreach (var dto in userDTOs)
                {
                    if (dto.Id.HasValue && tournamentsByUser.TryGetValue(dto.Id.Value, out var tournaments))
                    {
                        dto.Tournaments = tournaments;
                    }
                }
            }
            
            return userDTOs;
        }

        /// <summary>
        /// Async create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private async Task<List<UserDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            TIdentityUsers dbUsers;
            if (string.IsNullOrEmpty(predict))
            {
                dbUsers = await TIdentityUser.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection);
            }
            else
            {
                dbUsers = await TIdentityUser.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize,
                    sortByWithDirection);
            }

            // Create DTOs without tournaments first
            var userDTOs = dbUsers.Select(element => CreateDTOForFetch(element)).ToList();
            
            // Batch load tournaments for all users
            var userIds = userDTOs.Where(u => u.Id.HasValue).Select(u => u.Id.Value).ToList();
            if (userIds.Any())
            {
                var tournamentsByUser = await _tournamentLoadingStrategy.GetTournamentsForUsersAsync(userIds);
                
                // Populate Tournaments property
                foreach (var dto in userDTOs)
                {
                    if (dto.Id.HasValue && tournamentsByUser.TryGetValue(dto.Id.Value, out var tournaments))
                    {
                        dto.Tournaments = tournaments;
                    }
                }
            }
            
            return userDTOs;
        }

        /// <summary>
        /// Get count of elements filtered by predict if exist otherwise get count of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <returns></returns>
        private static int GetCountOverPredict(string predict)
        {
            if (string.IsNullOrEmpty(predict))
            {
                return TIdentityUser.SelectAllCount();
            }
            else
            {
                return TIdentityUser.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// Async get count of elements filtered by predict if exist otherwise get count of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <returns></returns>
        private static async Task<int> GetCountOverPredictAsync(string predict)
        {
            if (string.IsNullOrEmpty(predict))
            {
                return await TIdentityUser.SelectAllCountAsync();
            }
            else
            {
                return await TIdentityUser.SelectAllCountByPredictAsync(predict);
            }
        }

        // Support methods
        /// <summary>
        /// Deep deletes a user and all associated data
        /// </summary>
        /// <param name="userId">The user ID to delete</param>
        /// <param name="deleteOwnedGroups">If true, deletes all groups owned by the user. If false, reassigns ownership.</param>
        /// <param name="reassignLeaderToUserId">Required when deleteOwnedGroups is false. The new owner for the groups.</param>
        /// <returns>True if user was deleted, false if user doesn't exist</returns>
        public async Task<bool> DeleteAsync(Guid userId, bool deleteOwnedGroups = true, Guid? reassignLeaderToUserId = null, bool useUserManager = false)
        {
            // Check if user exists
            if (!await TIdentityUser.ExistsAsync(new TIdentityUserPrimaryKey(userId)))
            {
                return false;
            }

            // Begin transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                bool result = await DeleteUserInternalAsync(userId, deleteOwnedGroups, reassignLeaderToUserId, useUserManager);
                TransactionHelper.CommitTransaction();
                return result;
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError(ex, "Deep deletion failed for user {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Internal helper method for user deletion without transaction management
        /// </summary>
        private async Task<bool> DeleteUserInternalAsync(Guid userId, bool deleteOwnedGroups = true, Guid? reassignLeaderToUserId = null, bool useUserManager = false)
        {
            _logger.LogInformation("Starting deep deletion of user {UserId}", userId);

            // Get user data before deletion
            var user = await TIdentityUser.SelectOneAsync(new TIdentityUserPrimaryKey(userId));
            if (user == null)
            {
                return false;
            }

            // A) Handle group ownership
            var ownedGroups = await TGroup.SelectByFieldAsync("LeaderTIdentityUserId", userId);

            if (ownedGroups.Any())
            {
                if (deleteOwnedGroups)
                {
                    // Option 1: Delete all owned groups
                    _logger.LogDebug("User owns {Count} groups - deleting all", ownedGroups.Count);

                    foreach (var group in ownedGroups)
                    {
                        await DeleteGroupAsync(group.Key!.Value);
                    }
                }
                else
                {
                    // Option 2: Reassign group ownership
                    if (reassignLeaderToUserId == null || reassignLeaderToUserId == Guid.Empty)
                    {
                        throw new ArgumentException(
                            "When deleteOwnedGroups is false, reassignLeaderToUserId must be provided and cannot be empty");
                    }

                    // Verify new leader exists
                    if (!await TIdentityUser.ExistsAsync(new TIdentityUserPrimaryKey(reassignLeaderToUserId.Value)))
                    {
                        throw new ArgumentException(
                            $"New leader user {reassignLeaderToUserId} does not exist in database");
                    }

                    _logger.LogDebug("Reassigning {Count} groups to new leader {NewLeaderId}",
                        ownedGroups.Count, reassignLeaderToUserId);

                    // Reassign ownership
                    foreach (var group in ownedGroups)
                    {
                        group.LeaderTIdentityUserId = reassignLeaderToUserId.Value;
                        group.LastUpdatedBy = "System-UserDeletion";
                        await group.UpdateAsync();
                    }
                }
            }

            // B) Delete user's leaderboard records (not in groups being deleted)
            var allLeaderboardRecordKeys = new List<Guid>();

            // Get leaderboard records directly linked to user
            var userLeaderboards = await TLeaderboardRecord.SelectByFieldAsync("TIdentityUserId", userId);
            allLeaderboardRecordKeys.AddRange(userLeaderboards.Select(lr => lr.Key!.Value));

            // Delete direct leaderboard records
            foreach (var leaderboardKey in allLeaderboardRecordKeys.Distinct())
            {
                await TLeaderboardRecordPerRound.DeleteAllByForeignKeyTLeaderboardRecordKeyAsync(
                    new TLeaderboardRecordPrimaryKey(leaderboardKey));
            }
            foreach (var leaderboardKey in allLeaderboardRecordKeys.Distinct())
            {
                await TLeaderboardRecord.DeleteAsync(new TLeaderboardRecordPrimaryKey(leaderboardKey));
            }
            _logger.LogDebug("Deleted {Count} direct leaderboard records for user {UserId}", allLeaderboardRecordKeys.Distinct().Count(), userId);

            // C) Delete user's message board posts (by user)
            var messageBoardItems = await TMessageBoardItem.SelectByFieldAsync("TIdentityUserId", userId);
            foreach (var item in messageBoardItems)
            {
                await TMessageBoardItem.DeleteAsync(new TMessageBoardItemPrimaryKey(item.Key!.Value));
            }
            _logger.LogDebug("Deleted {Count} message board items for user {UserId}", messageBoardItems.Count, userId);

            // D) Delete user's payment records (not in deleted groups)
            var paymentRecords = await TPaymentRecord.SelectByFieldAsync("TIdentityUserId", userId);
            foreach (var payment in paymentRecords)
            {
                await TPaymentRecord.DeleteAsync(new TPaymentRecordPrimaryKey(payment.Key!.Value));
            }
            _logger.LogDebug("Deleted {Count} payment records for user {UserId}", paymentRecords.Count, userId);

            // E) Delete user's entries and their leaderboards (not in deleted groups)
            var fantasyEntries = await TFantasyEntry.SelectByFieldAsync("TIdentityUserId", userId);
            var traditionalEntries = await TTraditionalEntry.SelectByFieldAsync("TIdentityUserId", userId);
            var randomPickEntries = await TRandomPickEntry.SelectByFieldAsync("TIdentityUserId", userId);

            var fantasyEntryKeys = fantasyEntries.Select(fe => fe.Key!.Value).ToList();
            var traditionalEntryKeys = traditionalEntries.Select(te => te.Key!.Value).ToList();
            var randomPickEntryKeys = randomPickEntries.Select(rpe => rpe.Key!.Value).ToList();

            // Use helper method to delete entries and their leaderboards
            await DeleteEntriesAndLeaderboardsAsync(fantasyEntryKeys, traditionalEntryKeys, randomPickEntryKeys);

            // F) Delete user's group memberships (in other groups)
            var groupToUsers = await TGroupToUser.SelectByFieldAsync("TIdentityUserId", userId);
            foreach (var g2u in groupToUsers)
            {
                await TGroupToUser.DeleteAsync(new TGroupToUserPrimaryKey(g2u.Key!.Value));
            }

            // Delete group invitations by TIdentityUserId
            var groupInvites = await TGroupUserInvite.SelectByFieldAsync("TIdentityUserId", userId);
            foreach (var invite in groupInvites)
            {
                await TGroupUserInvite.DeleteAsync(new TGroupUserInvitePrimaryKey(invite.Key!.Value));
            }

            // MOTB-12691: Also delete invites by Email (for invites created before user registered)
            var emailInvitesDeleted = 0;
            if (!string.IsNullOrEmpty(user.Email))
            {
                var emailInvites = await TGroupUserInvite.SelectByFieldAsync("Email", user.Email);
                foreach (var invite in emailInvites)
                {
                    await TGroupUserInvite.DeleteAsync(new TGroupUserInvitePrimaryKey(invite.Key!.Value));
                    emailInvitesDeleted++;
                }
            }

            _logger.LogDebug("Deleted group relationships (Memberships: {Memberships}, Invites by ID: {InvitesById}, Invites by Email: {InvitesByEmail}) for user {UserId}",
                groupToUsers.Count, groupInvites.Count, emailInvitesDeleted, userId);

            if (!useUserManager)
            {
                // G) Delete Identity helper tables
                // Check if tables exist and delete records
                try
                {
                    var logins = await TIdentityLogin.SelectByFieldAsync("UserId", userId);
                    foreach (var login in logins)
                    {
                        if (login.Id.HasValue)
                        {
                            await TIdentityLogin.DeleteAsync(new TIdentityLoginPrimaryKey(login.Id.Value));
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogDebug("TIdentityLogin deletion skipped: {Message}", ex.Message);
                }

                try
                {
                    var userRoles = await TIdentityUserRole.SelectByFieldAsync("UserId", userId);
                    foreach (var userRole in userRoles)
                    {
                        if (userRole.Id.HasValue)
                        {
                            await TIdentityUserRole.DeleteAsync(new TIdentityUserRolePrimaryKey(userRole.Id.Value));
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogDebug("TIdentityUserRole deletion skipped: {Message}", ex.Message);
                }

                try
                {
                    var userClaims = await TIdentityUserClaim.SelectByFieldAsync("UserId", userId);
                    foreach (var claim in userClaims)
                    {
                        await TIdentityUserClaim.DeleteAsync(new TIdentityUserClaimPrimaryKey(claim.Id));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogDebug("TIdentityUserClaim deletion skipped: {Message}", ex.Message);
                }


                // H) Finally, delete the user itself
                await TIdentityUser.DeleteAsync(new TIdentityUserPrimaryKey(userId));
                _logger.LogDebug("Deleted user record {UserId}", userId);
            }

            _logger.LogInformation("Successfully completed deep deletion of user {UserId}", userId);
            return true;
        }

        /// <summary>
        /// Deletes all fake users from the system
        /// </summary>
        /// <returns>Number of users deleted</returns>
        public async Task<int> DeleteAllFakeUsersAsync()
        {
            TransactionHelper.BeginTransaction();
            try
            {
                _logger.LogInformation("Starting deletion of all fake users");

                // Get all fake users
                var fakeUsers = await TIdentityUser.SelectByFieldAsync("FakeUser", 1);
                var totalCount = fakeUsers.Count;

                if (totalCount == 0)
                {
                    _logger.LogInformation("No fake users found to delete");
                    TransactionHelper.CommitTransaction();
                    return 0;
                }

                _logger.LogInformation("Found {Count} fake users to delete", totalCount);

                int deletedCount = 0;
                foreach (var fakeUser in fakeUsers)
                {
                    try
                    {
                        if (fakeUser.Id.HasValue)
                        {
                            // Use internal method to avoid nested transactions
                            await DeleteUserInternalAsync(fakeUser.Id.Value, deleteOwnedGroups: true);
                            deletedCount++;

                            if (deletedCount % 10 == 0)
                            {
                                _logger.LogDebug("Deleted {Current}/{Total} fake users", deletedCount, totalCount);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to delete fake user {UserId}", fakeUser.Id);
                        throw;
                    }
                }

                TransactionHelper.CommitTransaction();
                _logger.LogInformation("Successfully deleted {Count} fake users", deletedCount);
                return deletedCount;
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError(ex, "Batch deletion of fake users failed");
                throw;
            }
        }

        /// <summary>
        /// Deletes all fake users associated with a specific tournament
        /// </summary>
        /// <param name="tournamentKey">The tournament key</param>
        /// <returns>Number of users deleted</returns>
        public async Task<int> DeleteFakeUsersForTournamentAsync(Guid tournamentKey)
        {
            TransactionHelper.BeginTransaction();
            try
            {
                _logger.LogInformation("Starting deletion of fake users for tournament {TournamentKey}", tournamentKey);

                // Get all fake users linked to this tournament
                var fakeUserIds = await GetFakeUsersForTournamentAsync(tournamentKey);
                var totalCount = fakeUserIds.Count;

                if (totalCount == 0)
                {
                    _logger.LogInformation("No fake users found for tournament {TournamentKey}", tournamentKey);
                    TransactionHelper.CommitTransaction();
                    return 0;
                }

                _logger.LogInformation("Found {Count} fake users for tournament {TournamentKey}", totalCount, tournamentKey);

                int deletedCount = 0;
                foreach (var userId in fakeUserIds)
                {
                    try
                    {
                        // Use internal method to avoid nested transactions
                        await DeleteUserInternalAsync(userId, deleteOwnedGroups: true);
                        deletedCount++;

                        if (deletedCount % 10 == 0)
                        {
                            _logger.LogDebug("Deleted {Current}/{Total} fake users for tournament {TournamentKey}",
                                deletedCount, totalCount, tournamentKey);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to delete fake user {UserId} for tournament {TournamentKey}",
                            userId, tournamentKey);
                        throw;
                    }
                }

                TransactionHelper.CommitTransaction();
                _logger.LogInformation("Successfully deleted {Count} fake users for tournament {TournamentKey}",
                    deletedCount, tournamentKey);
                return deletedCount;
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError(ex, "Batch deletion of fake users for tournament {TournamentKey} failed", tournamentKey);
                throw;
            }
        }

        /// <summary>
        /// Gets all fake user IDs linked to a specific tournament
        /// </summary>
        /// <param name="tournamentKey">The tournament key</param>
        /// <returns>List of fake user IDs</returns>
        private async Task<List<Guid>> GetFakeUsersForTournamentAsync(Guid tournamentKey)
        {
            var fakeUserIds = new HashSet<Guid>();

            // Get all GroupToTournament records for this tournament
            var groupToTournaments = await TGroupToTournament.SelectAllByForeignKeyTTournamentKeyAsync(
                new TTournamentPrimaryKey(tournamentKey));

            foreach (var g2t in groupToTournaments)
            {
                // Get the group
                var group = await TGroup.SelectOneAsync(new TGroupPrimaryKey(g2t.TGroupKey));
                if (group != null)
                {
                    // Check if group leader is a fake user
                    var leader = await TIdentityUser.SelectOneAsync(new TIdentityUserPrimaryKey(group.LeaderTIdentityUserId));
                    if (leader != null && leader.FakeUser.HasValue && leader.FakeUser.Value && leader.Id.HasValue)
                    {
                        fakeUserIds.Add(leader.Id.Value);
                    }

                    // Get all group members
                    var groupMembers = await TGroupToUser.SelectByFieldAsync("TGroupKey", group.Key!.Value);
                    foreach (var member in groupMembers)
                    {
                        var memberUser = await TIdentityUser.SelectOneAsync(new TIdentityUserPrimaryKey(member.TIdentityUserId));
                        if (memberUser != null && memberUser.FakeUser.HasValue && memberUser.FakeUser.Value && memberUser.Id.HasValue)
                        {
                            fakeUserIds.Add(memberUser.Id.Value);
                        }
                    }
                }
            }

            return fakeUserIds.ToList();
        }

        /// <summary>
        /// Deep deletes a group and all associated data (inline helper method)
        /// </summary>
        /// <param name="groupKey">The group key to delete</param>
        private async Task DeleteGroupAsync(Guid groupKey)
        {
            _logger.LogDebug("Deleting group {GroupKey}", groupKey);

            // Get group and remember its message board
            var group = await TGroup.SelectOneAsync(new TGroupPrimaryKey(groupKey));
            if (group == null)
            {
                return;
            }

            var groupBoardKey = group.TMessageBoardKey;

            // 1) Delete memberships and invitations
            await TGroupToUser.DeleteAllByForeignKeyTGroupKeyAsync(new TGroupPrimaryKey(groupKey));
            await TGroupUserInvite.DeleteAllByForeignKeyTGroupKeyAsync(new TGroupPrimaryKey(groupKey));

            // 2) Delete payment records for this group
            var groupPayments = await TPaymentRecord.SelectByFieldAsync("TGroupKey", groupKey);
            foreach (var payment in groupPayments)
            {
                await TPaymentRecord.DeleteAsync(new TPaymentRecordPrimaryKey(payment.Key!.Value));
            }

            // 3) Get all GroupToTournament records and their dependencies
            var g2tRecords = await TGroupToTournament.SelectAllByForeignKeyTGroupKeyAsync(new TGroupPrimaryKey(groupKey));
            var g2tMessageBoardKeys = g2tRecords.Select(g2t => g2t.TMessageBoard).Where(mb => mb != Guid.Empty).ToList();

            // 3a) Collect all entries for this group's tournaments
            var fantasyEntryKeys = new List<Guid>();
            var traditionalEntryKeys = new List<Guid>();
            var randomPickEntryKeys = new List<Guid>();

            foreach (var g2t in g2tRecords)
            {
                var fantasyEntries = await TFantasyEntry.SelectByFieldAsync("TGroupToTournamentKey", g2t.Key);
                fantasyEntryKeys.AddRange(fantasyEntries.Select(fe => fe.Key!.Value));

                var traditionalEntries = await TTraditionalEntry.SelectByFieldAsync("TGroupToTournamentKey", g2t.Key);
                traditionalEntryKeys.AddRange(traditionalEntries.Select(te => te.Key!.Value));

                var randomPickEntries = await TRandomPickEntry.SelectByFieldAsync("TGroupToTournamentKey", g2t.Key);
                randomPickEntryKeys.AddRange(randomPickEntries.Select(rpe => rpe.Key!.Value));
            }

            // Use helper method to delete entries and leaderboards
            await DeleteEntriesAndLeaderboardsAsync(fantasyEntryKeys, traditionalEntryKeys, randomPickEntryKeys);

            // 3b) Delete G2T message board items
            foreach (var mbKey in g2tMessageBoardKeys)
            {
                await DeleteMessageBoardItemsAsync(mbKey);
            }

            // 3c) Delete GroupToTournament records
            foreach (var g2t in g2tRecords)
            {
                await TGroupToTournament.DeleteAsync(new TGroupToTournamentPrimaryKey(g2t.Key!.Value));
            }

            // 3d) Delete G2T message boards (if not referenced elsewhere)
            foreach (var mbKey in g2tMessageBoardKeys)
            {
                // Check if board is referenced by other entities
                var groupsUsingBoard = await TGroup.SelectByFieldAsync("TMessageBoardKey", mbKey);
                var otherG2T = await TGroupToTournament.SelectByFieldAsync("TMessageBoard", mbKey);
                var otgt = await TOfficialTournamentToGameType.SelectByFieldAsync("TMessageBoard", mbKey);

                if (!groupsUsingBoard.Any() && !otherG2T.Any() && !otgt.Any())
                {
                    await TMessageBoard.DeleteAsync(new TMessageBoardPrimaryKey(mbKey));
                }
            }

            // 4) Delete group's own message board items
            await DeleteMessageBoardItemsAsync(groupBoardKey);

            // 5) Delete the group itself
            await TGroup.DeleteAsync(new TGroupPrimaryKey(groupKey));

            // 6) Delete group's message board (if not referenced elsewhere)
            var groupsUsingGroupBoard = await TGroup.SelectByFieldAsync("TMessageBoardKey", groupBoardKey);
            var g2tUsingGroupBoard = await TGroupToTournament.SelectByFieldAsync("TMessageBoard", groupBoardKey);
            var otgtUsingGroupBoard = await TOfficialTournamentToGameType.SelectByFieldAsync("TMessageBoard", groupBoardKey);

            if (!groupsUsingGroupBoard.Any() && !g2tUsingGroupBoard.Any() && !otgtUsingGroupBoard.Any())
            {
                await TMessageBoard.DeleteAsync(new TMessageBoardPrimaryKey(groupBoardKey));
            }

            _logger.LogDebug("Completed deletion of group {GroupKey}", groupKey);
        }

        /// <summary>
        /// Helper method to delete entries and their associated leaderboard records
        /// </summary>
        private async Task DeleteEntriesAndLeaderboardsAsync(
            List<Guid> fantasyEntryKeys,
            List<Guid> traditionalEntryKeys,
            List<Guid> randomPickEntryKeys)
        {
            // Collect all leaderboard records for these entries
            var leaderboardKeys = new List<Guid>();

            foreach (var feKey in fantasyEntryKeys)
            {
                var leaderboards = await TLeaderboardRecord.SelectByFieldAsync("TFantasyEntryKey", feKey);
                leaderboardKeys.AddRange(leaderboards.Select(lr => lr.Key!.Value));
            }

            foreach (var teKey in traditionalEntryKeys)
            {
                var leaderboards = await TLeaderboardRecord.SelectByFieldAsync("TTraditionalEntryKey", teKey);
                leaderboardKeys.AddRange(leaderboards.Select(lr => lr.Key!.Value));
            }

            // Delete leaderboard records (children first)
            foreach (var lrKey in leaderboardKeys.Distinct())
            {
                await TLeaderboardRecordPerRound.DeleteAllByForeignKeyTLeaderboardRecordKeyAsync(
                    new TLeaderboardRecordPrimaryKey(lrKey));
            }
            foreach (var lrKey in leaderboardKeys.Distinct())
            {
                await TLeaderboardRecord.DeleteAsync(new TLeaderboardRecordPrimaryKey(lrKey));
            }

            // Delete fantasy drafted teams and entries
            foreach (var feKey in fantasyEntryKeys)
            {
                await TFantasyDraftedTeam.DeleteAllByForeignKeyTFantasyEntryKeyAsync(
                    new TFantasyEntryPrimaryKey(feKey));
            }
            foreach (var feKey in fantasyEntryKeys)
            {
                await TFantasyEntry.DeleteAsync(new TFantasyEntryPrimaryKey(feKey));
            }

            // Delete traditional entries
            foreach (var teKey in traditionalEntryKeys)
            {
                await TTraditionalEntry.DeleteAsync(new TTraditionalEntryPrimaryKey(teKey));
            }

            // Delete random pick entries
            foreach (var rpeKey in randomPickEntryKeys)
            {
                await TRandomPickEntry.DeleteAsync(new TRandomPickEntryPrimaryKey(rpeKey));
            }

            _logger.LogDebug("Deleted entries (Fantasy: {Fantasy}, Traditional: {Traditional}, RandomPick: {RandomPick}) and {Leaderboards} leaderboard records",
                fantasyEntryKeys.Count, traditionalEntryKeys.Count, randomPickEntryKeys.Count, leaderboardKeys.Distinct().Count());
        }

        /// <summary>
        /// Helper method to delete message board items for a specific message board
        /// </summary>
        private async Task DeleteMessageBoardItemsAsync(Guid messageBoardKey)
        {
            var itemsCount =
                await TMessageBoardItem.SelectAllCountByForeignKeyTMessageBoardKeyAsync(
                    new TMessageBoardPrimaryKey(messageBoardKey));
            await TMessageBoardItem.DeleteAllByForeignKeyTMessageBoardKeyAsync(
                new TMessageBoardPrimaryKey(messageBoardKey));
            _logger.LogDebug("Deleted {Count} message board items for board {BoardKey}", itemsCount, messageBoardKey);
        }

        /// <summary>
        /// Gets all tournament keys that have fake users participating (either as group members or leaders)
        /// </summary>
        /// <returns>List of tournament keys with fake users</returns>
        public async Task<List<Guid>> GetTournamentsWithFakeUsersAsync()
        {
            _logger.LogInformation("Getting tournaments with fake users");

            var tournamentKeys = new HashSet<Guid>();

            try
            {
                // Get all fake users
                var fakeUsers = await TIdentityUser.SelectByFieldAsync("FakeUser", 1);
                _logger.LogDebug("Found {Count} fake users in system", fakeUsers.Count());

                foreach (var fakeUser in fakeUsers)
                {
                    if (!fakeUser.Id.HasValue)
                    {
                        continue;
                    }

                    // Find groups where this fake user is a leader
                    var leaderGroups = await TGroup.SelectByFieldAsync("LeaderTIdentityUserId", fakeUser.Id.Value);
                    foreach (var group in leaderGroups)
                    {
                        if (group.Key.HasValue)
                        {
                            // Find tournaments for this group
                            var g2t = await TGroupToTournament.SelectByFieldAsync("TGroupKey", group.Key.Value);
                            foreach (var item in g2t)
                            {
                                tournamentKeys.Add(item.TTournamentKey);
                            }
                        }
                    }

                    // Find groups where this fake user is a member
                    var memberGroups = await TGroupToUser.SelectByFieldAsync("TIdentityUserId", fakeUser.Id.Value);
                    foreach (var g2u in memberGroups)
                    {
                        // Find tournaments for this group
                        var g2t = await TGroupToTournament.SelectByFieldAsync("TGroupKey", g2u.TGroupKey);
                        foreach (var item in g2t)
                        {
                            tournamentKeys.Add(item.TTournamentKey);
                        }
                    }
                }

                _logger.LogInformation("Found {Count} tournaments with fake users", tournamentKeys.Count);
                return tournamentKeys.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get tournaments with fake users");
                throw;
            }
        }

        public async Task<bool> UnlockUserAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return false;

            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);
            return true;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="dbUser"></param>
        /// <returns></returns>
        private UserDTO CreateDTOForFetch(TIdentityUser dbUser)
        {
            var user = _userManager.FindByNameAsync(dbUser.Username).GetAwaiter().GetResult();

            var activeRole = string.Empty;
            if (user != null)
            {
                activeRole = _userManager.GetRolesAsync(user).GetAwaiter().GetResult().FirstOrDefault();
            }

            var dto = new UserDTO();
            // Identity
            dto.Id = dbUser.Id;
            dto.Username = dbUser.Username;
            dto.Email = dbUser.Email;
            dto.EmailConfirmed = dbUser.EmailConfirmed;
            dto.PhoneNumber = dbUser.PhoneNumber ?? string.Empty;
            dto.PhoneNumberConfirmed = dbUser.PhoneNumberConfirmed;
            dto.TwoFactorEnabled = dbUser.TwoFactorEnabled;
            dto.IsLockedOut = dbUser.LockoutEnd.HasValue;
            dto.TermsAccepted = dbUser.TermsAccepted ?? false;
            dto.ActiveRole = activeRole ?? string.Empty; // CSLA
            dto.TStateProvinceKey = dbUser.TStateProvinceKey;
            dto.TCountryKey = dbUser.TCountryKey;
            dto.StreetAddress1 = dbUser.StreetAddress1;
            dto.StreetAddress2 = dbUser.StreetAddress2 ?? string.Empty;
            dto.FirstName = dbUser.FirstName;
            dto.LastName = dbUser.LastName;
            dto.City = dbUser.City;
            dto.ZipPostalCode = dbUser.ZipPostalCode;
            dto.DateLastAccessed = dbUser.DateLastAccessed;
            dto.DateJoined = dbUser.DateJoined;
            dto.FakeUser = dbUser.FakeUser ?? false;
            return dto;
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="userListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(UserListQueryPageObject userListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(userListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{userListQueryPageObject.SortBy}]{GetSortDirection(userListQueryPageObject.SortDirection)}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sortDirection"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        private string GetSortDirection(SortDirection sortDirection) => sortDirection switch
        {
            SortDirection.Ascending => " ASC",
            SortDirection.Descending => " DESC",
            SortDirection.Auto => string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(sortDirection), sortDirection, null)
        };

        /// <summary>
        /// 
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        private static string AppendCondition(string predict, string condition)
        {
            return string.IsNullOrEmpty(predict) ? $"({condition})" : $"{predict} AND ({condition})";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(UserListQueryPageObject userListQueryPageObject)
        {
            var predict = string.Empty;

            if (!string.IsNullOrEmpty(userListQueryPageObject.UsernameSearchTerm))
            {
                var dbName = $"({TIdentityUserFields.Username} LIKE '%{userListQueryPageObject.UsernameSearchTerm}%')";
                predict = AppendCondition(predict, dbName);
            }

            if (!string.IsNullOrEmpty(userListQueryPageObject.EmailSearchTerm))
            {
                var dbName = $"({TIdentityUserFields.Email} LIKE '%{userListQueryPageObject.EmailSearchTerm}%')";
                predict = AppendCondition(predict, dbName);
            }

            if (!string.IsNullOrEmpty(userListQueryPageObject.FirstNameSearchTerm))
            {
                var dbName = $"({TIdentityUserFields.FirstName} LIKE '%{userListQueryPageObject.FirstNameSearchTerm}%')";
                predict = AppendCondition(predict, dbName);
            }

            if (!string.IsNullOrEmpty(userListQueryPageObject.LastNameSearchTerm))
            {
                var dbName = $"({TIdentityUserFields.LastName} LIKE '%{userListQueryPageObject.LastNameSearchTerm}%')";
                predict = AppendCondition(predict, dbName);
            }

            if (!string.IsNullOrEmpty(userListQueryPageObject.FakeUserSearchTerm))
            {
                switch (userListQueryPageObject.FakeUserSearchTerm)
                {
                    case "1":
                    {
                        var dbName = $"({TIdentityUserFields.FakeUser} = 1)";
                        predict = AppendCondition(predict, dbName);
                        break;
                    }
                    case "0":
                    {
                        var dbName = $"({TIdentityUserFields.FakeUser} = 0)";
                        predict = AppendCondition(predict, dbName);
                        break;
                    }
                }
            }

            return predict;
        }
    }
}
