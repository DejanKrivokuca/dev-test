using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using Ignyte.MOTB.DataAccess.Users.Entities;

namespace Ignyte.MOTB.DataLayer.Authentication.Stores;

public class DlgUserStore<TUser, TRoleClaim, TUserClaim, TUserLogin, TRole>(ILogger<DlgUserStore<TUser, TRoleClaim, TUserClaim, TUserLogin, TRole>> logger) :
    IUserStore<TUser>,
    IUserLoginStore<TUser>,
    IUserRoleStore<TUser>,
    IUserClaimStore<TUser>,
    IUserPasswordStore<TUser>,
    IUserSecurityStampStore<TUser>,
    IUserEmailStore<TUser>,
    IUserLockoutStore<TUser>,
    IUserPhoneNumberStore<TUser>,
    IUserTwoFactorStore<TUser>
    where TUser : DlgIdentityUser
    where TRoleClaim : DlgIdentityRoleClaim
    where TUserClaim : DlgIdentityUserClaim
    where TUserLogin : DlgIdentityUserLogin
    where TRole : DlgIdentityRole
{
    private readonly ILogger<DlgUserStore<TUser, TRoleClaim, TUserClaim, TUserLogin, TRole>> _logger = logger;

    public void Dispose()
    {
        //Nothing to dispose
        GC.SuppressFinalize(this);
    }

    #region Database Access
    public async Task AddClaimsAsync(TUser user, IEnumerable<Claim> claims, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(claims, nameof(claims));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            foreach (Claim claim in claims)
            {
                if (!await TIdentityUserClaimBase.ExistsByUQ_TIdentityUserClaim_UserIdClaimTypeClaimValueAsync(claim.Type, claim.Value, user.Id!.Value))
                {
                    TIdentityUserClaim dbClaim = new()
                    {
                        UserId = user.Id!.Value,
                        ClaimType = claim.Type,
                        ClaimValue = claim.Value
                    };
                    await dbClaim.InsertAsync(false);

                    //If save to database was successful, add this to the user claims collection
                    user.Claims = [.. user.Claims, new DlgIdentityUserClaim(claim)];
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding claims to user {Username}[{UserId}]", user.Username, user.Id);
            throw new Exception("Unable to add user claims.", ex);
        }
    }

    public async Task AddLoginAsync(TUser user, UserLoginInfo login, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(login, nameof(login));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            if (!await TIdentityLoginBase.ExistsByUQ_TIdentityLogin_LoginProviderProviderKeyAsync(login.LoginProvider, login.ProviderKey))
            {
                TIdentityLogin dbLogin = new()
                {
                    LoginProvider = login.LoginProvider,
                    ProviderKey = login.ProviderKey,
                    UserId = user.Id!.Value,
                    Name = login.ProviderDisplayName ?? string.Empty
                };
                await dbLogin.InsertAsync(false);

                //If save to database was successful, add this to the user logins collection
                user.Logins = [.. user.Logins, new DlgIdentityUserLogin(login, user.Id!.Value)];
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding login {LoginProvider} to user {Username}[{UserId}]", login.LoginProvider, user.Username, user.Id);
            throw new Exception("Unable to add user login.", ex);
        }
    }

    public async Task AddToRoleAsync(TUser user, string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(roleName, nameof(roleName));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            TIdentityRole? dbRole = await TIdentityRoleBase.SelectOneByUQ_TIdentityRole_NameAsync(roleName);

            if (dbRole is null)
            {
                return;
            }

            if (!await TIdentityUserRoleBase.ExistsByUQ_TIdentityUserRole_UserIdRoleIdAsync(dbRole.Id, user.Id!.Value))
            {
                TIdentityUserRole dbUserRole = new()
                {
                    RoleId = dbRole.Id!.Value,
                    UserId = user.Id!.Value
                };
                await dbUserRole.InsertAsync(false);

                //If save to database was successful, add this to the user roles collection
                user.Roles = [.. user.Roles, new DlgIdentityRole() { Id = dbRole.Id!.Value, Name = dbRole.Name }];
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding role {RoleName} to user {Username}[{UserId}]", roleName, user.Username, user.Id);
            throw new Exception("Unable to add user to role.", ex);
        }
    }

    public async Task<IdentityResult> CreateAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        try
        {
            TIdentityUser dbUser = GetDatabaseUser(user);
            if (await dbUser.InsertAsync(true))
            {
                user.Id = dbUser.Id;

                return IdentityResult.Success;
            }
            return IdentityResult.Failed();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user {Username}[{UserId}]", user.Username, user.Id);
            return IdentityResult.Failed([new IdentityError { Description = "Unable to create new user." }]);
        }
    }

    public async Task<IdentityResult> DeleteAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            if (await TIdentityUserBase.DeleteAsync(new TIdentityUserPrimaryKey(user.Id)))
            {
                //Database will cascade delete user claims, logins, and roles
                return IdentityResult.Success;
            }
            return IdentityResult.Failed();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {Username}[{UserId}]", user.Username, user.Id);
            return IdentityResult.Failed([new IdentityError { Description = "Unable to delete user." }]);
        }
    }

    public async Task<TUser?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(normalizedEmail, nameof(normalizedEmail));

        try
        {
            TIdentityUser? dbUser = await TIdentityUserBase.SelectOneByUQ_TIdentityUser_EmailAsync(normalizedEmail);

            if (dbUser is null)
            {
                return null;
            }

            TUser user = GetGenericUser(dbUser);

            await PopulateUserCollectionsAsync(user);

            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding user by email {UserEmail}", normalizedEmail);
            return null;
        }
    }

    public async Task<TUser?> FindByIdAsync(string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(userId, nameof(userId));

        try
        {
            TIdentityUser? dbUser = await TIdentityUserBase.SelectOneAsync(new TIdentityUserPrimaryKey(Guid.Parse(userId)));

            if (dbUser is null)
            {
                return null;
            }

            TUser user = GetGenericUser(dbUser);

            await PopulateUserCollectionsAsync(user);

            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding user by id {UserId}", userId);
            return null;
        }
    }

    public async Task<TUser?> FindByLoginAsync(string loginProvider, string providerKey, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(loginProvider, nameof(loginProvider));
        ArgumentNullException.ThrowIfNull(providerKey, nameof(providerKey));

        try
        {
            TIdentityLogin? dbUserLogin = await TIdentityLoginBase.SelectOneByUQ_TIdentityLogin_LoginProviderProviderKeyAsync(loginProvider, providerKey);

            if (dbUserLogin is null)
            {
                return null;
            }

            TIdentityUser? dbUser = await TIdentityUserBase.SelectOneAsync(new TIdentityUserPrimaryKey(dbUserLogin.UserId));

            if (dbUser is null)
            {
                return null;
            }

            TUser user = GetGenericUser(dbUser);

            await PopulateUserCollectionsAsync(user);

            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding user by login {LoginProvider}:{LoginProviderKey}", loginProvider, providerKey);
            return null;
        }
    }

    public async Task<TUser?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(normalizedUserName, nameof(normalizedUserName));

        try
        {
            TIdentityUser? dbUser = await TIdentityUserBase.SelectOneByUQ_TIdentityUser_UsernameAsync(normalizedUserName);

            if (dbUser is null)
            {
                return null;
            }

            TUser user = GetGenericUser(dbUser);

            await PopulateUserCollectionsAsync(user);

            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding user by username {Username}", normalizedUserName);
            return null;
        }
    }

    public async Task<IList<Claim>> GetClaimsAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            TIdentityUserClaims dbUserClaims = await TIdentityUserClaimBase.SelectAllByForeignKeyUserIdAsync(new TIdentityUserPrimaryKey(user.Id));

            return dbUserClaims.Select(c => new Claim(c.ClaimType, c.ClaimValue)).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting claims for user {Username}[{UserId}]", user.Username, user.Email);
            return [];
        }
    }

    public async Task<IList<UserLoginInfo>> GetLoginsAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            TIdentityLogins dbUserLogins = await TIdentityLoginBase.SelectAllByForeignKeyUserIdAsync(new TIdentityUserPrimaryKey(user.Id));

            return dbUserLogins.Select(l => new UserLoginInfo(l.LoginProvider, l.ProviderKey, l.Name)).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting logins for user {Username}[{UserId}]", user.Username, user.Id);
            return [];
        }
    }

    public async Task<IList<string>> GetRolesAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            TIdentityUserRoles dbUserRoles = await TIdentityUserRoleBase.SelectAllByForeignKeyUserIdAsync(new TIdentityUserPrimaryKey(user.Id));

            List<string> roles = new();
            foreach (TIdentityUserRole dbUserRole in dbUserRoles)
            {
                TIdentityRole? dbRole = await TIdentityRoleBase.SelectOneAsync(new TIdentityRolePrimaryKey(dbUserRole.RoleId));
                if (dbRole is not null)
                {
                    roles.Add(dbRole.Name);
                }
            }

            return roles;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting roles for user {Username}[{UserId}]", user.Username, user.Id);
            return [];
        }
    }

    public async Task<IList<TUser>> GetUsersForClaimAsync(Claim claim, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(claim, nameof(claim));

        try
        {
            using DatabaseHelper dh = new();
            dh.AddParameter("@ClaimType", claim.Type);
            dh.AddParameter("@ClaimValue", claim.Value);

            ExecutionResult<System.Data.Common.DbDataReader> executionResult = await dh.ExecuteReaderAsync("""
                    SELECT TIdentityUser.* FROM TIdentityUserClaim 
                    INNER JOIN TIdentityUser 
                    ON TIdentityUser.Id = TIdentityUserClaim.UserId
                    WHERE TIdentityUserClaim.ClaimType = @ClaimType 
                    AND TIdentityUserClaim.ClaimValue = @ClaimValue
                    """, System.Data.CommandType.Text, ConnectionState.CloseOnExit);

            if (!executionResult.WasSuccessful)
            {
                return [];
            }

            System.Data.Common.DbDataReader dataReader = executionResult.Result!;

            TIdentityUsers dbUsers = TIdentityUserBase.PopulateObjectsFromReader(dataReader, null);

            await dataReader.DisposeAsync();

            return dbUsers.Select(GetGenericUser).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users with claim {ClaimType}:{ClaimValue}", claim.Type, claim.Value);
            return [];
        }
    }

    public async Task<IList<TUser>> GetUsersInRoleAsync(string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(roleName);

        try
        {
            using DatabaseHelper dh = new();
            dh.AddParameter("@RoleName", roleName);

            ExecutionResult<System.Data.Common.DbDataReader> executionResult = await dh.ExecuteReaderAsync("""
                SELECT TIdentityUser.* FROM TIdentityRole 
                INNER JOIN TIdentityUserToRole
                ON TIdentityRole.Id = TIdentityUserToRole.RoleId
                INNER JOIN TIdentityUser
                ON TIdentityUserToRole.UserId = TIdentityUser.Id
                WHERE TIdentityRole.Name = @RoleName
                """, System.Data.CommandType.Text, ConnectionState.CloseOnExit);

            if (!executionResult.WasSuccessful)
            {
                return [];
            }

            System.Data.Common.DbDataReader dataReader = executionResult.Result!;

            TIdentityUsers dbUsers = TIdentityUserBase.PopulateObjectsFromReader(dataReader, null);

            await dataReader.DisposeAsync();

            return dbUsers.Select(GetGenericUser).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users in role {RoleName}", roleName);
            return [];
        }
    }

    public async Task<bool> IsInRoleAsync(TUser user, string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(roleName, nameof(roleName));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            TIdentityRole? dbRole = await TIdentityRoleBase.SelectOneByUQ_TIdentityRole_NameAsync(roleName);

            if (dbRole is null)
            {
                return false;
            }

            return await TIdentityUserRoleBase.ExistsByUQ_TIdentityUserRole_UserIdRoleIdAsync(user.Id, dbRole.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if user {Username}[{UserId}] belongs to role {RoleName}", user.Username, user.Id, roleName);
            return false;
        }
    }

    public async Task RemoveClaimsAsync(TUser user, IEnumerable<Claim> claims, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(claims, nameof(claims));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            foreach (Claim claim in claims)
            {
                await TIdentityUserClaimBase.DeleteOneByUQ_TIdentityUserClaim_UserIdClaimTypeClaimValueAsync(claim.Type, claim.Value, user.Id);

                //Remove claim from user claims collection
                user.Claims = user.Claims.Where(x => x.ClaimType != claim.Type && x.ClaimValue != claim.Value)
                    .ToList()
                    .AsReadOnly();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing claims from user {Username}[{UserId}]", user.Username, user.Id);
            throw new Exception("Unable to remove user claims.", ex);
        }
    }

    public async Task RemoveFromRoleAsync(TUser user, string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(roleName, nameof(roleName));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            TIdentityRole? dbRole = await TIdentityRoleBase.SelectOneByUQ_TIdentityRole_NameAsync(roleName);

            if (dbRole is not null)
            {
                await TIdentityUserRoleBase.DeleteOneByUQ_TIdentityUserRole_UserIdRoleIdAsync(dbRole.Id, user.Id);

                //Remove role from user roles collection
                user.Roles = user.Roles.Where(x => x.Name != roleName)
                    .ToList()
                    .AsReadOnly();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing user {Username}[{UserId}] from role {RoleName}", user.Username, user.Id, roleName);
            throw new Exception("Unable to remove user from role.", ex);
        }
    }

    public async Task RemoveLoginAsync(TUser user, string loginProvider, string providerKey, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(loginProvider, nameof(loginProvider));
        ArgumentNullException.ThrowIfNull(providerKey, nameof(providerKey));

        try
        {
            await TIdentityLoginBase.DeleteOneByUQ_TIdentityLogin_LoginProviderProviderKeyAsync(loginProvider, providerKey);

            //Remove login from user logins collection
            user.Logins = user.Logins.Where(x => x.LoginProvider != loginProvider && x.ProviderKey != providerKey)
                .ToList()
                .AsReadOnly();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing login {LoginProvider}:{LoginProviderKey} from user {Username}[{UserId}]", loginProvider, providerKey, user.Username, user.Id);
            throw new Exception("Unable to remove user login.", ex);
        }
    }

    public async Task ReplaceClaimAsync(TUser user, Claim claim, Claim newClaim, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));
        ArgumentNullException.ThrowIfNull(claim, nameof(claim));
        ArgumentNullException.ThrowIfNull(newClaim, nameof(newClaim));

        try
        {
            TIdentityUserClaims? dbClaims = null;

            using (DatabaseHelper dh = new())
            {
                dh.AddParameter("@UserId", user.Id);
                dh.AddParameter("@ClaimType", claim.Type);
                dh.AddParameter("@ClaimValue", claim.Value);

                ExecutionResult<System.Data.Common.DbDataReader> executionResult = await dh.ExecuteReaderAsync("""
                SELECT * FROM TIdentityUserClaim
                WHERE TIdentityUserClaim.UserId = @UserId
                AND TIdentityUserClaim.ClaimType = @ClaimType
                AND TIdentityUserClaim.ClaimValue = @ClaimValue
                """, System.Data.CommandType.Text, ConnectionState.CloseOnExit);

                if (!executionResult.WasSuccessful)
                {
                    return;
                }

                System.Data.Common.DbDataReader dataReader = executionResult.Result!;

                dbClaims = TIdentityUserClaimBase.PopulateObjectsFromReader(dataReader, null);

                await dataReader.DisposeAsync();
            }

            foreach (TIdentityUserClaim dbClaim in dbClaims)
            {
                dbClaim.ClaimType = newClaim.Type;
                dbClaim.ClaimValue = newClaim.Value;

                await dbClaim.UpdateAsync();

                //Replace claim in user claims collection
                List<DlgIdentityUserClaim> tempList = user.Claims.ToList();
                DlgIdentityUserClaim? toRemove = tempList.FirstOrDefault(x => x.ClaimType == claim.Type && x.ClaimValue == claim.Value);
                if (toRemove is not null)
                {
                    tempList.Remove(toRemove);
                }
                tempList.Add(new DlgIdentityUserClaim(newClaim));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error replacing claim {ClaimType}:{ClaimValue} from user {Username}[{UserId}] with claim {NewClaimType}:{NewClaimValue}", claim.Type, claim.Value, user.Username, user.Id, newClaim.Type, newClaim.Value);
            throw new Exception("Unable to replace user claim.", ex);
        }
    }

    public async Task<IdentityResult> UpdateAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(user.Id, nameof(user.Id));

        try
        {
            TIdentityUser dbUser = GetDatabaseUser(user);

            if (await dbUser.UpdateAsync())
            {
                return IdentityResult.Success;
            }

            return IdentityResult.Failed();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {Username}[{UserId}]", user.Username, user.Id);
            return IdentityResult.Failed([new IdentityError { Description = "Unable to update user." }]);
        }
    }
    #endregion

    #region Properties Access/Modification
    public Task<int> GetAccessFailedCountAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult(user.AccessFailedCount);
    }

    public Task<string?> GetEmailAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult<string?>(user.Email);
    }

    public Task<bool> GetEmailConfirmedAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult(user.EmailConfirmed);
    }

    public Task<bool> GetLockoutEnabledAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult(user.LockoutEnabled);
    }

    public Task<DateTimeOffset?> GetLockoutEndDateAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult(user.LockoutEnd);
    }

    public Task<string?> GetNormalizedEmailAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult<string?>(user.Email);
    }

    public Task<string?> GetNormalizedUserNameAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult<string?>(user.Username);
    }

    public Task<string?> GetPasswordHashAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult<string?>(user.PasswordHash);
    }

    public Task<string?> GetPhoneNumberAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult<string?>(user.PhoneNumber);
    }

    public Task<bool> GetPhoneNumberConfirmedAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult(user.PhoneNumberConfirmed);
    }

    public Task<string?> GetSecurityStampAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult<string?>(user.SecurityStamp);
    }

    public Task<bool> GetTwoFactorEnabledAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult(user.TwoFactorEnabled);
    }

    public Task<string> GetUserIdAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult(user.Id.ToString() ?? string.Empty);
    }

    public Task<string?> GetUserNameAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult<string?>(user.Username);
    }

    public Task<bool> HasPasswordAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        return Task.FromResult(!string.IsNullOrEmpty(user.PasswordHash));
    }
    public Task<int> IncrementAccessFailedCountAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        user.AccessFailedCount++;
        return Task.FromResult(user.AccessFailedCount);
    }

    public Task ResetAccessFailedCountAsync(TUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        user.AccessFailedCount = 0;
        return Task.CompletedTask;
    }

    public Task SetEmailAsync(TUser user, string? email, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(email, nameof(email));

        user.Email = email!;
        return Task.CompletedTask;
    }

    public Task SetEmailConfirmedAsync(TUser user, bool confirmed, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        user.EmailConfirmed = confirmed;
        return Task.CompletedTask;
    }

    public Task SetLockoutEnabledAsync(TUser user, bool enabled, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        user.LockoutEnabled = enabled;
        return Task.CompletedTask;
    }

    public Task SetLockoutEndDateAsync(TUser user, DateTimeOffset? lockoutEnd, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        user.LockoutEnd = lockoutEnd;
        return Task.CompletedTask;
    }

    public Task SetNormalizedEmailAsync(TUser user, string? normalizedEmail, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(normalizedEmail, nameof(normalizedEmail));

        user.Email = normalizedEmail!;
        return Task.CompletedTask;
    }
    public Task SetNormalizedUserNameAsync(TUser user, string? normalizedName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(normalizedName, nameof(normalizedName));

        user.Username = normalizedName!;
        return Task.CompletedTask;
    }

    public Task SetPasswordHashAsync(TUser user, string? passwordHash, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(passwordHash, nameof(passwordHash));

        user.PasswordHash = passwordHash!;
        return Task.CompletedTask;
    }

    public Task SetPhoneNumberAsync(TUser user, string? phoneNumber, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        user.PhoneNumber = phoneNumber ?? string.Empty;
        return Task.CompletedTask;
    }

    public Task SetPhoneNumberConfirmedAsync(TUser user, bool confirmed, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        user.PhoneNumberConfirmed = confirmed;
        return Task.CompletedTask;
    }

    public Task SetSecurityStampAsync(TUser user, string stamp, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(stamp, nameof(stamp));

        user.SecurityStamp = stamp;
        return Task.CompletedTask;
    }

    public Task SetTwoFactorEnabledAsync(TUser user, bool enabled, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        user.TwoFactorEnabled = enabled;
        return Task.CompletedTask;
    }

    public Task SetUserNameAsync(TUser user, string? userName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(user, nameof(user));
        ArgumentNullException.ThrowIfNull(userName, nameof(userName));

        user.Username = userName!;
        return Task.CompletedTask;
    }
    #endregion

    #region Private Methods
    private TUser GetGenericUser(TIdentityUser dbUser)
    {
        TUser user = Activator.CreateInstance<TUser>();
        DatabaseHelper.CopyProperties(dbUser, user);

        // CopyProperties silently fails on type mismatches (int?→int, DateTime?→DateTimeOffset?)
        // Explicit mapping for lockout fields
        user.AccessFailedCount = dbUser.AccessFailedCount ?? 0;
        user.LockoutEnabled = dbUser.LockoutEnabled;
        user.LockoutEnd = dbUser.LockoutEnd.HasValue
            ? new DateTimeOffset(dbUser.LockoutEnd.Value, TimeSpan.Zero)
            : null;

        return user;
    }

    private static TIdentityUser GetDatabaseUser(TUser user)
    {
        TIdentityUser dbUser = new();
        DatabaseHelper.CopyProperties(user, dbUser);

        // CopyProperties silently fails on type mismatches (int→int?, DateTimeOffset?→DateTime?)
        // Explicit mapping for lockout fields that have incompatible types between DlgIdentityUser and TIdentityUserBase
        dbUser.AccessFailedCount = user.AccessFailedCount;
        dbUser.LockoutEnabled = user.LockoutEnabled;
        dbUser.LockoutEnd = user.LockoutEnd?.DateTime;

        return dbUser;
    }

    private async Task<IReadOnlyCollection<TRole>> GetRolesAsync(Guid id)
    {
        List<TRole> result = new();
        try
        {
            TIdentityUserRoles dbUserRoles = await TIdentityUserRoleBase.SelectAllByForeignKeyUserIdAsync(new TIdentityUserPrimaryKey(id));

            foreach (TIdentityUserRole dbUserRole in dbUserRoles)
            {
                TIdentityRole? dbRole = await TIdentityRoleBase.SelectOneAsync(new TIdentityRolePrimaryKey(dbUserRole.RoleId));
                if (dbRole is not null)
                {
                    TRole role = Activator.CreateInstance<TRole>();
                    role.Name = dbRole.Name;
                    role.Id = dbRole.Id;
                    result.Add(role);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting roles for user {UserId}", id);
        }
        return result.AsReadOnly();
    }

    private async Task<IReadOnlyCollection<TUserClaim>> GetClaimsAsync(Guid id)
    {
        List<TUserClaim> result = new();
        try
        {
            TIdentityUserClaims dbUserClaims = await TIdentityUserClaimBase.SelectAllByForeignKeyUserIdAsync(new TIdentityUserPrimaryKey(id));

            result.AddRange(dbUserClaims.Select(c =>
            {
                TUserClaim claim = Activator.CreateInstance<TUserClaim>();
                claim.ClaimValue = c.ClaimValue;
                claim.ClaimType = c.ClaimType;
                claim.UserId = id;
                claim.Id = c.Id;
                return claim;
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting claims for user {UserId}", id);
        }
        return result.AsReadOnly();
    }

    private async Task<IReadOnlyCollection<TUserLogin>> GetLoginsAsync(Guid id)
    {
        List<TUserLogin> result = new();
        try
        {
            TIdentityLogins dbUserLogins = await TIdentityLoginBase.SelectAllByForeignKeyUserIdAsync(new TIdentityUserPrimaryKey(id));

            result.AddRange(dbUserLogins.Select(c =>
            {
                TUserLogin login = Activator.CreateInstance<TUserLogin>();
                login.LoginProvider = c.LoginProvider;
                login.ProviderKey = c.ProviderKey;
                login.ProviderDisplayName = c.Name;
                login.UserId = id;
                login.Id = c.Id;
                return login;
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting logins for user {UserId}", id);
        }
        return result.AsReadOnly();
    }

    private async Task PopulateUserCollectionsAsync(TUser user)
    {
        user.Roles = await GetRolesAsync(user.Id!.Value);
        user.Claims = await GetClaimsAsync(user.Id!.Value);
        user.Logins = await GetLoginsAsync(user.Id!.Value);
    }
    #endregion
}
