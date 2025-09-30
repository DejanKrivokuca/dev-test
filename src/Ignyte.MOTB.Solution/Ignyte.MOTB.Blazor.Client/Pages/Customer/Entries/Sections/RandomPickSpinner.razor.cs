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

        public TournamentToTeam? SelectedTeam { get; set; }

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
                // Optionally log the error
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

        public bool UseWheelSpinner()
        {
            return slots.Count <= 32;
        }

        public async Task PickForMeAsync()
        {
            if (UseWheelSpinner())
            {
                wheel.Spin(WHEEL_SPINNG);
            }
            else
            {
                await TapeSpinAsync();
            }
        }

        void OnSpinCompleted(string val)
        {
            selected = val;
            SelectedTeam = TournamentToTeams.First(tt => tt.TeamName == val);
            OnTeamASelected.InvokeAsync();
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
        }

        void Spin()
        {
            wheel.Spin(5);
        }
        void Cancel()
        {
            wheel.Cancel();
        }

        #region Tape events

        async Task TapeSpinAsync()
        {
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

        async Task TapeStopAsync()
        {
            await tape.Stop();
            tapeSelected = tapeRandomSelectedTeam;
            SelectedTeam = TournamentToTeams.FirstOrDefault(tt => tt.TeamName == tapeSelected);
            await OnTeamASelected.InvokeAsync();
        }

        async Task TapeOnSpinCompleted(string val)
        {
            tapeSelected = val;
            SelectedTeam = TournamentToTeams.First(tt => tt.TeamName == val);
            await OnTeamASelected.InvokeAsync();
        }

        void TapeOnSpinStopped()
        {
            tapeSelected = "Spin Stopped";
        }

        void TapeOnSpinStarted()
        {

            tapeSelected = "Spinning...";
        }

        void TapeOnSpinStarting()
        {
            tapeSelected = "Spin Starting...";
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

                Console.WriteLine(ex.ToString());
            }

        }

        #endregion

    };

}
