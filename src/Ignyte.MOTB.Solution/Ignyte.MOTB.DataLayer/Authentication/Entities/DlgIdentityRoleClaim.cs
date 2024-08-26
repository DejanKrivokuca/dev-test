using System.Security.Claims;

namespace Ignyte.MOTB.DataLayer.Authentication.Entities;

public class DlgIdentityRoleClaim
{
    public DlgIdentityRoleClaim() { }

    public DlgIdentityRoleClaim(string type, string value)
    {
        ClaimType = type;
        ClaimValue = value;
    }

    public DlgIdentityRoleClaim(Claim claim)
    {
        ClaimType = claim.Type;
        ClaimValue = claim.Value;
    }

    /// <summary>
    /// Gets or sets the identifier for this role claim.
    /// </summary>
    public virtual Guid? Id { get; set; } = default;

    /// <summary>
    /// Gets or sets the of the primary key of the role associated with this claim.
    /// </summary>
    public virtual Guid RoleId { get; set; } = default!;

    /// <summary>
    /// Gets or sets the claim type for this claim.
    /// </summary>
    public virtual string ClaimType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the claim value for this claim.
    /// </summary>
    public virtual string ClaimValue { get; set; } = string.Empty;

    /// <summary>
    /// Constructs a new claim with the type and value.
    /// </summary>
    /// <returns>The <see cref="Claim"/> that was produced.</returns>
    public virtual Claim ToClaim()
    {
        return new Claim(ClaimType!, ClaimValue!);
    }
}
