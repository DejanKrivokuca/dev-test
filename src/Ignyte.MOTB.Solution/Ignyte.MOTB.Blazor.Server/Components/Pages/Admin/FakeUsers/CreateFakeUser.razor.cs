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
                if (_fakeUsersTournamentKey.Equals(Guid.Empty) is false)
                {
                    _masterBracketKey = _listTournaments.FirstOrDefault(t => t.Key == _fakeUsersTournamentKey)?.MasterTBracketKey;
                }
                Console.WriteLine($"Izabrani turnir: {_fakeUsersTournamentKey}");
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
        
        private List<GameType> _listGameTypes = [];
        private readonly List<Guid> _fakeUserList = [];
        private List<Tournament> _listTournaments = [];
        private readonly List<TournamentToTeam> _selectedTeams = [];
        private List<Game> _tournamentGames = [];

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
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

            _listTournaments = (await tournamentListPortal.FetchAsync()).ToList();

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
        /// 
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
        /// 
        /// </summary>
        /// <param name="timeSpentInMilliseconds"></param>
        /// <returns></returns>
        private string CreateTimeSpentFormated(double timeSpentInMilliseconds)
        {
            TimeSpan timeSpent = TimeSpan.FromMilliseconds(timeSpentInMilliseconds);
            return $"{timeSpent.Hours:00}:{timeSpent.Minutes:00}:{timeSpent.Seconds:00}.{timeSpent.Milliseconds:000}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task CreateFakeUsers()
        {
            _createProcessIsActive = true;

            try
            {
                if (_numberOfFakeUsersToAdd <= 0 )
                {
                    TNS.ShowErrorForServer("Please enter a number of fake users to create.");
                    return;
                }

                if ( _masterBracketKey == null || 
                     _masterBracketKey.Equals(Guid.Empty) ||
                     _fakeUsersTournamentKey == null ||
                     _fakeUsersTournamentKey.Equals(Guid.Empty))
                {
                    TNS.ShowErrorForServer("Please select tournament");
                    return;
                }

                _fakeUserList.Clear();
                ResetTimeSpent();
                ResetGroupCounters();
                ResetEntryCounters();

                TournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(_fakeUsersTournamentKey)).ToList();
                var tournamentToFantasyGameType = await officialTournamentToGameTypePortal.FetchAsync(_fantasyGameTypeKey, _fakeUsersTournamentKey);
                TournamentToFantasyGameTypeKey = tournamentToFantasyGameType.Key;

                var tournamentToTraditionalGameType = await officialTournamentToGameTypePortal.FetchAsync(_traditionalGameTypeKey, _fakeUsersTournamentKey);
                TournamentToTraditionalGameTypeKey = tournamentToTraditionalGameType.Key;

                _fantasyTournamentSalaryCap = (await officialTournamentToGameTypePortal.FetchAsync(TournamentToFantasyGameTypeKey)).FantasySalaryCup ?? -1;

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
                TNS.ShowErrorForServer($"Error creating fake users {ex.Message}");
                throw;
            }
            finally
            {
                _createProcessIsActive = false;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        private void ResetTimeSpent()
        {
            TimeSpentToCreateUsers = TimeSpan.Zero;
            TimeSpentToCreateGroups = TimeSpan.Zero;
            TimeSpentToCreateFantasyEntries = TimeSpan.Zero;
            TimeSpentToCreateTraditionalEntries = TimeSpan.Zero;
        }

        /// <summary>
        /// 
        /// </summary>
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
        /// 
        /// </summary>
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
        }
    }


    /// <summary>
    /// 
    /// </summary>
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
