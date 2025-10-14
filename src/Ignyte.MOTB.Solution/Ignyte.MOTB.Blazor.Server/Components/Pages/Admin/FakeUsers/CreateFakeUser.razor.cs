using System.Diagnostics;
using System.Net;

using Ignyte.MOTB.BusinessLayer.FakeUsers;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.FakeUsers.Query;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;
using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.DataAccess.Users.Query;
using Ignyte.MOTB.DataLayer.Scripts;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;

using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers
{
    public partial class CreateFakeUser : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool SuccessSave { get; set; } = false;

        [CascadingParameter]
        protected bool IsPublicEnvironment { get; set; } = false;

        private TimeSpan TimeSpentToCreateUsers { get; set; }
        private TimeSpan TimeSpentToCreateGroups { get; set; }
        private TimeSpan TimeSpentToCreateFantasyEntries { get; set; }
        private TimeSpan TimeSpentToCreateTraditionalEntries { get; set; }

        private bool IsInteractive { get; set; }
        private List<TournamentToTeam> TournamentToTeams { get; set; } = new List<TournamentToTeam>();
        private Guid? TournamentToFantasyGameTypeKey { get; set; }
        private Guid? TournamentToTraditionalGameTypeKey { get; set; }

        private bool _createProcessIsActive = false;

        private Guid? FakeUserTournamentKey
        {
            get => _fakeUsersTournamentKey ?? Guid.Empty;
            set
            {
                _fakeUsersTournamentKey = value ?? Guid.Empty;
                ConfigureTournamentState();
            }
        }

        private string _renderMode = "unknown";
        private double _progressValueUsers;
        private int _progressStepUsers = 1;
        private double _progressValueGroups;
        private int _progressStepGroups = 1;
        private double _progressValueFantasyEntry;
        private int _progressStepFantasyEntry = 1;
        private double _progressValueTraditionalEntry;
        private int _progressStepTraditionalEntry = 1;
        private const int MaxValue = 1000000;
        private decimal _fantasyTournamentSalaryCap = -1;
        private int _existingFakeUsersCount = 0;

        private int _numberOfFakeUsersToAdd = 0;
        private int _fakeUsersAdded;
        private int _fakeUsersNotAdded;
        private int _numberOfPublicFantasyGroups;
        private int _numberOfPublicTraditionalGroups;
        private int _numberOfPrivateFantasyGroups;
        private int _numberOfPrivateTraditionalGroups;
        private int _numberOfGroups;
        private int _currentRow = 0;

        private int _totalNumberOfFantasyEntries;
        private int _totalNumberOfFantasyGroups;
        private int _numberOfFantasyGroupsProcessed;
        private int _numberOfFantasyEntriesCreated;
        private int _numberOfFantasyEntriesNotCreated;

        private int _totalNumberOfTraditionalEntries;
        private int _totalNumberOfTraditionalGroups;
        private int _numberOfTraditionalGroupsProcessed;
        private int _numberOfTraditionalEntriesCreated;
        private int _numberOfTraditionalEntriesNotCreated;

        private readonly Random _random = new Random();
        private Guid? _fakeUsersTournamentKey;
        private Guid? _masterBracketKey;
        private Guid _fantasyGameTypeKey;
        private Guid _traditionalGameTypeKey;
        private Tournament? _selectedTournament;
        private int _tournamentMaxEntriesPerPlayer = 1;
        private bool _isFantasyEnabledForGroups;
        private bool _isTraditionalEnabledForGroups;

        private List<GameType> _listGameTypes = [];
        private readonly List<Guid> _fakeUserList = [];
        private List<Tournament> _listTournaments = [];
        private readonly List<TournamentToTeam> _selectedTeams = [];
        private List<Game> _tournamentGames = [];
        // Tracks how many entries we have already generated per fake-user and tournament game type.
        private readonly Dictionary<(Guid UserId, Guid TournamentGameTypeKey), int> _entriesPerUserByGameType = new();

        private readonly record struct GroupGameTypeOption(Guid GameTypeKey, bool IsFantasy);

        private void ConfigureTournamentState()
        {
            _selectedTournament = _listTournaments.FirstOrDefault(t => t.Key == _fakeUsersTournamentKey);
            _masterBracketKey = _selectedTournament?.MasterTBracketKey;
            _tournamentMaxEntriesPerPlayer = Math.Max(1, _selectedTournament?.MaxEntriesPerPlayer ?? 1);
            _isFantasyEnabledForGroups = _selectedTournament?.GroupFantasyTournament ?? false;
            _isTraditionalEnabledForGroups = _selectedTournament?.GroupTraditionalTournament ?? false;
        }

        /// <summary>
        /// Retrieves the subset of tournaments that are open for entry creation and allow at least one group game mode.
        /// </summary>
        private async Task<List<Tournament>> LoadValidTournamentsAsync()
        {
            var query = new TournamentListQueryPageObject()
            {
                IsOpenForNewEntriesSearchTerm = true
            };

            var jsonData = JsonConvert.SerializeObject(query);
            var tournaments = (await tournamentListPortal.FetchAsync(jsonData, string.Empty)).ToList();
            tournaments.RemoveAll(t => TournamentSupportsGroupGeneration(t) is false);

            return tournaments.OrderBy(t => t.Name).ToList();
        }

        /// <summary>
        /// Returns true when the tournament exposes any game type that supports group participation.
        /// </summary>
        private static bool TournamentSupportsGroupGeneration(Tournament? tournament)
        {
            if (tournament == null)
            {
                return false;
            }

            return tournament.GroupFantasyTournament || tournament.GroupTraditionalTournament;
        }

        /// <summary>
        /// Calculates which tournament game types are available to generate fake groups for the current tournament.
        /// </summary>
        private IReadOnlyList<GroupGameTypeOption> GetEnabledGroupGameTypes()
        {
            var options = new List<GroupGameTypeOption>();

            if (_isFantasyEnabledForGroups && TournamentToFantasyGameTypeKey.HasValue && _fantasyGameTypeKey != Guid.Empty)
            {
                options.Add(new GroupGameTypeOption(_fantasyGameTypeKey, true));
            }

            if (_isTraditionalEnabledForGroups && TournamentToTraditionalGameTypeKey.HasValue && _traditionalGameTypeKey != Guid.Empty)
            {
                options.Add(new GroupGameTypeOption(_traditionalGameTypeKey, false));
            }

            return options;
        }

        /// <summary>
        /// Reserves a slot for the supplied user and game type combination. Returns false if the tournament cap has already been reached.
        /// </summary>
        private bool TryReserveEntry(Guid userId, Guid? tournamentGameTypeKey)
        {
            if (tournamentGameTypeKey == null || tournamentGameTypeKey == Guid.Empty)
            {
                return false;
            }

            var key = (userId, tournamentGameTypeKey.Value);
            if (_entriesPerUserByGameType.TryGetValue(key, out var currentCount) && currentCount >= _tournamentMaxEntriesPerPlayer)
            {
                return false;
            }

            _entriesPerUserByGameType[key] = currentCount + 1;
            return true;
        }

        /// <summary>
        /// Rolls back a previously reserved slot when entry creation failed.
        /// </summary>
        private void ReleaseEntryReservation(Guid userId, Guid? tournamentGameTypeKey)
        {
            if (tournamentGameTypeKey == null || tournamentGameTypeKey == Guid.Empty)
            {
                return;
            }

            var key = (userId, tournamentGameTypeKey.Value);
            if (_entriesPerUserByGameType.TryGetValue(key, out var currentCount) == false)
            {
                return;
            }

            if (currentCount <= 1)
            {
                _entriesPerUserByGameType.Remove(key);
            }
            else
            {
                _entriesPerUserByGameType[key] = currentCount - 1;
            }
        }

        /// <summary>
        /// Best-effort lookup that maps a logical game type (Fantasy/Traditional) to its tournament-specific row.
        /// </summary>
        private async Task<Guid?> ResolveTournamentGameTypeKeyAsync(Guid? gameTypeKey)
        {
            if (gameTypeKey == null || gameTypeKey == Guid.Empty || _fakeUsersTournamentKey == null ||
                _fakeUsersTournamentKey == Guid.Empty)
            {
                return null;
            }

            try
            {
                var mapping = await officialTournamentToGameTypePortal.FetchAsync(gameTypeKey.Value, _fakeUsersTournamentKey);
                return mapping?.Key;
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "Unable to resolve tournament game type mapping for GameTypeKey {GameTypeKey}.",
                    gameTypeKey);
                return null;
            }
        }

        /// <summary>
        /// Executes logic after the component has been rendered.
        /// </summary>
        /// <param name="firstRender">
        /// A boolean value indicating whether this is the first time the component has been rendered.
        /// </param>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation.
        /// </returns>
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    if (localRenderMode is RenderModes.ServerInteractive)
                    {
                        StateHasChanged();
                    }
                }
            }
            return Task.CompletedTask;
        }

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vmFakeUser.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            _listTournaments = await LoadValidTournamentsAsync();
            ConfigureTournamentState();

            _listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();
            _fantasyGameTypeKey = _listGameTypes.FirstOrDefault(gameType => gameType.Name.Equals("Fantasy"))!.Key!.Value;
            _traditionalGameTypeKey = _listGameTypes.FirstOrDefault(gameType => gameType.Name.Equals("Traditional"))!.Key!.Value;

            var userListQueryPageObject = new UserListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                FakeUserSearchTerm = "1"
            };

            string jsonData = JsonConvert.SerializeObject(userListQueryPageObject);
            _existingFakeUsersCount = (await readOnlyUserListTotalCountDataPortal.FetchAsync(jsonData)).TotalCount;

            await vmFakeUser.RefreshAsync(() => fakeUserPortal.CreateAsync());
            await userCreateIdentityValidator.RefreshAsync(() => userCreateIdentityValidatorDataPortal.CreateAsync());
            await userPasswordValidator.RefreshAsync(() => userPasswordValidatorDataPortal.CreateAsync());

            ResetProgress();
        }

        /// <summary>
        /// Resets the progress values and steps for various entities, including users, groups, 
        /// fantasy entries, and traditional entries, to their initial states.
        /// </summary>
        private void ResetProgress()
        {
            _progressValueUsers = 0;
            _progressStepUsers = 1;

            _progressValueGroups = 0;
            _progressStepGroups = 1;

            _progressValueFantasyEntry = 0;
            _progressStepFantasyEntry = 1;

            _progressValueTraditionalEntry = 0;
            _progressStepTraditionalEntry = 1;
        }

        /// <summary>
        /// Formats the given time, specified in milliseconds, into a string representation
        /// in the format "HH:mm:ss.fff".
        /// </summary>
        /// <param name="timeSpentInMilliseconds">
        /// The time duration in milliseconds to be formatted.
        /// </param>
        /// <returns>
        /// A string representing the formatted time in "HH:mm:ss.fff" format.
        /// </returns>
        private string CreateTimeSpentFormated(double timeSpentInMilliseconds)
        {
            TimeSpan timeSpent = TimeSpan.FromMilliseconds(timeSpentInMilliseconds);
            return $"{timeSpent.Hours:00}:{timeSpent.Minutes:00}:{timeSpent.Seconds:00}.{timeSpent.Milliseconds:000}";
        }

        /// <summary>
        /// Initiates the process of creating fake users for a tournament.
        /// </summary>
        /// <remarks>
        /// This method validates the input parameters, clears existing fake user data, and performs the following tasks:
        /// - Resolves tournament game type keys.
        /// - Fetches tournament teams and games.
        /// - Creates fake users in batches.
        /// - Creates groups and entries for both fantasy and traditional games.
        /// - Updates the existing fake user count.
        /// </remarks>
        /// <exception cref="Exception">
        /// Thrown when an error occurs during the fake user creation process.
        /// </exception>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        private async Task CreateFakeUsers()
        {
            _createProcessIsActive = true;

            try
            {
                if (_numberOfFakeUsersToAdd <= 0 )
                {
                    TNS.ShowError("Please enter a number of fake users to create.", NotificationTarget.Server);
                    return;
                }

                if ( _masterBracketKey == null || 
                     _masterBracketKey.Equals(Guid.Empty) ||
                     _fakeUsersTournamentKey == null ||
                     _fakeUsersTournamentKey.Equals(Guid.Empty))
                {
                    TNS.ShowError("Please select tournament", NotificationTarget.Server);
                    return;
                }

                _fakeUserList.Clear();
                ResetTimeSpent();
                ResetGroupCounters();
                ResetEntryCounters();

                TournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(_fakeUsersTournamentKey)).ToList();
                
                TournamentToFantasyGameTypeKey = await ResolveTournamentGameTypeKeyAsync(_fantasyGameTypeKey);
                TournamentToTraditionalGameTypeKey = await ResolveTournamentGameTypeKeyAsync(_traditionalGameTypeKey);

                if (TournamentToFantasyGameTypeKey.HasValue)
                {
                    try
                    {
                        var fantasyMapping = await officialTournamentToGameTypePortal.FetchAsync(TournamentToFantasyGameTypeKey.Value);
                        _fantasyTournamentSalaryCap = fantasyMapping?.FantasySalaryCup ?? -1;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWarning(ex, "Unable to fetch fantasy salary cap for tournament {TournamentKey}.",
                            _fakeUsersTournamentKey);
                        _fantasyTournamentSalaryCap = -1;
                    }
                }
                else
                {
                    _fantasyTournamentSalaryCap = -1;
                }

                _tournamentGames = (await gameListPortal.FetchAsync(_masterBracketKey)).ToList();

                Random rnd = new Random();

                _fakeUsersAdded = 0;
                _fakeUsersNotAdded = 0;

                _progressStepUsers = MaxValue / _numberOfFakeUsersToAdd;
                _progressValueUsers = 0;
                _progressValueGroups = 0;
                _progressValueFantasyEntry = 0;
                _progressValueTraditionalEntry = 0;

                int pageSize = _numberOfFakeUsersToAdd < 10 ? _numberOfFakeUsersToAdd : 10;
                //int pageSize = 10;
                var totalCreated = _existingFakeUsersCount;

                //await DatabaseUserRolesController.ForcePushRolesToDataBaseAsync(Logger);
                var customerRoleId = DatabaseUserRolesController.GetRoleByKey(RoleKeys.Customer).Id;

                var stopwatchUsers = new Stopwatch();
                stopwatchUsers.Start();

                while (totalCreated < (_numberOfFakeUsersToAdd + _existingFakeUsersCount))
                {
                    totalCreated = await CreateUsersPaged(pageSize, customerRoleId, stopwatchUsers, totalCreated, rnd);
                }

                TimeSpentToCreateUsers = stopwatchUsers.Elapsed;
                await InvokeAsync(StateHasChanged);

                stopwatchUsers.Stop();

                var groups = await CreateGroupsAsync(rnd);

                await CreateFantasyEntriesAsync(groups);
                await CreateTraditionalEntriesAsync(groups);

                var userListQueryPageObject = new UserListQueryPageObject()
                {
                    Skip = 0,
                    Take = int.MaxValue,
                    FakeUserSearchTerm = "1"
                };
                string jsonData = JsonConvert.SerializeObject(userListQueryPageObject);
                _existingFakeUsersCount = (await readOnlyUserListTotalCountDataPortal.FetchAsync(jsonData)).TotalCount;
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error creating fake users");
                TNS.ShowError($"Error creating fake users {ex.Message}", NotificationTarget.Server);
                throw;
            }
            finally
            {
                _createProcessIsActive = false;
            }

            TNS.ShowSuccess($"Fake users created successfully.");
        }

        /// <summary>
        /// Resets the time tracking properties related to the creation of fake users, groups, 
        /// fantasy entries, and traditional entries. This method sets all relevant time spans to zero.
        /// </summary>
        private void ResetTimeSpent()
        {
            TimeSpentToCreateUsers = TimeSpan.Zero;
            TimeSpentToCreateGroups = TimeSpan.Zero;
            TimeSpentToCreateFantasyEntries = TimeSpan.Zero;
            TimeSpentToCreateTraditionalEntries = TimeSpan.Zero;
        }

        /// <summary>
        /// Resets the counters related to group statistics, including public and private fantasy and traditional groups.
        /// </summary>
        /// <remarks>
        /// This method initializes the counters for various group types and resets the current row index.
        /// It is typically used as part of the process to prepare for creating or managing fake users.
        /// </remarks>
        private void ResetGroupCounters()
        {
            _numberOfPublicFantasyGroups = 0;
            _numberOfPublicTraditionalGroups = 0;
            _numberOfPrivateFantasyGroups = 0;
            _numberOfPrivateTraditionalGroups = 0;
            _numberOfGroups = 0;
            _currentRow = 0;
        }

        /// <summary>
        /// Resets all counters related to fantasy and traditional entries, as well as the tracking of entries per user by game type.
        /// </summary>
        /// <remarks>
        /// This method clears and reinitializes the following counters:
        /// - Total number of fantasy entries and groups.
        /// - Number of fantasy groups processed.
        /// - Number of fantasy entries created and not created.
        /// - Total number of traditional entries and groups.
        /// - Number of traditional groups processed.
        /// - Number of traditional entries created and not created.
        /// Additionally, it clears the dictionary tracking entries per user by game type.
        /// </remarks>
        private void ResetEntryCounters()
        {
            _totalNumberOfFantasyEntries = 0;
            _totalNumberOfFantasyGroups = 0;
            _numberOfFantasyGroupsProcessed = 0;
            _numberOfFantasyEntriesCreated = 0;
            _numberOfFantasyEntriesNotCreated = 0;

            _totalNumberOfTraditionalEntries = 0;
            _totalNumberOfTraditionalGroups = 0;
            _numberOfTraditionalGroupsProcessed = 0;
            _numberOfTraditionalEntriesCreated = 0;
            _numberOfTraditionalEntriesNotCreated = 0;

            _entriesPerUserByGameType.Clear();
        }
    }


    /// <summary>
    /// Represents a group of users associated with a tournament, including details about the group size,
    /// tournament association, and user-specific configurations.
    /// </summary>
    /// <remarks>
    /// This class is used to manage and organize groups of users participating in tournaments. 
    /// It includes properties to define the group size, maximum number of entries per user, 
    /// and whether the group is public or fantasy-based. Additionally, it maintains a list of user IDs 
    /// associated with the group.
    /// </remarks>
    class GroupTournamentWithUsers
    {
        public Guid GroupKey { get; set; }
        public Guid GroupToTournamentKey { get; set; }
        public int GroupSize { get; set; }
        public int MaxNumberOfEntriesPerUser { get; set; }
        public bool IsPublic { get; set; }
        public bool IsFantasy { get; set; }
        public List<Guid> UserIds { get; set; } = new List<Guid>();
    }
}
