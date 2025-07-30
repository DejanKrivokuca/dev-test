using Ignyte.MOTB.RazorComponents.SharedClasses;
using Telerik.SvgIcons;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Sections
{
    public partial class TournamentChallenge : CustomComponentBase
    {
        private List<BracketModel> Brackets = new List<BracketModel>();
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            Brackets.AddRange(
            new List<BracketModel>
            {
                new BracketModel
                {
                    Id = 1,
                    Alignment = "left",
                    ImageUrl = $"/assets/{EnvironmentPath}images/bracket-image1.jpg",
                    ImageBigUrl = $"/assets/{EnvironmentPath}images/bracket-image1-big.jpg",
                    Title = "Traditional Bracket",
                    SubTitle = "Predict the Glory, Claim the Prize!",
                    Description = "Dive into the heart of the tournament action by entering our Traditional Bracket game. Select your picks for every game, predict the final outcome, and compete for a chance to win the impressive $1000 prize pool provided by Master of the Bracket. It's time to showcase your sports intuition and claim the title of Bracket Master!",
                    Delay = ".4s"
                },
                new BracketModel
                {
                    Id = 2,
                    Alignment = "right",
                    ImageUrl = $"/assets/{EnvironmentPath}images/bracket-image2.jpg",
                    ImageBigUrl = $"/assets/{EnvironmentPath}images/bracket-image2-big.jpg",
                    Title = "Fantasy Bracket",
                    SubTitle = "Draft, Strategize, Triumph!",
                    Description = "Unleash your inner tournament manager with our Fantasy Bracket game. Build your dream squad by strategically drafting teams based on their prices and expected performance. Accumulate points as your drafted teams conquer the tournament, and secure your spot at the top of the leaderboard. With a $1000 prize pool on the line, every win could lead you to fantasy bracket glory!",
                    Delay = ".6s"
                },
                new BracketModel
                {
                    Id = 3,
                    Alignment = "left",
                    ImageUrl = $"/assets/{EnvironmentPath}images/bracket-image3.jpg",
                    ImageBigUrl = $"/assets/{EnvironmentPath}images/bracket-image3-big.jpg",
                    Title = "Random Pick Bracket",
                    SubTitle = "Leave it to Fate, Reap the Rewards!",
                    Description = "Embrace the unpredictability of sports with our Random Pick Bracket. Invest $2 towards the prize pool, and let fate decide your team. You could end up with a dark horse or a tournament favorite! Compete against others who trust the luck of the draw, and if your randomly assigned team emerges victorious, you'll share the prize pool with fellow risk-takers. It's a thrilling gamble where anyone can become the Master of the Bracket!",
                    Delay = ".8s"
                }
            });
        }

        private string GetImageId(BracketModel model)
        {
            return $"tournamentChallengeImage{model.Id}";
        }
    };

    public class BracketModel
    {
        public required int Id { get; set; }
        public required string Alignment { get; set; } // "left" or "right"
        public required string ImageUrl { get; set; }
        public required string ImageBigUrl { get; set; }
        public required string Title { get; set; }
        public required string SubTitle { get; set; }
        public required string Description { get; set; }
        public required string Delay { get; set; }
    }
}
