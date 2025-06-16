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
        string selected = "";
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

        public void PickForMe()
        {
            wheel.Spin(5);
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

    };

}
