using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.DataLayer.Authentication.Entities;

public class DlgIdentityUserLogin
{
    public DlgIdentityUserLogin() { }
    public DlgIdentityUserLogin(string loginProvider, string providerKey, string providerDisplayName, Guid userId)
    {
        LoginProvider = loginProvider;
        ProviderKey = providerKey;
        ProviderDisplayName = providerDisplayName;
        UserId = userId;
    }
    public DlgIdentityUserLogin(UserLoginInfo loginInfo, Guid userId)
    {
        LoginProvider = loginInfo.LoginProvider;
        ProviderKey = loginInfo.ProviderKey;
        ProviderDisplayName = loginInfo.ProviderDisplayName ?? string.Empty;
        UserId = userId;
    }

    /// <summary>
    /// Gets or sets the identifier for this user login.
    /// </summary>
    public virtual Guid? Id { get; set; } = default;

    /// <summary>
    /// Gets or sets the primary key of the user associated with this login.
    /// </summary>
    public virtual Guid UserId { get; set; } = default!;

    /// <summary>
    /// Gets or sets the login provider for the login (e.g. Facebook, Google)
    /// </summary>
    public virtual string LoginProvider { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the unique provider identifier for this login.
    /// </summary>
    public virtual string ProviderKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the friendly name used in a UI for this login.
    /// </summary>
    public virtual string ProviderDisplayName { get; set; } = string.Empty;
}
