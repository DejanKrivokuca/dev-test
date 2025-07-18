using System.Diagnostics;
using System.Threading;

using Ignyte.MOTB.BusinessLayer.FakeUsers;
using Ignyte.MOTB.DataAccess.FakeUsers.Query;
using Ignyte.MOTB.DataAccess.Users;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using Telerik.Blazor.Components.Common.Grid.Rows;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region Users

    /// <summary>
    /// 
    /// </summary>
    /// <param name="pageSize"></param>
    /// <param name="customerRoleId"></param>
    /// <param name="stopwatch"></param>
    /// <param name="totalCreated"></param>
    /// <param name="rnd"></param>
    /// <returns></returns>
    private async Task<int> CreateUsersPaged(int pageSize, Guid customerRoleId, Stopwatch stopwatch, int totalCreated,
        Random rnd)
    {
        var fakeUserListQueryPageObject = new FakeUserListQueryPageObject()
        {
            Skip = totalCreated,
            Take = pageSize
        };

        var jsonData = JsonConvert.SerializeObject(fakeUserListQueryPageObject);
        await vmFakeUserList.RefreshAsync(() => fakeUserListPortal.FetchAsync(jsonData, ""));

        var timeout = TimeSpan.FromSeconds(10);
        var stopwatchModel = Stopwatch.StartNew();

        while (vmFakeUserList.Model == null)
        {
            if (stopwatchModel.Elapsed > timeout)
            {
                Logger.LogError("The vmFakeUserList did not initialize within the expected time frame.");
                stopwatchModel.Stop();
                return totalCreated;
            }

            await Task.Delay(50); // short wait before the next check
        }

        if (vmFakeUserList.Model == null || !vmFakeUserList.Model.Any())
        {
            TimeSpentToCreateUsers = stopwatch.Elapsed;
            await InvokeAsync(StateHasChanged);
            return totalCreated;
        }

        var tasks = new List<Task>();

        foreach (var fakeUser in vmFakeUserList.Model)
        {
            if (totalCreated >= (_numberOfFakeUsersToAdd + _existingFakeUsersCount))
            {
                break;
            }

            await CreateNewUserAsync(customerRoleId, fakeUser, rnd);
            totalCreated++;
            _progressValueUsers += _progressStepUsers;
        }

        TimeSpentToCreateUsers = stopwatch.Elapsed;
        await InvokeAsync(StateHasChanged);
        return totalCreated;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="userRoleId"></param>
    /// <param name="fakeUser"></param>
    /// <param name="rnd"></param>
    /// <returns></returns>
    private async Task CreateNewUserAsync(Guid? userRoleId, FakeUser fakeUser, Random rnd)
    {
        // Generate a random date – DateJoined between 2024-10-01 and 2024-10-01 + 58 days
        int offset = rnd.Next(59); // 0 do 58
        DateTime dateJoined = new DateTime(2024, 10, 1).AddDays(offset);

        // DateLastAccessed – date same as or later than DateJoined
        int accessOffset = rnd.Next(59 - offset + 1); // 0 do (59 - offset)
        DateTime dateLastAccessed = dateJoined.AddDays(accessOffset);

        ApplicationUser user = new ApplicationUser
        {
            Username = fakeUser.Username,
            Email = fakeUser.Email,
            PhoneNumber = "123465789",
            FirstName = fakeUser.FirstName,
            LastName = fakeUser.LastName,
            StreetAddress1 = fakeUser.StreetAddress1,
            StreetAddress2 = fakeUser.StreetAddress2,
            City = fakeUser.City,
            ZipPostalCode = fakeUser.ZipPostalCode,
            FakeUser = true,
            EmailConfirmed = true,
            TermsAccepted = true,
            DateCreated = dateJoined,
            DateJoined = dateJoined,
            DateLastAccessed = dateLastAccessed,
            CreatedBy = await GetUserName()
        };

        await CreateUser(user, "P@ssw0rd", userRoleId);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="user"></param>
    /// <param name="password"></param>
    /// <param name="userRoleId"></param>
    /// <returns></returns>
    /// <exception cref="NullReferenceException"></exception>
    private async Task CreateUser(ApplicationUser user, string password, Guid? userRoleId)
    {
        try
        {
            // User creation
            IdentityResult userResult = await ApplicationUserManager.CreateAsync(user, password);

            if (userResult.Succeeded)
            {
                await vmUserRole.RefreshAsync(() => userRoleDataPortal.CreateAsync());
                // Role creation
                if (userRoleId != null)
                {
                    vmUserRole.Model.RoleId = userRoleId.Value;
                }
                else
                {
                    await ApplicationUserManager.DeleteAsync(user);
                    throw new NullReferenceException("Role ID is null.");
                }

                if (user.Id != null)
                {
                    _fakeUserList.Add(user.Id.Value);
                    vmUserRole.Model.UserId = user.Id.Value;
                }
                else
                {
                    throw new NullReferenceException("User ID is null after creation.");
                }

                await vmUserRole.SaveAsync();

                _fakeUsersAdded++;
            }
            else
            {
                _fakeUsersNotAdded++;
                foreach (var error in userResult.Errors)
                {
                    Logger.LogError("Error on user create: {Error}", error.Description);
                    TNS.ShowError(error.Description);
                }
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex.Message, "User not created");
            TNS.ShowError($"Did not create fake user for {ex.Message}");
            throw;
        }
    }

    #endregion
}