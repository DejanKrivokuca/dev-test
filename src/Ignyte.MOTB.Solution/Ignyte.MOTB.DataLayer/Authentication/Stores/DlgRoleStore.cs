using Ignyte.MOTB.DataLayer.Authentication.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Ignyte.MOTB.DataLayer.Authentication.Stores;

public class DlgRoleStore<TRole, TUser, TRoleClaim>(ILogger<DlgRoleStore<TRole, TUser, TRoleClaim>> logger) :
    IRoleStore<TRole>, IRoleClaimStore<TRole>
    where TRole : DlgIdentityRole
    where TUser : DlgIdentityUser
    where TRoleClaim : DlgIdentityRoleClaim
{
    private readonly ILogger<DlgRoleStore<TRole, TUser, TRoleClaim>> _logger = logger;

    public void Dispose()
    {
        // Nothing to dispose
        GC.SuppressFinalize(this);
    }

    #region Database Access
    public async Task<IdentityResult> CreateAsync(TRole role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));

        try
        {
            TIdentityRole dbRole = GetDatabaseRole(role);
            if (await dbRole.InsertAsync(true))
            {
                role.Id = dbRole.Id;

                return IdentityResult.Success;
            }
            return IdentityResult.Failed();

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating role {RoleName}[{RoleId}]", role.Name, role.Id);
            return IdentityResult.Failed([new IdentityError { Description = "Unable to create role." }]);
        }
    }

    public async Task<IdentityResult> DeleteAsync(TRole role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));

        try
        {
            if (await TIdentityRoleBase.DeleteAsync(new TIdentityRolePrimaryKey(role.Id)))
            {
                //Database will cascade delete role claims and user roles
                return IdentityResult.Success;
            }

            return IdentityResult.Failed();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting role {RoleName}[{RoleId}]", role.Name, role.Id);
            return IdentityResult.Failed([new IdentityError { Description = "Unable to delete role" }]);
        }
    }

    public async Task<TRole?> FindByIdAsync(string roleId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(roleId))
            throw new ArgumentNullException(nameof(roleId));

        try
        {
            TIdentityRole? dbRole = await TIdentityRoleBase.SelectOneAsync(new TIdentityRolePrimaryKey(Guid.Parse(roleId)));

            if (dbRole is null)
            {
                return null;
            }

            TRole role = GetGenericRole(dbRole);

            await PopulateRoleCollectionsAsync(role);

            return role;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding role by id {RoleId}", roleId);
            return null;
        }
    }

    public async Task<TRole?> FindByNameAsync(string normalizedRoleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(normalizedRoleName))
            throw new ArgumentNullException(nameof(normalizedRoleName));

        try
        {
            TIdentityRole? dbRole = await TIdentityRoleBase.SelectOneByUQ_TIdentityRole_NameAsync(normalizedRoleName);

            if (dbRole is null)
            {
                return null;
            }
            TRole role = GetGenericRole(dbRole);

            await PopulateRoleCollectionsAsync(role);

            return role;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding role by name {RoleName}", normalizedRoleName);
            return null;
        }
    }

    public async Task<IdentityResult> UpdateAsync(TRole role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));

        try
        {
            TIdentityRole dbRole = GetDatabaseRole(role);
            if (await dbRole.UpdateAsync())
            {
                return IdentityResult.Success;
            }

            return IdentityResult.Failed();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating role {RoleName}[{RoleId}]", role.Name, role.Id);
            return IdentityResult.Failed([new IdentityError { Description = "Unable to update role." }]);
        }
    }

    public async Task<IList<Claim>> GetClaimsAsync(TRole role, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));

        try
        {
            TIdentityRoleClaims dbRoleClaims = await TIdentityRoleClaimBase.SelectAllByForeignKeyRoleIdAsync(new TIdentityRolePrimaryKey(role.Id));

            return dbRoleClaims?.Select(rc => new Claim(rc.ClaimType!, rc.ClaimValue!)).ToList() ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting claims for role {RoleName}[{RoleId}]", role.Name, role.Id);
            return [];
        }
    }

    public async Task AddClaimAsync(TRole role, Claim claim, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));
        ArgumentNullException.ThrowIfNull(claim, nameof(claim));
        ArgumentNullException.ThrowIfNull(role.Id, nameof(role.Id));

        try
        {
            if (!await TIdentityRoleClaimBase.ExistsByUQ_TIdentityRoleClaim_RoleIdClaimTypeClaimValueAsync(claim.Type, claim.Value, role.Id))
            {
                TIdentityRoleClaim dbRoleClaim = new()
                {
                    RoleId = role.Id!.Value,
                    ClaimType = claim.Type,
                    ClaimValue = claim.Value
                };
                await dbRoleClaim.InsertAsync(false);

                //Add claim to role
                role.Claims = [.. role.Claims, new DlgIdentityRoleClaim(claim)];
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding claim {ClaimType}:{ClaimValue} to role {RoleName}[{RoleId}]", claim.Type, claim.Value, role.Name, role.Id);
            throw new Exception("Unable to add claim to role.", ex);
        }
    }

    public async Task RemoveClaimAsync(TRole role, Claim claim, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));
        ArgumentNullException.ThrowIfNull(claim, nameof(claim));
        ArgumentNullException.ThrowIfNull(role.Id, nameof(role.Id));

        try
        {
            await TIdentityRoleClaimBase.DeleteOneByUQ_TIdentityRoleClaim_RoleIdClaimTypeClaimValueAsync(claim.Type, claim.Value, role.Id);

            //Remove claim from role
            role.Claims = role.Claims.Where(rc => rc.ClaimType != claim.Type && rc.ClaimValue != claim.Value).ToList().AsReadOnly();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing claim {ClaimType}:{ClaimValue} from role {RoleName}[{RoleId}]", claim.Type, claim.Value, role.Name, role.Id);
            throw new Exception("Unable to remove claim from role.", ex);
        }
    }
    #endregion

    #region Properties Access/Modification
    public Task<string?> GetNormalizedRoleNameAsync(TRole role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));

        return Task.FromResult<string?>(role.Name);
    }

    public Task<string> GetRoleIdAsync(TRole role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));

        return Task.FromResult(role.Id?.ToString() ?? string.Empty);
    }

    public Task<string?> GetRoleNameAsync(TRole role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));

        return Task.FromResult<string?>(role.Name);
    }

    public Task SetNormalizedRoleNameAsync(TRole role, string? normalizedName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));
        ArgumentNullException.ThrowIfNull(normalizedName, nameof(normalizedName));

        role.Name = normalizedName;
        return Task.CompletedTask;
    }

    public Task SetRoleNameAsync(TRole role, string? roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(role, nameof(role));
        ArgumentNullException.ThrowIfNull(roleName, nameof(roleName));

        role.Name = roleName;
        return Task.CompletedTask;
    }
    #endregion

    #region Private Methods

    private static TIdentityRole GetDatabaseRole(TRole role)
    {
        TIdentityRole dbRole = new();
        DatabaseHelper.CopyProperties(role, dbRole);
        return dbRole;
    }

    private static TRole GetGenericRole(TIdentityRole dbRole)
    {
        TRole role = Activator.CreateInstance<TRole>();
        DatabaseHelper.CopyProperties(dbRole, role);
        return role;
    }

    private async Task<IReadOnlyCollection<TUser>> GetUsersAsync(Guid id)
    {
        List<TUser> result = new();
        try
        {
            TIdentityUserRoles dbUserRoles = await TIdentityUserRoleBase.SelectAllByForeignKeyRoleIdAsync(new TIdentityRolePrimaryKey(id));

            foreach (TIdentityUserRole dbUserRole in dbUserRoles)
            {
                TIdentityUser? dbUser = await TIdentityUserBase.SelectOneAsync(new TIdentityUserPrimaryKey(dbUserRole.UserId));
                if (dbUser is not null)
                {
                    TUser user = Activator.CreateInstance<TUser>();
                    DatabaseHelper.CopyProperties(dbUser, user);
                    result.Add(user);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users for role {RoleId}", id);
        }
        return result.AsReadOnly();
    }

    private async Task<IReadOnlyCollection<TRoleClaim>> GetClaimsAsync(Guid id)
    {
        List<TRoleClaim> result = new();
        try
        {
            TIdentityRoleClaims dbRoleClaims = await TIdentityRoleClaimBase.SelectAllByForeignKeyRoleIdAsync(new TIdentityRolePrimaryKey(id));

            result.AddRange(dbRoleClaims.Select(c =>
            {
                TRoleClaim claim = Activator.CreateInstance<TRoleClaim>();
                claim.ClaimValue = c.ClaimValue;
                claim.ClaimType = c.ClaimType;
                claim.RoleId = id;
                claim.Id = c.Id;
                return claim;
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting claims for role {RoleId}", id);
        }
        return result.AsReadOnly();
    }

    private async Task PopulateRoleCollectionsAsync(TRole role)
    {
        role.Users = await GetUsersAsync(role.Id!.Value);
        role.Claims = await GetClaimsAsync(role.Id!.Value);
    }
    #endregion
}
