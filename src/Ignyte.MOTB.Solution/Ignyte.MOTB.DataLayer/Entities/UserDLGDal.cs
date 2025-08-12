using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Users.Model;
using Ignyte.MOTB.DataAccess.Users.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class UserDLGDal : IUserDal
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private ILogger<UserDLGDal> _logger;

        public UserDLGDal(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<UserDLGDal> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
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
                        _logger.LogError("User for {Identifier} doe not exist", identifier);
                        return await Task.FromResult(new ApplicationUser());
                    }

                    if (password != null)
                    {
                        var result = await _signInManager.PasswordSignInAsync(user.Username, password, isPersistent: false,
                            lockoutOnFailure: false);
                        
                        if (result.Succeeded)
                        {
                            {
                                var activeRole = (await _userManager.GetRolesAsync(user)).FirstOrDefault();
                                user.ActiveRole = activeRole ?? string.Empty;
                                user.IsNotAllowed = result.IsNotAllowed;
                                user.IsLockedOut = result.IsLockedOut;
                                user.RequiresTwoFactor = result.RequiresTwoFactor;
                                user.Succeeded = result.Succeeded;
                            }

                            return await Task.FromResult(user);
                        }

                        return await Task.FromResult(new ApplicationUser()
                        {
                            IsNotAllowed = result.IsNotAllowed,
                            IsLockedOut = result.IsLockedOut,
                            RequiresTwoFactor = result.RequiresTwoFactor,
                            Succeeded = result.Succeeded
                        });
                    }

                    _logger.LogError("Value for password is null");
                    return await Task.FromResult(new ApplicationUser());
                }

                _logger.LogError("Value for identifier is null");
                return await Task.FromResult(new ApplicationUser());
            }
            catch (Exception ex)
            { 
                _logger.LogError("Error on Fetch Async for {Identifier} and {Password}, with {ExceptionObject}", identifier, password, ex);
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
            if (string.IsNullOrEmpty(predict))
            {
                return TIdentityUser.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTOForFetch(element))
                    .ToList();
            }
            else
            {
                return TIdentityUser.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => CreateDTOForFetch(element))
                    .ToList();
            }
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
            if (string.IsNullOrEmpty(predict))
            {
                return (await TIdentityUser.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTOForFetch(element))
                    .ToList();
            }
            else
            {
                return (await TIdentityUser.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => CreateDTOForFetch(element))
                    .ToList();
            }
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