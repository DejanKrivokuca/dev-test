namespace Ignyte.MOTB.DataLayer.Authentication.Entities;

public class DlgIdentityRole : DlgIdentityRole<DlgIdentityUser, DlgIdentityRoleClaim>
{
    public DlgIdentityRole() { }
    public DlgIdentityRole(string name) : this() { Name = name; }
    public DlgIdentityRole(Guid id, string name) : this() { Id = id; Name = name; }
}

public class DlgIdentityRole<TUser, TRoleClaim>
    where TUser : DlgIdentityUser
    where TRoleClaim : DlgIdentityRoleClaim
{
    public DlgIdentityRole() { }
    public DlgIdentityRole(string name) : this() { Name = name; }
    public DlgIdentityRole(Guid id, string name) : this() { Id = id; Name = name; }

    /// <summary>
    /// Gets or sets the primary key for this role.
    /// </summary>
    public virtual Guid? Id { get; set; } = default;

    /// <summary>
    /// Gets or sets the name for this role.
    /// </summary>
    public virtual string Name { get; set; } = string.Empty;

    /// <summary>
    /// A navigation property for the users in this role.
    /// </summary>
    public virtual IReadOnlyCollection<TUser> Users { get; internal set; } = [];

    /// <summary>
    /// A navigation property for the claims this role has.
    /// </summary>
    public virtual IReadOnlyCollection<TRoleClaim> Claims { get; internal set; } = [];

    /// <summary>
    /// Returns the name of the role.
    /// </summary>
    /// <returns>The name of the role.</returns>
    public override string ToString()
    {
        return Name ?? string.Empty;
    }
}
