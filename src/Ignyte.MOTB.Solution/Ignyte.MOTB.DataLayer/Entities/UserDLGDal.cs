using Ignyte.MOTB.DataAccess.Settings.Query;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Users.Model;
using Ignyte.MOTB.DataAccess.Users.Query;
using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class UserDLGDal : IUserDal
    {
        public async Task<UserDTO> FetchAsync(Guid? id)
        {
            TIdentityUsers dbUsers = await TIdentityUser.SelectByFieldAsync("Id", id);

            if (dbUsers.Count > 1)
            {
                throw new Exception($"More than 1 user found in the database");
            }

            var result =
                new UserDTO
                {
                    // Identity
                    Id = dbUsers[0].Id,
                    Username = dbUsers[0].Username,
                    Email = dbUsers[0].Email,
                    EmailConfirmed = dbUsers[0].EmailConfirmed,
                    PhoneNumber = dbUsers[0].PhoneNumber,
                    PhoneNumberConfirmed = dbUsers[0].PhoneNumberConfirmed,
                    TwoFactorEnabled = dbUsers[0].TwoFactorEnabled,

                    // CSLA
                    TStateProvinceKey = dbUsers[0].TStateProvinceKey,
                    TCountryKey = dbUsers[0].TCountryKey,
                    StreetAddress1 = dbUsers[0].StreetAddress1,
                    StreetAddress2 = dbUsers[0].StreetAddress2,
                    FirstName = dbUsers[0].FirstName,
                    LastName = dbUsers[0].LastName,
                    City = dbUsers[0].City,
                    ZipPostalCode = dbUsers[0].ZipPostalCode,
                    DateLastAccessed = dbUsers[0].DateLastAccessed,
                    DateJoined = dbUsers[0].DateJoined
                };

            return result;
        }
        public async Task<UserDTO> FetchAsync(string? username)
        {
            TIdentityUsers dbUsers = await TIdentityUser.SelectByFieldAsync("Username", username);


            if (dbUsers.Count > 1)
            {
                throw new Exception($"More than 1 user found in the database");
            }

            var result =
                new UserDTO
                {
                    // Identity
                    Id = dbUsers[0].Id,
                    Username = dbUsers[0].Username,
                    Email = dbUsers[0].Email,
                    EmailConfirmed = dbUsers[0].EmailConfirmed,
                    PhoneNumber = dbUsers[0].PhoneNumber,
                    PhoneNumberConfirmed = dbUsers[0].PhoneNumberConfirmed,
                    TwoFactorEnabled = dbUsers[0].TwoFactorEnabled,

                    // CSLA
                    TStateProvinceKey = dbUsers[0].TStateProvinceKey,
                    TCountryKey = dbUsers[0].TCountryKey,
                    StreetAddress1 = dbUsers[0].StreetAddress1,
                    StreetAddress2 = dbUsers[0].StreetAddress2,
                    FirstName = dbUsers[0].FirstName,
                    LastName = dbUsers[0].LastName,
                    City = dbUsers[0].City,
                    ZipPostalCode = dbUsers[0].ZipPostalCode,
                    DateLastAccessed = dbUsers[0].DateLastAccessed,
                    DateJoined = dbUsers[0].DateJoined
                };

            return result;
        }

        public UserDTO Fetch(Guid? id)
        {
            TIdentityUsers dbUsers = TIdentityUser.SelectByField("Id", id);

            if (dbUsers.Count > 1)
            {
                throw new Exception($"More than 1 user found in the database");
            }

            var result =
                new UserDTO
                {
                    // Identity
                    Id = dbUsers[0].Id,
                    Username = dbUsers[0].Username,
                    Email = dbUsers[0].Email,
                    EmailConfirmed = dbUsers[0].EmailConfirmed,
                    PhoneNumber = dbUsers[0].PhoneNumber,
                    PhoneNumberConfirmed = dbUsers[0].PhoneNumberConfirmed,
                    TwoFactorEnabled = dbUsers[0].TwoFactorEnabled,

                    // CSLA
                    TStateProvinceKey = dbUsers[0].TStateProvinceKey,
                    TCountryKey = dbUsers[0].TCountryKey,
                    StreetAddress1 = dbUsers[0].StreetAddress1,
                    StreetAddress2 = dbUsers[0].StreetAddress2,
                    FirstName = dbUsers[0].FirstName,
                    LastName = dbUsers[0].LastName,
                    City = dbUsers[0].City,
                    ZipPostalCode = dbUsers[0].ZipPostalCode,
                    DateLastAccessed = dbUsers[0].DateLastAccessed,
                    DateJoined = dbUsers[0].DateJoined
                };

            return result;
        }
        public UserDTO Fetch(string? username)
        {
            TIdentityUsers dbUsers = TIdentityUser.SelectByField("Username", username);

            if (dbUsers.Count > 1)
            {
                throw new Exception($"More than 1 user found in the database");
            }

            var result =
                new UserDTO
                {
                    // Identity
                    Id = dbUsers[0].Id,
                    Username = dbUsers[0].Username,
                    Email = dbUsers[0].Email,
                    EmailConfirmed = dbUsers[0].EmailConfirmed,
                    PhoneNumber = dbUsers[0].PhoneNumber,
                    PhoneNumberConfirmed = dbUsers[0].PhoneNumberConfirmed,
                    TwoFactorEnabled = dbUsers[0].TwoFactorEnabled,

                    // CSLA
                    TStateProvinceKey = dbUsers[0].TStateProvinceKey,
                    TCountryKey = dbUsers[0].TCountryKey,
                    StreetAddress1 = dbUsers[0].StreetAddress1,
                    StreetAddress2 = dbUsers[0].StreetAddress2,
                    FirstName = dbUsers[0].FirstName,
                    LastName = dbUsers[0].LastName,
                    City = dbUsers[0].City,
                    ZipPostalCode = dbUsers[0].ZipPostalCode,
                    DateLastAccessed = dbUsers[0].DateLastAccessed,
                    DateJoined = dbUsers[0].DateJoined
                };

            return result;
        }

        public async Task<List<UserDTO>> FetchListAsync()
        {
            var dbUsers = await TIdentityUser.SelectAllAsync();
            var result = from r in dbUsers
                         select new UserDTO()
                         {
                             // Identity
                             Id = r.Id,
                             Username = r.Username,
                             Email = r.Email,
                             EmailConfirmed = r.EmailConfirmed,
                             PhoneNumber = r.PhoneNumber,
                             PhoneNumberConfirmed = r.PhoneNumberConfirmed,
                             TwoFactorEnabled = r.TwoFactorEnabled,

                             // CSLA
                             TStateProvinceKey = r.TStateProvinceKey,
                             TCountryKey = r.TCountryKey,
                             StreetAddress1 = r.StreetAddress1,
                             StreetAddress2 = r.StreetAddress2,
                             FirstName = r.FirstName,
                             LastName = r.LastName,
                             City = r.City,
                             ZipPostalCode = r.ZipPostalCode,
                             DateLastAccessed = r.DateLastAccessed,
                             DateJoined = r.DateJoined
                         };
            return result.ToList();
        }
        public async Task<List<UserDTO>> FetchListAsync(string? username)
        {
            var dbUsers = await TIdentityUser.SelectByFieldAsync("Username", username);
            var result = from r in dbUsers
                         select new UserDTO()
                         {
                             // Identity
                             Id = r.Id,
                             Username = r.Username,
                             Email = r.Email,
                             EmailConfirmed = r.EmailConfirmed,
                             PhoneNumber = r.PhoneNumber,
                             PhoneNumberConfirmed = r.PhoneNumberConfirmed,
                             TwoFactorEnabled = r.TwoFactorEnabled,

                             // CSLA
                             TStateProvinceKey = r.TStateProvinceKey,
                             TCountryKey = r.TCountryKey,
                             StreetAddress1 = r.StreetAddress1,
                             StreetAddress2 = r.StreetAddress2,
                             FirstName = r.FirstName,
                             LastName = r.LastName,
                             City = r.City,
                             ZipPostalCode = r.ZipPostalCode,
                             DateLastAccessed = r.DateLastAccessed,
                             DateJoined = r.DateJoined
                         };
            return result.ToList();
        }
        public async Task<List<UserDTO>> FetchListAsync(Guid? id)
        {
            var dbUsers = await TIdentityUser.SelectByFieldAsync("Id", id);
            var result = from r in dbUsers
                         select new UserDTO()
                         {
                             // Identity
                             Id = r.Id,
                             Username = r.Username,
                             Email = r.Email,
                             EmailConfirmed = r.EmailConfirmed,
                             PhoneNumber = r.PhoneNumber,
                             PhoneNumberConfirmed = r.PhoneNumberConfirmed,
                             TwoFactorEnabled = r.TwoFactorEnabled,

                             // CSLA
                             TStateProvinceKey = r.TStateProvinceKey,
                             TCountryKey = r.TCountryKey,
                             StreetAddress1 = r.StreetAddress1,
                             StreetAddress2 = r.StreetAddress2,
                             FirstName = r.FirstName,
                             LastName = r.LastName,
                             City = r.City,
                             ZipPostalCode = r.ZipPostalCode,
                             DateLastAccessed = r.DateLastAccessed,
                             DateJoined = r.DateJoined
                         };
            return result.ToList();
        }

        public List<UserDTO> FetchList()
        {
            var dbUsers = TIdentityUser.SelectAll();
            var result = from r in dbUsers
                         select new UserDTO()
                         {
                             // Identity
                             Id = r.Id,
                             Username = r.Username,
                             Email = r.Email,
                             EmailConfirmed = r.EmailConfirmed,
                             PhoneNumber = r.PhoneNumber,
                             PhoneNumberConfirmed = r.PhoneNumberConfirmed,
                             TwoFactorEnabled = r.TwoFactorEnabled,

                             // CSLA
                             TStateProvinceKey = r.TStateProvinceKey,
                             TCountryKey = r.TCountryKey,
                             StreetAddress1 = r.StreetAddress1,
                             StreetAddress2 = r.StreetAddress2,
                             FirstName = r.FirstName,
                             LastName = r.LastName,
                             City = r.City,
                             ZipPostalCode = r.ZipPostalCode,
                             DateLastAccessed = r.DateLastAccessed,
                             DateJoined = r.DateJoined
                         };
            return result.ToList();
        }
        public List<UserDTO> FetchList(string? username)
        {
            var dbUsers = TIdentityUser.SelectByField("Username", username);
            var result = from r in dbUsers
                         select new UserDTO()
                         {
                             // Identity
                             Id = r.Id,
                             Username = r.Username,
                             Email = r.Email,
                             EmailConfirmed = r.EmailConfirmed,
                             PhoneNumber = r.PhoneNumber,
                             PhoneNumberConfirmed = r.PhoneNumberConfirmed,
                             TwoFactorEnabled = r.TwoFactorEnabled,

                             // CSLA
                             TStateProvinceKey = r.TStateProvinceKey,
                             TCountryKey = r.TCountryKey,
                             StreetAddress1 = r.StreetAddress1,
                             StreetAddress2 = r.StreetAddress2,
                             FirstName = r.FirstName,
                             LastName = r.LastName,
                             City = r.City,
                             ZipPostalCode = r.ZipPostalCode,
                             DateLastAccessed = r.DateLastAccessed,
                             DateJoined = r.DateJoined
                         };
            return result.ToList();
        }
        public List<UserDTO> FetchList(Guid? id)
        {
            var dbUsers = TIdentityUser.SelectByField("Id", id);
            var result = from r in dbUsers
                         select new UserDTO()
                         {
                             // Identity
                             Id = r.Id,
                             Username = r.Username,
                             Email = r.Email,
                             EmailConfirmed = r.EmailConfirmed,
                             PhoneNumber = r.PhoneNumber,
                             PhoneNumberConfirmed = r.PhoneNumberConfirmed,
                             TwoFactorEnabled = r.TwoFactorEnabled,

                             // CSLA
                             TStateProvinceKey = r.TStateProvinceKey,
                             TCountryKey = r.TCountryKey,
                             StreetAddress1 = r.StreetAddress1,
                             StreetAddress2 = r.StreetAddress2,
                             FirstName = r.FirstName,
                             LastName = r.LastName,
                             City = r.City,
                             ZipPostalCode = r.ZipPostalCode,
                             DateLastAccessed = r.DateLastAccessed,
                             DateJoined = r.DateJoined
                         };
            return result.ToList();
        }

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
                    var sortByWithDirection = string.IsNullOrWhiteSpace(userListQueryPageObject.SortBy) ? string.Empty: $"[{userListQueryPageObject.SortBy}]{GetSortDirection(userListQueryPageObject.SortDirection)}";

                    // Calculate total pages
                    var totalPages =
                        (int)Math.Ceiling((double)dbUserTotalCount / (int)userListQueryPageObject.Take);

                    var pageSize = userListQueryPageObject.Take;
                    var goToPage = (userListQueryPageObject.Take + userListQueryPageObject.Skip) /
                                   userListQueryPageObject.Take;

                    if (goToPage > totalPages || goToPage <= 0)
                    {
                        goToPage = 1;
                    }

                    var dbUserDTOList = (await TIdentityUser.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection)).Select(
                        r => new UserDTO()
                        {
                            // Identity
                            Id = r.Id,
                            Username = r.Username,
                            Email = r.Email,
                            EmailConfirmed = r.EmailConfirmed,
                            PhoneNumber = r.PhoneNumber,
                            PhoneNumberConfirmed = r.PhoneNumberConfirmed,
                            TwoFactorEnabled = r.TwoFactorEnabled,

                            // CSLA
                            TStateProvinceKey = r.TStateProvinceKey,
                            TCountryKey = r.TCountryKey,
                            StreetAddress1 = r.StreetAddress1,
                            StreetAddress2 = r.StreetAddress2,
                            FirstName = r.FirstName,
                            LastName = r.LastName,
                            City = r.City,
                            ZipPostalCode = r.ZipPostalCode,
                            DateLastAccessed = r.DateLastAccessed,
                            DateJoined = r.DateJoined
                        }).ToList();
                    
                    return new UserListWithTotalCountModel()
                    { TotalCount = dbUserTotalCount, UserList = dbUserDTOList };
                }  
            }
            else
            {
                throw new Exception($"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {userListQueryPageObject.Take}, pageCountParameter: {userListQueryPageObject.Skip}");
            }

                
        }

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

                    // Calculate total pages
                    var totalPages =
                        (int)Math.Ceiling((double)dbUserTotalCount / (int)userListQueryPageObject.Take);

                    var pageSize = userListQueryPageObject.Take;
                    var goToPage = (userListQueryPageObject.Take + userListQueryPageObject.Skip) /
                                   userListQueryPageObject.Take;

                    if (goToPage > totalPages || goToPage <= 0)
                    {
                        goToPage = 1;
                    }

                    var dbUserDTOList = (TIdentityUser.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)).Select(
                        r => new UserDTO()
                        {
                            // Identity
                            Id = r.Id,
                            Username = r.Username,
                            Email = r.Email,
                            EmailConfirmed = r.EmailConfirmed,
                            PhoneNumber = r.PhoneNumber,
                            PhoneNumberConfirmed = r.PhoneNumberConfirmed,
                            TwoFactorEnabled = r.TwoFactorEnabled,

                            // CSLA
                            TStateProvinceKey = r.TStateProvinceKey,
                            TCountryKey = r.TCountryKey,
                            StreetAddress1 = r.StreetAddress1,
                            StreetAddress2 = r.StreetAddress2,
                            FirstName = r.FirstName,
                            LastName = r.LastName,
                            City = r.City,
                            ZipPostalCode = r.ZipPostalCode,
                            DateLastAccessed = r.DateLastAccessed,
                            DateJoined = r.DateJoined
                        }).ToList();

                    return new UserListWithTotalCountModel()
                    { TotalCount = dbUserTotalCount, UserList = dbUserDTOList };
                }
            }
            else
            {
                throw new Exception($"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {userListQueryPageObject.Take}, pageCountParameter: {userListQueryPageObject.Skip}");
            }
        }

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
        private string GetSortDirection(SortDirection sortDirection) => sortDirection switch
        {
            SortDirection.Ascending => " ASC",
            SortDirection.Descending => " DESC",
            SortDirection.Auto => string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(sortDirection), sortDirection, null)
        };

        private static string CreatePredict(UserListQueryPageObject userListQueryPageObject)
        {
            return $"[Id] LIKE '%{userListQueryPageObject.IdSearchTerm}%' AND [Username] LIKE '%{userListQueryPageObject.UsernameSearchTerm}%' AND [Email] LIKE '%{userListQueryPageObject.EmailSearchTerm}%'";
        }
    }
}