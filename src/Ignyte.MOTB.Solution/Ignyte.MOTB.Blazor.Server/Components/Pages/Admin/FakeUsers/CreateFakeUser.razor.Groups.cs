using System.Diagnostics;
using Ignyte.MOTB.DataAccess.Users.Query;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region Groups

    /// <summary>
    /// 
    /// </summary>
    /// <param name="rnd"></param>
    /// <returns></returns>
    private async Task<List<GroupTournamentWithUsers>> CreateGroupsAsync(Random rnd)
    {
        if (_fakeUsersAdded <= 0)
        {
            Logger.LogError("No fake users found to create groups.");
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

            await AddGroupsAsync(minGroupSize, maxGroupSize, _currentRow, paymentMethods, rnd, groupTournamentUsers);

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
    /// 
    /// </summary>
    /// <param name="minGroupSize"></param>
    /// <param name="maxGroupSize"></param>
    /// <param name="currentRow"></param>
    /// <param name="rnd"></param>
    /// <param name="paymentMethods"></param>
    /// <param name="groupTournamentUsers"></param>
    /// <returns></returns>
    private async Task AddGroupsAsync(int minGroupSize, int maxGroupSize, int currentRow, List<string> paymentMethods,
        Random rnd, GroupTournamentWithUsers groupTournamentUsers)
    {
        int groupSize = _random.Next(minGroupSize, maxGroupSize + 1);
        if (currentRow + groupSize > _fakeUsersAdded)
        {
            groupSize = _fakeUsersAdded - currentRow;
        }

        bool isPublic = (_random.NextDouble() < 0.3);
        bool isFantasy = (_random.NextDouble() < 0.3);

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

        var maxEntriesPerPlayer = rnd.Next(8) + 3;
        vmGroupToTournament.Model.MaxEntriesPerPlayer = maxEntriesPerPlayer;

        const int steps = ((1500 - 500) / 5) + 1;
        int entryPrice = (rnd.Next(steps) * 5) + 500;
        vmGroupToTournament.Model.EntryPrice = entryPrice;

        //Logger.LogInformation("Entry price: {EntryPrice}, Payment method: {PaymentMethod}, MaxEntries Per Player: {MaxEntriesPerPlayer}", entryPrice, paymentMethod, maxEntriesPerPlayer);


        vmGroupToTournament.Model.TTournamentKey = _fakeUsersTournamentKey!.Value;
        vmGroupToTournament.Model.TGameTypeKey = isFantasy ? _fantasyGameTypeKey : _traditionalGameTypeKey;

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
    /// 
    /// </summary>
    /// <param name="isPublic"></param>
    /// <param name="isFantasy"></param>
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
    /// 
    /// </summary>
    /// <param name="currentRow"></param>
    /// <param name="groupTournamentUsers"></param>
    /// <returns></returns>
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