using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.RazorComponents
{
    public partial class ScoringTable : ComponentBase
    {
        private IEnumerable<ScoringRound> _scoringTable = new List<ScoringRound>();

        [Parameter] public BracketSize? SelectedBracketSize { get; set; }

        private string _renderMode = "unknown";


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Task OnParametersSetAsync()
        {
            if (SelectedBracketSize != null)
            {
                _scoringTable = GetScoringTable(SelectedBracketSize.Size);
            }
            else
            {
                _scoringTable = new List<ScoringRound>();
            }
            return base.OnParametersSetAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerable<ScoringRound> GetScoringTable(int bracketSize)
        {
            int totalRounds = (int)Math.Ceiling(Math.Log2(bracketSize));
            int points = 1;
            var rounds = new List<ScoringRound>();

            for (int i = 1; i <= totalRounds; i++)
            {
                rounds.Add(new ScoringRound { RoundName = $"Round {i}", Points = points });
                points *= 2; // Doubling points each round
            }

            return rounds;
        }

        /// <summary>
        /// 
        /// </summary>
        public class ScoringRound
        {
            public string RoundName { get; set; } = "";
            public int Points { get; set; }
        }
    }
}
