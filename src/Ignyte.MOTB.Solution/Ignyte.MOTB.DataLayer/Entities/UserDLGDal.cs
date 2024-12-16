using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Users.Model;
using Ignyte.MOTB.DataAccess.Users.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class UserDLGDal : IUserDal
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public UserDLGDal(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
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
                    IsLockedOut = user.LockoutEnd.HasValue
                };

            return users.ToList();
            }

        public async Task<ApplicationUser?> FetchAsync(string? username, string? password)
        {
            try
            {
                var result = await _signInManager.PasswordSignInAsync(username, password, isPersistent: false,
                    lockoutOnFailure: false);


                if (result.Succeeded)
                {
                    var user = await _userManager.FindByNameAsync(username);

                    if (user != null)
                    {
                        var activeRole = _userManager.GetRolesAsync(user).GetAwaiter().GetResult().FirstOrDefault();
                        user.ActiveRole = activeRole ?? string.Empty;
                        user.IsNotAllowed = result.IsNotAllowed;
                        user.IsLockedOut = result.IsLockedOut;
                        user.RequiresTwoFactor = result.RequiresTwoFactor;
                        user.Succeeded = result.Succeeded;
                    }

                    return user;
                }
                else
                {
                    return await Task.FromResult<ApplicationUser>(new ApplicationUser()
                    {
                        IsNotAllowed = result.IsNotAllowed,
                        IsLockedOut = result.IsLockedOut,
                        RequiresTwoFactor = result.RequiresTwoFactor,
                        Succeeded = result.Succeeded
                    });
                }
            }
            catch (Exception ex)
            { 
                return await Task.FromResult<ApplicationUser>(null);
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
            return dbUsers.Select(CreateDTOForFetch).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public async Task<List<UserDTO>> FetchListAsync(string? username)
        {
            var dbUsers = await TIdentityUser.SelectByFieldAsync("Username", username);
            return dbUsers.Select(CreateDTOForFetch).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<UserDTO>> FetchListAsync(Guid? id)
        {
            var dbUsers = await TIdentityUser.SelectByFieldAsync("Id", id);
            return dbUsers.Select(CreateDTOForFetch).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<UserDTO> FetchList()
        {
            var dbUsers = TIdentityUser.SelectAll();
            return dbUsers.Select(CreateDTOForFetch).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public List<UserDTO> FetchList(string? username)
        {
            var dbUsers = TIdentityUser.SelectByField("Username", username);
            return dbUsers.Select(CreateDTOForFetch).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<UserDTO> FetchList(Guid? id)
        {
            var dbUsers = TIdentityUser.SelectByField("Id", id);
            return dbUsers.Select(CreateDTOForFetch).ToList();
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

                    var dbUserTotalCount = await TIdentityUser.SelectAllCountByPredictAsync(predict);

                    // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                    var sortByWithDirection = string.IsNullOrWhiteSpace(userListQueryPageObject.SortBy) ? string.Empty : $"[{userListQueryPageObject.SortBy}]{GetSortDirection(userListQueryPageObject.SortDirection)}";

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

                    var dbUserDTOList = (await TIdentityUser.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection)).Select(CreateDTOForFetch).ToList();

                    return new UserListWithTotalCountModel() { TotalCount = dbUserTotalCount, UserList = dbUserDTOList };
                }
            }
            else
            {
                throw new Exception($"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {userListQueryPageObject.Take}, pageCountParameter: {userListQueryPageObject.Skip}");
            }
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

                    var dbUserTotalCount = TIdentityUser.SelectAllCountByPredict(predict);

                    // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                    var sortByWithDirection = string.IsNullOrWhiteSpace(userListQueryPageObject.SortBy) ? string.Empty : $"[{userListQueryPageObject.SortBy}]{GetSortDirection(userListQueryPageObject.SortDirection)}";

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

                    var dbUserDTOList = (TIdentityUser.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)).Select(CreateDTOForFetch).ToList();

                    return new UserListWithTotalCountModel() { TotalCount = dbUserTotalCount, UserList = dbUserDTOList };
                }
            }
            else
            {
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

                return await TIdentityUser.SelectAllCountByPredictAsync(predict);
            }
            else
            {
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

                return TIdentityUser.SelectAllCountByPredict(predict);
            }
            else
            {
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
                throw new Exception("User not found in database");
            }
        }

        // Support methods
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
        /// <param name="userListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(UserListQueryPageObject userListQueryPageObject)
        {
            return $"[Username] LIKE '%{userListQueryPageObject.UsernameSearchTerm}%' AND [Email] LIKE '%{userListQueryPageObject.EmailSearchTerm}%' AND [FirstName] LIKE '%{userListQueryPageObject.FirstNameSearchTerm}%' AND [LastName] LIKE '%{userListQueryPageObject.LastNameSearchTerm}%'";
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

            return new UserDTO
            {
                // Identity
                Id = dbUser.Id,
                Username = dbUser.Username,
                Email = dbUser.Email,
                EmailConfirmed = dbUser.EmailConfirmed,
                PhoneNumber = dbUser.PhoneNumber,
                PhoneNumberConfirmed = dbUser.PhoneNumberConfirmed,
                TwoFactorEnabled = dbUser.TwoFactorEnabled,
                ActiveRole = activeRole ?? string.Empty,

                // CSLA
                TStateProvinceKey = dbUser.TStateProvinceKey,
                TCountryKey = dbUser.TCountryKey,
                StreetAddress1 = dbUser.StreetAddress1,
                StreetAddress2 = dbUser.StreetAddress2,
                FirstName = dbUser.FirstName,
                LastName = dbUser.LastName,
                City = dbUser.City,
                ZipPostalCode = dbUser.ZipPostalCode,
                DateLastAccessed = dbUser.DateLastAccessed,
                DateJoined = dbUser.DateJoined
            };
        }
    }
}