using System.Diagnostics;

using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Users.Query;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.DataAccess.FantasyEntries.Query;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries.Query;
using Ignyte.MOTB.DataLayer.Scripts;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers
{
    public partial class CreateFakeUser : CustomComponentBase, IDisposable
    {
        private IOpenAIFakeDataGeneratorService? _cachedOpenAiGenerator;

        /// <summary>
        /// Gets the appropriate OpenAI fake data generator service based on the current MOTBEnvironment.
        /// This property uses the factory to select between English (US) and Serbian (latinica) localized services.
        /// The service instance is cached for the lifetime of the component to preserve token usage tracking.
        /// </summary>
        private IOpenAIFakeDataGeneratorService OpenAiGenerator
        {
            get
            {
                if (_cachedOpenAiGenerator == null)
                {
                    _cachedOpenAiGenerator = FakeDataGeneratorFactory.GetService(Environment);
                }
                return _cachedOpenAiGenerator;
            }
        }

        [Parameter]
        public Guid? Key { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool SuccessSave { get; set; } = false;

        [CascadingParameter]
        protected bool IsPublicEnvironment { get; set; } = false;

        private Stopwatch? _mainStopwatch;
        private Stopwatch? _usersStopwatch;
        private Stopwatch? _groupsStopwatch;
        private Stopwatch? _fantasyStopwatch;
        private Stopwatch? _traditionalStopwatch;
        private Stopwatch? _officialGroupStopwatch;

        private TimeSpan TotalTimeSpent => _mainStopwatch?.Elapsed ?? TimeSpan.Zero;
        private TimeSpan TimeSpentToCreateUsers => _usersStopwatch?.Elapsed ?? TimeSpan.Zero;
        private TimeSpan TimeSpentToCreateGroups => _groupsStopwatch?.Elapsed ?? TimeSpan.Zero;
        private TimeSpan TimeSpentToCreateFantasyEntries => _fantasyStopwatch?.Elapsed ?? TimeSpan.Zero;
        private TimeSpan TimeSpentToCreateTraditionalEntries => _traditionalStopwatch?.Elapsed ?? TimeSpan.Zero;
        private TimeSpan TimeSpentToCreateOfficialGroup => _officialGroupStopwatch?.Elapsed ?? TimeSpan.Zero;

        private bool IsInteractive { get; set; }
        private List<TournamentToTeam> TournamentToTeams { get; set; } = new List<TournamentToTeam>();
        private Guid? TournamentToFantasyGameTypeKey { get; set; }
        private Guid? TournamentToTraditionalGameTypeKey { get; set; }
        private Guid? TournamentToRandomPickGameTypeKey { get; set; }

        private bool _createProcessIsActive = false;
        private System.Threading.Timer? _uiUpdateTimer;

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
        private Guid _randomPickGameTypeKey;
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
        private readonly Dictionary<Guid, UserPersonaContext> _userContextByUserId = new();
        private readonly Dictionary<Guid, int> _entryCountByUserId = new();
        private readonly Dictionary<Guid, string> _groupNamesByGroupKey = new();
        private readonly HashSet<string> _usedFantasyEntryNames = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _usedTraditionalEntryNames = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _usedRandomPickEntryNames = new(StringComparer.OrdinalIgnoreCase);

        // Official Group state
        private bool _includeOfficialGroupEntries = true;
        private double _progressValueOfficialGroup;
        private double _progressStepOfficialGroup = 1;
        private int _totalNumberOfOfficialGroupEntries;
        private int _numberOfOfficialGroupEntriesCreated;
        private int _numberOfOfficialGroupEntriesNotCreated;

        // Database duplicate prevention - populated once at component initialization
        private readonly HashSet<string> _existingUsernames = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _existingEmails = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _existingGroupNames = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _existingGroupShortNames = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _existingFantasyEntryNames = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _existingTraditionalEntryNames = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Represents a game type option for group generation.
        /// </summary>
        /// <param name="GameTypeKey">The unique identifier for the game type.</param>
        /// <param name="IsFantasy">True if this is a Fantasy game type, false for Traditional.</param>
        private readonly record struct GroupGameTypeOption(Guid GameTypeKey, bool IsFantasy);

        /// <summary>
        /// Configures the tournament state based on the currently selected tournament.
        /// Updates master bracket key, entry limits, and enabled group game types.
        /// </summary>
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
        /// Filters tournaments to only include those with Fantasy or Traditional group support.
        /// </summary>
        /// <returns>A list of tournaments ordered by name that support group generation.</returns>
        private async Task<List<Tournament>> LoadValidTournamentsAsync()
        {
            var query = new TournamentListQueryPageObject()
            {
                IsOpenForNewEntriesSearchTerm = true,
                IsPublishedSearchTerm = null
            };

            var jsonData = JsonConvert.SerializeObject(query);
            var tournaments = (await tournamentListPortal.FetchAsync(jsonData, string.Empty)).ToList();
            tournaments.RemoveAll(t => TournamentSupportsGroupGeneration(t) is false);

            return tournaments.OrderBy(t => t.Name).ToList();
        }

        /// <summary>
        /// Determines whether the tournament supports group generation for any game type.
        /// A tournament supports group generation if it has either Fantasy or Traditional group tournaments enabled.
        /// </summary>
        /// <param name="tournament">The tournament to check for group support.</param>
        /// <returns>True if the tournament supports Fantasy or Traditional group mode, otherwise false.</returns>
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
        /// Returns a list of game type options (Fantasy and/or Traditional) that are enabled for group play.
        /// </summary>
        /// <returns>A read-only list of enabled group game type options.</returns>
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
        /// Attempts to reserve an entry slot for the specified user and game type combination.
        /// Validates against the tournament's maximum entries per player limit.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <param name="tournamentGameTypeKey">The unique identifier of the tournament game type.</param>
        /// <returns>True if the entry was successfully reserved, false if the tournament cap has been reached or parameters are invalid.</returns>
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
        /// Releases a previously reserved entry slot when entry creation fails or needs to be rolled back.
        /// Decrements the entry count for the user/game type combination or removes the entry if count reaches zero.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <param name="tournamentGameTypeKey">The unique identifier of the tournament game type.</param>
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
        /// Resolves a logical game type (Fantasy/Traditional) to its tournament-specific game type key.
        /// Performs a best-effort lookup in the tournament's game type mappings.
        /// </summary>
        /// <param name="gameTypeKey">The logical game type key to resolve.</param>
        /// <returns>The tournament-specific game type key if found, otherwise null.</returns>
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

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                vmFakeUser.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    _listTournaments = await LoadValidTournamentsAsync();
                    ConfigureTournamentState();

                    _listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();
                    _fantasyGameTypeKey =
                        _listGameTypes.FirstOrDefault(gameType => gameType.Name.Equals("Fantasy"))!.Key!
                            .Value;
                    _traditionalGameTypeKey =
                        _listGameTypes.FirstOrDefault(gameType => gameType.Name.Equals("Traditional"))!.Key!.Value;

                    var randomPickGameType = _listGameTypes.FirstOrDefault(gameType => gameType.Name != null && gameType.Name.Equals(Constants.Entry.Name.RandomPick));
                    _randomPickGameTypeKey = randomPickGameType?.Key ?? Guid.Empty;

                    var userListQueryPageObject = new UserListQueryPageObject()
                    {
                        Skip = 0,
                        Take = int.MaxValue,
                        FakeUserSearchTerm = "1"
                    };

                    var jsonData = JsonConvert.SerializeObject(userListQueryPageObject);
                    _existingFakeUsersCount =
                        (await readOnlyUserListTotalCountDataPortal.FetchAsync(jsonData)).TotalCount;

                    await vmFakeUser.RefreshAsync(() => fakeUserPortal.CreateAsync());
                    await userCreateIdentityValidator.RefreshAsync(() =>
                        userCreateIdentityValidatorDataPortal.CreateAsync());
                    await userPasswordValidator.RefreshAsync(() => userPasswordValidatorDataPortal.CreateAsync());

                    // Load existing usernames/emails immediately (not tournament-specific)
                    await LoadExistingUsernamesAndEmailsAsync();

                    ResetProgress();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed. {ex.Message}", NotificationTarget.Server);
                // Optionally log the error
            }
        }

        /// <summary>
        /// Resets all progress tracking values and step increments to their initial states.
        /// Includes progress for users, groups, fantasy entries, and traditional entries.
        /// Called at the start of the fake user generation process.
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

            _progressValueOfficialGroup = 0;
            _progressStepOfficialGroup = 1;
        }

        /// <summary>
        /// Formats a time duration in milliseconds into a human-readable string.
        /// </summary>
        /// <param name="timeSpentInMilliseconds">The time duration in milliseconds to format.</param>
        /// <returns>A formatted time string in "HH:mm:ss.fff" format (hours:minutes:seconds.milliseconds).</returns>
        private string CreateTimeSpentFormated(double timeSpentInMilliseconds)
        {
            var timeSpent = TimeSpan.FromMilliseconds(timeSpentInMilliseconds);
            return $"{timeSpent.Hours:00}:{timeSpent.Minutes:00}:{timeSpent.Seconds:00}.{timeSpent.Milliseconds:000}";
        }

        /// <summary>
        /// Orchestrates the complete fake user generation process for a tournament.
        /// This is the main entry point that coordinates user creation, group formation, and entry generation.
        /// </summary>
        /// <remarks>
        /// Process flow:
        /// 1. Validates input parameters (user count, tournament selection)
        /// 2. Initializes stopwatches and UI update timer for real-time progress tracking
        /// 3. Resets all counters and clears tracking dictionaries
        /// 4. Resolves tournament game type keys (Fantasy/Traditional)
        /// 5. Fetches tournament teams, games, and salary cap information
        /// 6. Creates fake users in configurable batch sizes
        /// 7. Creates groups with fake users
        /// 8. Generates fantasy and traditional entries in parallel
        /// 9. Updates final fake user count
        ///
        /// Performance features:
        /// - Uses configurable batch sizes from appsettings for optimal API usage
        /// - Runs fantasy and traditional entry creation in parallel (Task.WhenAll)
        /// - Updates UI every 250ms via background timer during generation
        /// - Tracks individual stopwatches for each phase (users, groups, fantasy, traditional)
        /// </remarks>
        /// <exception cref="Exception">
        /// Thrown when validation fails or an error occurs during any phase of fake user creation.
        /// All stopwatches are stopped and timers disposed in finally block.
        /// </exception>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task CreateFakeUsers()
        {
            _createProcessIsActive = true;

            // Start periodic UI update timer (every 250ms)
            _uiUpdateTimer = new System.Threading.Timer(async _ =>
            {
                await InvokeAsync(StateHasChanged);
            }, null, TimeSpan.FromMilliseconds(250), TimeSpan.FromMilliseconds(250));

            try
            {
                if (_numberOfFakeUsersToAdd <= 0)
                {
                    TNS.ShowError("Please enter a number of fake users to create.", NotificationTarget.Server);
                    return;
                }

                if (_masterBracketKey == null ||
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
                _userContextByUserId.Clear();
                _entryCountByUserId.Clear();

                // Reset OpenAI token usage counter at the start of fake user generation
                OpenAiGenerator.ResetTokenUsage();

                // Start main stopwatch - runs continuously until the end
                _mainStopwatch = Stopwatch.StartNew();

                TournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(_fakeUsersTournamentKey)).ToList();

                // Load tournament-specific existing names to prevent duplicates
                // Load group data once and reuse it to avoid redundant queries and connection pool exhaustion
                var (groupList, groupKeys) = await LoadGroupToTournamentDataAsync();
                LoadExistingGroupNamesAsync(groupList);
                await LoadExistingFantasyEntryNamesAsync(groupKeys);
                await LoadExistingTraditionalEntryNamesAsync(groupKeys);

                TournamentToFantasyGameTypeKey = await ResolveTournamentGameTypeKeyAsync(_fantasyGameTypeKey);
                TournamentToTraditionalGameTypeKey = await ResolveTournamentGameTypeKeyAsync(_traditionalGameTypeKey);
                TournamentToRandomPickGameTypeKey = await ResolveTournamentGameTypeKeyAsync(_randomPickGameTypeKey);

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

                var rnd = new Random();

                _fakeUsersAdded = 0;
                _fakeUsersNotAdded = 0;

                _progressStepUsers = MaxValue / _numberOfFakeUsersToAdd;
                _progressValueUsers = 0;
                _progressValueGroups = 0;
                _progressValueFantasyEntry = 0;
                _progressValueTraditionalEntry = 0;

                // Use batch size from appsettings when AI is enabled, otherwise use smaller batch for fallback
                var configuredBatchSize = OpenAiSettingsOptions?.Value?.Enabled == true
                    ? Math.Clamp(OpenAiSettingsOptions.Value.UserProfileBatchSize, 1, 100)
                    : 10; // Fallback batch size when AI is disabled

                var pageSize = Math.Min(_numberOfFakeUsersToAdd, configuredBatchSize);
                Logger.LogInformation("[CreateFakeUser] User creation pageSize: {PageSize} (AI Enabled: {AIEnabled}, Configured: {Configured}). Total users to create: {TotalUsers}",
                    pageSize,
                    OpenAiSettingsOptions?.Value?.Enabled ?? false,
                    configuredBatchSize,
                    _numberOfFakeUsersToAdd);

                var totalCreated = _existingFakeUsersCount;

                //await DatabaseUserRolesController.ForcePushRolesToDataBaseAsync(Logger);
                var customerRoleId = DatabaseUserRolesController.GetRoleByKey(RoleKeys.Customer).Id;

                // Start users stopwatch - only runs during user creation
                _usersStopwatch = Stopwatch.StartNew();

                while (totalCreated < (_numberOfFakeUsersToAdd + _existingFakeUsersCount))
                {
                    totalCreated = await CreateUsersPaged(pageSize, customerRoleId, _usersStopwatch, totalCreated, rnd);
                }

                // Stop users stopwatch
                _usersStopwatch.Stop();
                await InvokeAsync(StateHasChanged);

                var groups = await CreateGroupsAsync(rnd);

                // Execute Fantasy and Traditional entry creation in parallel since they are independent
                var fantasyTask = CreateFantasyEntriesAsync(groups);
                var traditionalTask = CreateTraditionalEntriesAsync(groups);
                await Task.WhenAll(fantasyTask, traditionalTask);

                // Phase 4: Official Group entries (if enabled)
                if (_includeOfficialGroupEntries)
                {
                    _officialGroupStopwatch = Stopwatch.StartNew();
                    await CreateOfficialGroupEntriesAsync();
                    _officialGroupStopwatch.Stop();
                }

                var userListQueryPageObject = new UserListQueryPageObject()
                {
                    Skip = 0,
                    Take = int.MaxValue,
                    FakeUserSearchTerm = "1"
                };
                var jsonData = JsonConvert.SerializeObject(userListQueryPageObject);
                _existingFakeUsersCount = (await readOnlyUserListTotalCountDataPortal.FetchAsync(jsonData)).TotalCount;

                // Stop main stopwatch
                _mainStopwatch?.Stop();

                // Log comprehensive summary
                Logger.LogInformation(
                    "[CreateFakeUser] === GENERATION COMPLETE === " +
                    "Users: {UsersCreated}/{UsersTotal} (failed: {UsersFailed}), " +
                    "Groups: {GroupsCreated}, " +
                    "Fantasy entries: {FantasyCreated}/{FantasyTotal} (failed: {FantasyFailed}), " +
                    "Traditional entries: {TraditionalCreated}/{TraditionalTotal} (failed: {TraditionalFailed}), " +
                    "Official group entries: {OfficialCreated}/{OfficialTotal} (failed: {OfficialFailed}). " +
                    "Time: Users={UsersTime}ms, Groups={GroupsTime}ms, Fantasy={FantasyTime}ms, Traditional={TraditionalTime}ms, OfficialGroup={OfficialTime}ms, Total={TotalTime}ms",
                    _fakeUsersAdded, _numberOfFakeUsersToAdd, _fakeUsersNotAdded,
                    _numberOfGroups,
                    _numberOfFantasyEntriesCreated, _totalNumberOfFantasyEntries, _numberOfFantasyEntriesNotCreated,
                    _numberOfTraditionalEntriesCreated, _totalNumberOfTraditionalEntries, _numberOfTraditionalEntriesNotCreated,
                    _numberOfOfficialGroupEntriesCreated, _totalNumberOfOfficialGroupEntries, _numberOfOfficialGroupEntriesNotCreated,
                    _usersStopwatch?.ElapsedMilliseconds ?? 0,
                    _groupsStopwatch?.ElapsedMilliseconds ?? 0,
                    _fantasyStopwatch?.ElapsedMilliseconds ?? 0,
                    _traditionalStopwatch?.ElapsedMilliseconds ?? 0,
                    _officialGroupStopwatch?.ElapsedMilliseconds ?? 0,
                    _mainStopwatch?.ElapsedMilliseconds ?? 0);

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error creating fake users");
                TNS.ShowError($"Error creating fake users {ex.Message}", NotificationTarget.Server);

                // Stop main stopwatch on error
                _mainStopwatch?.Stop();

                throw;
            }
            finally
            {
                // Stop the UI update timer
                Dispose();
                _createProcessIsActive = false;
            }

            TNS.ShowSuccess($"Fake users created successfully.");
        }

        /// <summary>
        /// Resets all stopwatch instances and clears time tracking for the fake user generation process.
        /// Stops all running stopwatches (main, users, groups, fantasy, traditional) and sets them to null.
        /// Called at the start of a new generation cycle to ensure clean state.
        /// </summary>
        private void ResetTimeSpent()
        {
            _mainStopwatch?.Stop();
            _usersStopwatch?.Stop();
            _groupsStopwatch?.Stop();
            _fantasyStopwatch?.Stop();
            _traditionalStopwatch?.Stop();
            _officialGroupStopwatch?.Stop();

            _mainStopwatch = null;
            _usersStopwatch = null;
            _groupsStopwatch = null;
            _fantasyStopwatch = null;
            _traditionalStopwatch = null;
            _officialGroupStopwatch = null;
        }

        /// <summary>
        /// Disposes of component resources, specifically the UI update timer.
        /// Called automatically by Blazor framework when the component is destroyed.
        /// </summary>
        public void Dispose()
        {
            _uiUpdateTimer?.Dispose();
            _uiUpdateTimer = null;
        }

        /// <summary>
        /// Resets all group-related counters and tracking dictionaries to their initial state.
        /// Clears counts for public/private fantasy/traditional groups and group name mappings.
        /// Called at the start of the fake user generation process to ensure clean state.
        /// </summary>
        private void ResetGroupCounters()
        {
            _numberOfPublicFantasyGroups = 0;
            _numberOfPublicTraditionalGroups = 0;
            _numberOfPrivateFantasyGroups = 0;
            _numberOfPrivateTraditionalGroups = 0;
            _numberOfGroups = 0;
            _currentRow = 0;
            _groupNamesByGroupKey.Clear();
        }

        /// <summary>
        /// Loads all existing usernames and emails from AspNetUsers table into HashSets.
        /// Uses custom DLG ORM via IUserDal to fetch all users.
        /// Called once at component initialization to prevent username/email duplicates.
        /// </summary>
        /// <summary>
        /// Loads GroupToTournament data once for reuse across multiple Load methods.
        /// Prevents redundant database queries and reduces connection pool usage.
        /// </summary>
        private async Task<(List<GroupToTournament> groups, HashSet<Guid> keys)> LoadGroupToTournamentDataAsync()
        {
            if (_fakeUsersTournamentKey == null || _fakeUsersTournamentKey == Guid.Empty)
            {
                Logger.LogWarning("[DuplicatePrevention] Cannot load group data - no tournament selected.");
                return (new List<GroupToTournament>(), new HashSet<Guid>());
            }

            try
            {
                var query = new GroupToTournamentListQueryPageObject()
                {
                    TournamentIsPublishedSearchTerm = null,
                    Skip = 0,
                    Take = int.MaxValue,
                    TournamentKeySearchTerm = _fakeUsersTournamentKey
                };
                var jsonData = JsonConvert.SerializeObject(query);
                var groupToTournaments = await groupToTournamentListPortal.FetchAsync(jsonData, string.Empty);

                var groupList = groupToTournaments.ToList();
                var keySet = new HashSet<Guid>(groupList.Select(g => g.Key ?? Guid.Empty).Where(k => k != Guid.Empty));

                Logger.LogInformation("[DuplicatePrevention] Loaded {Count} groups for tournament {TournamentKey}.",
                    groupList.Count, _fakeUsersTournamentKey);

                return (groupList, keySet);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "[DuplicatePrevention] Failed to load group data.");
                return (new List<GroupToTournament>(), new HashSet<Guid>());
            }
        }

        private async Task LoadExistingUsernamesAndEmailsAsync()
        {
            try
            {
                // Use CSLA DataPortal to fetch username/email data through Business Layer
                // Optimized method queries only Username and Email fields
                // Avoids expensive CreateDTOForFetch with UserManager.FindByNameAsync + GetRolesAsync per user
                // For 5,000 users: 1 query instead of 10,001 queries
                var usernameEmailList = await readOnlyUserUsernameEmailListPortal.FetchAsync();

                foreach (var item in usernameEmailList)
                {
                    if (!string.IsNullOrWhiteSpace(item.Username))
                        _existingUsernames.Add(item.Username);
                    if (!string.IsNullOrWhiteSpace(item.Email))
                        _existingEmails.Add(item.Email);
                }

                Logger.LogInformation("[DuplicatePrevention] Loaded {UsernameCount} usernames, {EmailCount} emails from database.",
                    _existingUsernames.Count, _existingEmails.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "[DuplicatePrevention] Failed to load existing usernames/emails from database.");
            }
        }

        /// <summary>
        /// Loads all group names and short names for the selected tournament into HashSets.
        /// Uses pre-loaded GroupToTournament data to avoid redundant database queries.
        /// </summary>
        private void LoadExistingGroupNamesAsync(List<GroupToTournament> groupToTournaments)
        {
            try
            {
                foreach (var gtt in groupToTournaments)
                {
                    if (!string.IsNullOrWhiteSpace(gtt.Name))
                        _existingGroupNames.Add(gtt.Name);

                    if (!string.IsNullOrWhiteSpace(gtt.ShortName))
                        _existingGroupShortNames.Add(gtt.ShortName);
                }

                Logger.LogInformation("[DuplicatePrevention] Loaded {NameCount} group names and {ShortNameCount} short names for tournament {TournamentKey}.",
                    _existingGroupNames.Count, _existingGroupShortNames.Count, _fakeUsersTournamentKey);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "[DuplicatePrevention] Failed to load existing group names.");
            }
        }

        /// <summary>
        /// Loads all fantasy entry names for the selected tournament into HashSet.
        /// Uses pre-loaded GroupToTournament keys to avoid redundant database queries.
        /// </summary>
        private async Task LoadExistingFantasyEntryNamesAsync(HashSet<Guid> gttKeys)
        {
            if (_fakeUsersTournamentKey == null || _fakeUsersTournamentKey == Guid.Empty)
            {
                Logger.LogWarning("[DuplicatePrevention] Cannot load fantasy entry names - no tournament selected.");
                return;
            }

            try
            {
                // Fetch all fantasy entries and filter by pre-loaded GroupToTournament keys
                var entryQuery = new FantasyEntryListQueryPageObject()
                {
                    Skip = 0,
                    Take = int.MaxValue
                };
                var entryJsonData = JsonConvert.SerializeObject(entryQuery);
                var allEntries = await fantasyEntryListPortal.FetchAsync(entryJsonData, string.Empty);

                foreach (var entry in allEntries)
                {
                    if (entry.TGroupToTournamentKey.HasValue &&
                        gttKeys.Contains(entry.TGroupToTournamentKey.Value) &&
                        !string.IsNullOrWhiteSpace(entry.Name))
                    {
                        _existingFantasyEntryNames.Add(entry.Name);
                    }
                }

                Logger.LogInformation("[DuplicatePrevention] Loaded {Count} fantasy entry names for tournament.",
                    _existingFantasyEntryNames.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "[DuplicatePrevention] Failed to load existing fantasy entry names.");
            }
        }

        /// <summary>
        /// Loads all traditional entry names for the selected tournament into HashSet.
        /// Uses pre-loaded GroupToTournament keys to avoid redundant database queries.
        /// </summary>
        private async Task LoadExistingTraditionalEntryNamesAsync(HashSet<Guid> gttKeys)
        {
            if (_fakeUsersTournamentKey == null || _fakeUsersTournamentKey == Guid.Empty)
            {
                Logger.LogWarning("[DuplicatePrevention] Cannot load traditional entry names - no tournament selected.");
                return;
            }

            try
            {
                // Fetch and filter traditional entries using pre-loaded GroupToTournament keys
                var entryQuery = new TraditionalEntryListQueryPageObject()
                {
                    Skip = 0,
                    Take = int.MaxValue
                };
                var entryJsonData = JsonConvert.SerializeObject(entryQuery);
                var allEntries = await traditionalEntryListPortal.FetchAsync(entryJsonData, string.Empty);

                foreach (var entry in allEntries)
                {
                    if (entry.TGroupToTournamentKey.HasValue &&
                        gttKeys.Contains(entry.TGroupToTournamentKey.Value) &&
                        !string.IsNullOrWhiteSpace(entry.Name))
                    {
                        _existingTraditionalEntryNames.Add(entry.Name);
                    }
                }

                Logger.LogInformation("[DuplicatePrevention] Loaded {Count} traditional entry names for tournament.",
                    _existingTraditionalEntryNames.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "[DuplicatePrevention] Failed to load existing traditional entry names.");
            }
        }

        /// <summary>
        /// Resets all entry-related counters and tracking collections to their initial state.
        /// Clears fantasy and traditional entry statistics, entry reservation tracking, and used entry names.
        /// Called at the start of the fake user generation process to ensure clean state.
        /// </summary>
        /// <remarks>
        /// Resets the following:
        /// - Fantasy: total entries, groups, processed count, created/not created counts
        /// - Traditional: total entries, groups, processed count, created/not created counts
        /// - Entry reservations per user per game type (for tournament entry limit enforcement)
        /// - Used entry names for both fantasy and traditional (for uniqueness validation)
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
            _usedFantasyEntryNames.Clear();
            _usedTraditionalEntryNames.Clear();

            _totalNumberOfOfficialGroupEntries = 0;
            _numberOfOfficialGroupEntriesCreated = 0;
            _numberOfOfficialGroupEntriesNotCreated = 0;
            _usedRandomPickEntryNames.Clear();
        }
    }


    class GroupTournamentWithUsers
    {
        public Guid GroupKey { get; set; }
        public Guid GroupToTournamentKey { get; set; }
        public int GroupSize { get; set; }
        public int MaxNumberOfEntriesPerUser { get; set; }
        public bool IsPublic { get; set; }
        public bool IsFantasy { get; set; }
        public List<Guid> UserIds { get; set; } = [];
    }
}






