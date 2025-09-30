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
    /// Asynchronously creates a batch of fake users in a paginated manner.
    /// </summary>
    /// <param name="pageSize">The number of fake users to create in each batch.</param>
    /// <param name="customerRoleId">The unique identifier of the customer role to assign to the created users.</param>
    /// <param name="stopwatch">The stopwatch instance used to measure the time elapsed during the user creation process.</param>
    /// <param name="totalCreated">The total number of fake users created so far.</param>
    /// <param name="rnd">An instance of <see cref="Random"/> used for generating random values during user creation.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the updated total number of fake users created.
    /// </returns>
    /// <remarks>
    /// This method fetches a paginated list of fake users, processes them, and creates new users until the specified limit is reached.
    /// It also updates the progress and ensures that the operation respects a timeout for data initialization.
    /// </remarks>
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
    /// Asynchronously creates a new fake user with the specified role, user details, and randomization logic.
    /// </summary>
    /// <param name="userRoleId">
    /// The optional identifier of the user role to assign to the new user.
    /// </param>
    /// <param name="fakeUser">
    /// The <see cref="FakeUser"/> instance containing the details of the fake user to be created.
    /// </param>
    /// <param name="rnd">
    /// An instance of <see cref="Random"/> used to generate randomized values for user properties such as 
    /// <c>DateJoined</c> and <c>DateLastAccessed</c>.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation.
    /// </returns>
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
    /// Creates a new user in the system with the specified details, assigns a role, and handles the user creation process.
    /// </summary>
    /// <param name="user">
    /// The <see cref="ApplicationUser"/> object containing the details of the user to be created.
    /// </param>
    /// <param name="password">
    /// The password to be assigned to the newly created user.
    /// </param>
    /// <param name="userRoleId">
    /// The unique identifier of the role to be assigned to the user. If <c>null</c>, the user creation process will fail.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation.
    /// </returns>
    /// <exception cref="NullReferenceException">
    /// Thrown when the <paramref name="userRoleId"/> is <c>null</c> or when the <c>Id</c> of the created user is <c>null</c>.
    /// </exception>
    /// <exception cref="Exception">
    /// Thrown when an unexpected error occurs during the user creation process.
    /// </exception>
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