using Ignyte.MOTB.DataLayer.Authentication.Entities;
using Ignyte.MOTB.DataLayer.Authentication.Stores;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Ignyte.MOTB.DataLayer.Authentication.Extensions;
public static class ServiceExtensions
{
    public static IdentityBuilder AddDlgIdentityStores(this IdentityBuilder builder)
    {
        AddStores(builder.Services, builder.UserType, builder.RoleType!);

        return builder;
    }

    public static IdentityBuilder AddDlgIdentityStores<TRoleClaim>(this IdentityBuilder builder)
        where TRoleClaim : DlgIdentityRoleClaim
    {
        AddStores(builder.Services, builder.UserType, builder.RoleType!, typeof(TRoleClaim));

        return builder;
    }

    public static IdentityBuilder AddDlgIdentityStores<TRoleClaim, TUserClaim>(this IdentityBuilder builder)
        where TRoleClaim : DlgIdentityRoleClaim
        where TUserClaim : DlgIdentityUserClaim
    {
        AddStores(builder.Services, builder.UserType, builder.RoleType!, typeof(TRoleClaim));

        return builder;
    }

    public static IdentityBuilder AddDlgIdentityStores<TRoleClaim, TUserClaim, TUserLogin>(this IdentityBuilder builder)
        where TRoleClaim : DlgIdentityRoleClaim
        where TUserClaim : DlgIdentityUserClaim
        where TUserLogin : DlgIdentityUserLogin
    {
        AddStores(builder.Services, builder.UserType, builder.RoleType!, typeof(TRoleClaim), typeof(TUserClaim), typeof(TUserLogin));

        return builder;
    }

    private static void AddStores(IServiceCollection services, Type userType, Type? roleType = null, Type? roleClaimType = null, Type? userClaimType = null, Type? userLoginType = null)
    {
        roleType ??= typeof(DlgIdentityRole);
        roleClaimType ??= typeof(DlgIdentityRoleClaim);
        userClaimType ??= typeof(DlgIdentityUserClaim);
        userLoginType ??= typeof(DlgIdentityUserLogin);

        Type userStoreType = typeof(DlgUserStore<,,,,>).MakeGenericType(userType, roleClaimType, userClaimType, userLoginType, roleType);
        Type roleStoreType = typeof(DlgRoleStore<,,>).MakeGenericType(roleType, userType, roleClaimType);

        services.AddTransient(typeof(IUserStore<>).MakeGenericType(userType), userStoreType); //Create the DLG User Store ex. DlgUserStore<CustomUser>
        services.AddTransient(typeof(IRoleStore<>).MakeGenericType(roleType), roleStoreType); //Create the DLG Role Store ex. DlgRoleStore<CustomRole>
    }
}
