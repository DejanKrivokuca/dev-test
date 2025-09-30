using System.Diagnostics;
using Ignyte.MOTB.DataAccess.Users.Query;
using Newtonsoft.Json;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region Groups

    /// <summary>
    /// Asynchronously creates groups of users for a tournament based on the provided random number generator.
    /// </summary>
    /// <param name="rnd">An instance of <see cref="Random"/> used to generate random values for group creation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="GroupTournamentWithUsers"/> representing the created groups.</returns>
    /// <remarks>
    /// This method performs the following operations:
    /// - Validates that there are fake users available for group creation.
    /// - Retrieves enabled group game types for the tournament.
    /// - Iteratively creates groups, assigns users, and updates progress.
    /// - Logs errors and displays notifications if prerequisites are not met.
    /// </remarks>
        private async Task<List<GroupTournamentWithUsers>> CreateGroupsAsync(Random rnd)
        {
            if (_fakeUsersAdded <= 0)
            {
                Logger.LogError("No fake users found to create groups.");
                return new List<GroupTournamentWithUsers>();
            }

        	var enabledGameTypes = GetEnabledGroupGameTypes();
            if (enabledGameTypes.Count == 0)
            {
                const string message = "Selected tournament does not have any enabled group game types.";
                Logger.LogError(message);
                TNS.ShowError(message, NotificationTarget.Server);
                return new List<GroupTournamentWithUsers>();
            }

            List<string> paymentMethods = new List<string> { "Visa", "MasterCard", "American Express", "Discover" };
            List<GroupTournamentWithUsers> groups = new List<GroupTournamentWithUsers>();

        _numberOfGroups = 0;
        _numberOfPrivateFantasyGroups = 0;
        _numberOfPrivateTraditionalGroups = 0;
        _numberOfPublicFantasyGroups = 0;
        _numberOfPublicTraditionalGroups = 0;

        _progressStepGroups = MaxValue / _fakeUsersAdded;
        _progressValueGroups = 0;

        int minGroupSize = 3;
        int maxGroupSize = 10;
        _currentRow = 0;

        var stopwatchGroups = new Stopwatch();
        stopwatchGroups.Start();
        while (_currentRow < _fakeUsersAdded)
        {
            var groupTournamentUsers = new GroupTournamentWithUsers();

            await AddGroupsAsync(minGroupSize, maxGroupSize, _currentRow, paymentMethods, rnd, enabledGameTypes,
                groupTournamentUsers);

            await InvokeAsync(StateHasChanged);
            await AddUsersToGroupsAsync(_currentRow, groupTournamentUsers);
            _currentRow += groupTournamentUsers.GroupSize;
            groups.Add(groupTournamentUsers);

            TimeSpentToCreateGroups = stopwatchGroups.Elapsed;
            _progressValueGroups += _progressStepGroups * groupTournamentUsers.GroupSize;

            await InvokeAsync(StateHasChanged);
        }

        TimeSpentToCreateGroups = stopwatchGroups.Elapsed;
        await InvokeAsync(StateHasChanged);

        stopwatchGroups.Stop();
        return groups;
    }

    /// <summary>
    /// Asynchronously adds groups to a tournament with specified parameters, including group size, payment methods, 
    /// and game type options. Updates the provided <paramref name="groupTournamentUsers"/> with the created group's details.
    /// </summary>
    /// <param name="minGroupSize">The minimum size of the group to be created.</param>
    /// <param name="maxGroupSize">The maximum size of the group to be created.</param>
    /// <param name="currentRow">The current row index in the list of fake users.</param>
    /// <param name="paymentMethods">A list of available payment methods for the group.</param>
    /// <param name="rnd">An instance of <see cref="Random"/> used for generating random values.</param>
    /// <param name="enabledGameTypes">A list of enabled game type options for the group.</param>
    /// <param name="groupTournamentUsers">An object to store details about the created group, including its key, size, and other properties.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <remarks>
    /// This method creates a group with randomized properties such as size, payment method, and game type. 
    /// It also handles saving the group details to the database and updates the provided <paramref name="groupTournamentUsers"/> object.
    /// </remarks>
    /// <exception cref="Exception">Thrown if an error occurs during group creation or saving.</exception>
    private async Task AddGroupsAsync(int minGroupSize, int maxGroupSize, int currentRow, List<string> paymentMethods,
        Random rnd, IReadOnlyList<GroupGameTypeOption> enabledGameTypes, GroupTournamentWithUsers groupTournamentUsers)
    {
        int groupSize = _random.Next(minGroupSize, maxGroupSize + 1);
        if (currentRow + groupSize > _fakeUsersAdded)
        {
            groupSize = _fakeUsersAdded - currentRow;
        }

        bool isPublic = (_random.NextDouble() < 0.3);
        var selectedGameType = enabledGameTypes[rnd.Next(enabledGameTypes.Count)];
        bool isFantasy = selectedGameType.IsFantasy;

        var groupName = $"Team {Guid.NewGuid().ToString().Substring(0, 8)}";
        var shortGroupName = groupName.ToLower().Replace(" ", "-");
        var leaderUserId = _fakeUserList[currentRow];

        await vmGroupToTournament.RefreshAsync(() => groupToTournamentPortal.CreateAsync());
        vmGroupToTournament.Model.CreatedBy = await GetUserName();
        vmGroupToTournament.Model.IsPublic = isPublic;
        vmGroupToTournament.Model.Name = groupName;
        vmGroupToTournament.Model.ShortName = shortGroupName;
        vmGroupToTournament.Model.GroupLeaderId = leaderUserId;

        var paymentMethod = paymentMethods[rnd.Next(paymentMethods.Count)];
        vmGroupToTournament.Model.EntryPaymentMethod = paymentMethod;

        var requestedMaxEntriesPerPlayer = rnd.Next(8) + 3;
        var maxEntriesPerPlayer = Math.Min(requestedMaxEntriesPerPlayer, _tournamentMaxEntriesPerPlayer);
        maxEntriesPerPlayer = Math.Max(1, maxEntriesPerPlayer);
        vmGroupToTournament.Model.MaxEntriesPerPlayer = maxEntriesPerPlayer;

        const int steps = ((1500 - 500) / 5) + 1;
        int entryPrice = (rnd.Next(steps) * 5) + 500;
        vmGroupToTournament.Model.EntryPrice = entryPrice;

        //Logger.LogInformation("Entry price: {EntryPrice}, Payment method: {PaymentMethod}, MaxEntries Per Player: {MaxEntriesPerPlayer}", entryPrice, paymentMethod, maxEntriesPerPlayer);
        vmGroupToTournament.Model.TTournamentKey = _fakeUsersTournamentKey!.Value;
        vmGroupToTournament.Model.TGameTypeKey = selectedGameType.GameTypeKey;

        await vmGroupToTournament.SaveAsync();

        if (vmGroupToTournament.Exception == null)
        {
            var groupId = (await groupToTournamentPortal.FetchAsync(vmGroupToTournament.Model.Key)).TGroupKey;

            groupTournamentUsers.GroupKey = groupId;
            groupTournamentUsers.GroupSize = groupSize;
            groupTournamentUsers.MaxNumberOfEntriesPerUser = maxEntriesPerPlayer;
            groupTournamentUsers.IsPublic = isPublic;
            groupTournamentUsers.IsFantasy = isFantasy;
            groupTournamentUsers.GroupToTournamentKey = vmGroupToTournament.Model.Key!.Value;
            groupTournamentUsers.UserIds.Add(leaderUserId);

            ManageCounters(isPublic, isFantasy);
        }
        else
        {
            Logger.LogError("Error creating group: {ExceptionObject}", vmGroupToTournament.Exception);
        }

    }

    /// <summary>
    /// Updates the counters for the number of groups based on their visibility and type.
    /// </summary>
    /// <param name="isPublic">Indicates whether the group is public.</param>
    /// <param name="isFantasy">Indicates whether the group is a fantasy group.</param>
    private void ManageCounters(bool isPublic, bool isFantasy)
    {
        if (isPublic)
        {
            if (isFantasy)
            {
                _numberOfPublicFantasyGroups++;
            }
            else
            {
                _numberOfPublicTraditionalGroups++;
            }
        }
        else
        {
            if (isFantasy)
            {
                _numberOfPrivateFantasyGroups++;
            }
            else
            {
                _numberOfPrivateTraditionalGroups++;
            }
        }

        _numberOfGroups++;
    }

    /// <summary>
    /// Asynchronously adds users to the specified group, associating them with the group tournament.
    /// </summary>
    /// <param name="currentRow">
    /// The index of the current row in the list of fake users, used to determine which users to add to the group.
    /// </param>
    /// <param name="groupTournamentUsers">
    /// The group tournament object that contains details about the group, including its size and associated user IDs.
    /// </param>
    /// <returns>
    /// A task that represents the asynchronous operation of adding users to the group.
    /// </returns>
    /// <remarks>
    /// This method iterates through the users in the specified range, associates them with the provided group, 
    /// and saves the association using the injected view model and data portal. It also updates the group 
    /// tournament object with the added user IDs.
    /// </remarks>
    private async Task AddUsersToGroupsAsync(int currentRow, GroupTournamentWithUsers groupTournamentUsers)
    {
        for (int j = 1; j < groupTournamentUsers.GroupSize; j++)
        {
            Guid userId = _fakeUserList[currentRow + j];
            await vmGroupToUser.RefreshAsync(() => groupToUserPortal.CreateAsync());
            vmGroupToUser.Model.CreatedBy = await GetUserName();
            vmGroupToUser.Model.TGroupKey = groupTournamentUsers.GroupKey;
            vmGroupToUser.Model.TIdentityUserId = userId;
            groupTournamentUsers.UserIds.Add(userId);

            await vmGroupToUser.SaveAsync();
        }
    }

    #endregion
}
