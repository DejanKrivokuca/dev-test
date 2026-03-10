using Ignyte.Blazor.RandomPickers;
using Ignyte.Blazor.RandomPickers.Models;
using Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.Teams.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using Telerik.Windows.Documents.Fixed.Model.Annotations;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections
{
    public partial class RandomPickSpinner : ComponentBase
    {
        [Parameter]
        public List<TournamentToTeam> TournamentToTeams { get; set; } = new List<TournamentToTeam>();

        [Parameter]
        public int MaxSpinCount { get; set; } = 1;

        public TournamentToTeam? SelectedTeam { get; set; }

        private int _currentSpinCount = 0;
        public bool CanSpin => _currentSpinCount < MaxSpinCount;
        public bool IsSpinInProgress = false;
        public int RemainingSpins => MaxSpinCount - _currentSpinCount;

        private string _renderMode = "unknown";
        public bool IsInteractive { get; set; }

        RandomWheel wheel = new();
        RandomTape tape = new();

        string selected = "";

        string tapeSelected = "";
        string tapePick = "";
        readonly int TAPE_SPINNG = 1;
        readonly int WHEEL_SPINNG = 5;
        string tapeRandomSelectedTeam = string.Empty;

        List<string> colors = new List<string> { "#EF2300", "#F7C200", "#2AE707", "#0059DE", "#A52BBD", "#EF2300", "#F7C200", "#2AE707", "#0059DE", "#0059DE" };

        List<Slot> slots = new List<Slot>();



        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
            }
        }

        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();
            slots.Clear();

            if (TournamentToTeams.Count() > 0)
            {
                for (int i = 0; i < TournamentToTeams.Count(); i++)
                {
                    var team = TournamentToTeams[i];
                    slots.Add(new Slot
                    {
                        Name = team.TeamName,
                        Color = colors[i % colors.Count] // Cycle through colors
                    });
                }


            }
        }

        [Parameter]
        public EventCallback OnTeamASelected { get; set; }

        #region Wheel

        public bool UseWheelSpinner()
        {
            return slots.Count <= 32;
        }

        public async Task PickForMeAsync()
        {
            if (!CanSpin) return;

            if (UseWheelSpinner())
            {
                wheel.Spin(WHEEL_SPINNG);
            }
            else
            {
                await TapeSpinAsync();
            }
        }


        async Task OnSpinCompleted(string val)
        {
            selected = val;
            await HandleSpinCompletedAsync(val);
        }

        void OnSpinStopped()
        {
            selected = "Spin Stopped";
        }

        void OnSpinStarted()
        {
            selected = "Spinning...";
        }

        void OnSpinStarting()
        {
            selected = "Spin Starting...";
            if (!CanSpin)
            {
                wheel.Cancel();
                var message = "No spins remaining";
                ShowInfo(message);
                return;
            }
        }
        #endregion

        #region Tape events

        async Task TapeSpinAsync()
        {
            if (!CanSpin) return;
            IsSpinInProgress = true;
            StateHasChanged();

            Random random = new Random();
            int index = random.Next(slots.Count);
            string randomValue = slots[index].Name ?? string.Empty;
            tapeRandomSelectedTeam = randomValue;

            var dict = new Dictionary<string, object?>
            {
                [nameof(tape.Pick)] = tapeRandomSelectedTeam,
            };
            ParameterView parameters = ParameterView.FromDictionary(dict);
            await tape.SetParametersAsync(parameters);

            await tape.Spin(TAPE_SPINNG);
        }

        // Note: The Tape component does not have a Stop method in the provided code, but if it did, you could implement it like this:
        //async Task TapeStopAsync()
        //{
        //    await tape.Stop();
        //    tapeSelected = tapeRandomSelectedTeam;
        //    SelectedTeam = TournamentToTeams.FirstOrDefault(tt => tt.TeamName == tapeSelected);
        //    await OnTeamASelected.InvokeAsync();
        //}

        async Task TapeOnSpinCompleted(string val)
        {
            tapeSelected = val;
            await HandleSpinCompletedAsync(val);
            IsSpinInProgress = false;
            StateHasChanged();
        }

        void TapeOnSpinStopped()
        {
            tapeSelected = "Spin Stopped";
        }

        void TapeOnSpinStarted()
        {
            tapeSelected = "Spinning...";
        }

        async Task TapeOnSpinStarting()
        {
            tapeSelected = "Spin Starting...";
            if (!CanSpin)
            {
                await tape.Stop();
                var message = "No spins remaining";
                ShowInfo(message);
                return;
            }
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                if (tape != null)
                    await tape.DisposeAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error disposing tape component.");
            }

        }

        #endregion

        private async Task HandleSpinCompletedAsync(string val)
        {
            if (CanSpin)
            {
                _currentSpinCount++;
                ShowInfo($"Congratulations! You picked {val}.");
                SelectedTeam = TournamentToTeams.FirstOrDefault(tt => tt.TeamName == val);
                await OnTeamASelected.InvokeAsync();
            }
            else
            {
                TNS.ShowWarning($"You already used all spins. Previous pick is selected {SelectedTeam?.TeamName}.");
            }
        }

        private void ShowInfo(string info)
        {
            Logger.LogInformation(info);
            TNS.ShowInfo(info);
        }

        public void SpinNotAllowed()
        {
            _currentSpinCount = MaxSpinCount;
        }


    };

}
