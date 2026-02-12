using Csla;
using Csla.Core;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Users.Entities;

namespace Ignyte.MOTB.BusinessLayer.Commands
{
  [Serializable]
  public class UserValidation : CommandBase<UserValidation>
  {
    public static readonly PropertyInfo<bool> IsValidProperty = RegisterProperty<bool>(nameof(IsValid));
    public bool IsValid
    {
      get => ReadProperty(IsValidProperty);
      private set => LoadProperty(IsValidProperty, value);
    }


    public static readonly PropertyInfo<bool> IsNotAllowedProperty = RegisterProperty<bool>(nameof(IsNotAllowed));
    public bool IsNotAllowed
    {
        get => ReadProperty(IsNotAllowedProperty);
        private set => LoadProperty(IsNotAllowedProperty, value);
    }


    public static readonly PropertyInfo<bool> IsLockedOutProperty = RegisterProperty<bool>(nameof(IsLockedOut));
    public bool IsLockedOut
    {
        get => ReadProperty(IsLockedOutProperty);
        private set => LoadProperty(IsLockedOutProperty, value);
    }

    public static readonly PropertyInfo<bool> RequiresTwoFactorProperty = RegisterProperty<bool>(nameof(RequiresTwoFactor));
    public bool RequiresTwoFactor
    {
        get => ReadProperty(RequiresTwoFactorProperty);
        private set => LoadProperty(RequiresTwoFactorProperty, value);
    }

    public static readonly PropertyInfo<bool> SucceededProperty = RegisterProperty<bool>(nameof(Succeeded));
    public bool Succeeded
    {
        get => ReadProperty(SucceededProperty);
        private set => LoadProperty(SucceededProperty, value);
    }

    public static readonly PropertyInfo<MobileList<DlgIdentityRole>> RolesProperty = RegisterProperty<MobileList<DlgIdentityRole>>(nameof(Roles));
    public MobileList<DlgIdentityRole> Roles
    {
      get => ReadProperty(RolesProperty);
      private set => LoadProperty(RolesProperty, value);
    }

    public static readonly PropertyInfo<MobileList<string>> RolesNamesProperty = RegisterProperty<MobileList<string>>(nameof(RolesNames));
    public MobileList<string> RolesNames
    {
        get => ReadProperty(RolesNamesProperty);
        private set => LoadProperty(RolesNamesProperty, value);
    }

    public static readonly PropertyInfo<string> ActiveRoleProperty = RegisterProperty<string>(c => c.ActiveRole, friendlyName: "Active role");
    public string ActiveRole
    {
        get => ReadProperty(ActiveRoleProperty); 
        set => LoadProperty(ActiveRoleProperty, value);
    }

    public static readonly PropertyInfo<Guid> IdProperty = RegisterProperty<Guid>(c => c.Id);
    public Guid Id
    {
        get => ReadProperty(IdProperty);
        set => LoadProperty(IdProperty, value);
    }

    public static readonly PropertyInfo<string> EmailProperty = RegisterProperty<string>(c => c.Email);
    public string Email
    {
        get => ReadProperty(EmailProperty); 
        set => LoadProperty(EmailProperty, value);
    }

    public static readonly PropertyInfo<string> FirstNameProperty = RegisterProperty<string>(c => c.FirstName, friendlyName: "First name");
    public string FirstName
    {
        get => ReadProperty(FirstNameProperty);
        set => LoadProperty(FirstNameProperty, value);
    }

    public static readonly PropertyInfo<string> LastNameProperty = RegisterProperty<string>(c => c.LastName, friendlyName: "Last name");
    public string LastName
    {
        get => ReadProperty(LastNameProperty);
        set => LoadProperty(LastNameProperty, value);
    }

    public static readonly PropertyInfo<bool> EmailConfirmedProperty = RegisterProperty<bool>(nameof(EmailConfirmed));
    public bool EmailConfirmed
    {
        get => ReadProperty(EmailConfirmedProperty);
        private set => LoadProperty(EmailConfirmedProperty, value);
    }



    [Execute]
    private async Task Execute(string username, [Inject] IUserDal dal)
    {
      var user = await dal.FetchAsync(username);
      Email = user.Email;
      FirstName = user.FirstName;
      LastName = user.LastName;
      ActiveRole = user.ActiveRole;
      Id = user.Id ?? Guid.Empty;
      IsNotAllowed = user.IsNotAllowed;
      IsLockedOut = user.IsLockedOut;
      RequiresTwoFactor = user.RequiresTwoFactor;
      Succeeded = user.Succeeded;
      EmailConfirmed = user.EmailConfirmed;

      RolesNames = [.. user.Roles];
    }

    [Execute]
    private async Task Execute(string username, string password, [Inject] IUserDal dal)
    {
        var user = await dal.FetchAsync(username, password);

        IsValid = user is { Succeeded: true };

        if (IsValid)
        {
            if (user != null)
            {
                Email = user.Email;
                FirstName = user.FirstName;
                LastName = user.LastName;
                ActiveRole = user.ActiveRole;
                IsNotAllowed = user.IsNotAllowed;
                IsLockedOut = user.IsLockedOut;
                RequiresTwoFactor = user.RequiresTwoFactor;
                Succeeded = user.Succeeded;
                EmailConfirmed = user.EmailConfirmed;
                Id = user.Id ?? Guid.Empty;
                Roles = [.. user.Roles];
            }
        }
        else
        {
            if (user != null)
            {
                IsNotAllowed = user.IsNotAllowed;
                IsLockedOut = user.IsLockedOut;
                RequiresTwoFactor = user.RequiresTwoFactor;
                Succeeded = user.Succeeded;
            }
        }
    }
  }
}
