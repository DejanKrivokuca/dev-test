using System.Security.Claims;

namespace Ignyte.MOTB.DataLayer.Authentication.Entities;

public class DlgIdentityUserClaim
{
    public DlgIdentityUserClaim() { }

    public DlgIdentityUserClaim(string type, string value)
    {
        ClaimType = type;
        ClaimValue = value;
    }

    public DlgIdentityUserClaim(Claim claim)
    {
        ClaimType = claim.Type;
        ClaimValue = claim.Value;
    }

    /// <summary>
    /// Gets or sets the identifier for this user claim.
    /// </summary>
    public virtual Guid? Id { get; set; } = default;

    /// <summary>
    /// Gets or sets the primary key of the user associated with this claim.
    /// </summary>
    public virtual Guid UserId { get; set; } = default!;

    /// <summary>
    /// Gets or sets the claim type for this claim.
    /// </summary>
    public virtual string ClaimType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the claim value for this claim.
    /// </summary>
    public virtual string ClaimValue { get; set; } = string.Empty;

    /// <summary>
    /// Converts the entity into a Claim instance.
    /// </summary>
    /// <returns></returns>
    public virtual Claim ToClaim()
    {
        return new Claim(ClaimType, ClaimValue);
    }
}
