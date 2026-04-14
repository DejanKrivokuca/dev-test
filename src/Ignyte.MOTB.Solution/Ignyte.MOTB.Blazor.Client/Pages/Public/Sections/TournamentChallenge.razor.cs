using Ignyte.MOTB.Blazor.Client.Resources;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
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
                    //ImageUrl = $"/assets/{EnvironmentPath}images/bracket-image1.jpg",
                    //ImageBigUrl = $"/assets/{EnvironmentPath}images/bracket-image1-big.jpg",
                    ImageUrl = $"/assets/{EnvironmentPath}images/bracket-image-1-traditional-anim-small.gif",
                    ImageBigUrl = $"/assets/{EnvironmentPath}images/bracket-image-1-traditional-anim.gif",
                    Title = Localizer["Public_TraditionalBracket_Title"],
                    SubTitle = Localizer["Public_TraditionalBracket_Subtitle"],
                    Description = string.Format(Localizer["Public_TraditionalBracket_Description"], EnvironmentFullName),
                    Delay = ".4s",
                    VideoOneUrl = $"/assets/{EnvironmentPath}videos/BT-Traditional.webm",
                    VideoOneType = "video/webm",
                    VideoTwoUrl = $"/assets/{EnvironmentPath}videos/BT-Traditional.mp4",
                    VideoTwoType = "video/mp4"
                },
                new BracketModel
                {
                    Id = 2,
                    Alignment = "right",
                    //ImageUrl = $"/assets/{EnvironmentPath}images/bracket-image2.jpg",
                    //ImageBigUrl = $"/assets/{EnvironmentPath}images/bracket-image2-big.jpg",
                    ImageUrl = $"/assets/{EnvironmentPath}images/bracket-image-2-fantasy-anim-small.gif",
                    ImageBigUrl = $"/assets/{EnvironmentPath}images/bracket-image-2-fantasy-anim.gif",
                    Title = Localizer["Public_FantasyBracket_Title"],
                    SubTitle = Localizer["Public_FantasyBracket_Subtitle"],
                    Description = Localizer["Public_FantasyBracket_Description"],
                    Delay = ".6s",
                    VideoOneUrl = $"/assets/{EnvironmentPath}videos/BT-Fantasy.webm",
                    VideoOneType = "video/webm",
                    VideoTwoUrl = $"/assets/{EnvironmentPath}videos/BT-Fantasy.mp4",
                    VideoTwoType = "video/mp4"
                },
                new BracketModel
                {
                    Id = 3,
                    Alignment = "left",
                    //ImageUrl = $"/assets/{EnvironmentPath}images/bracket-image3.jpg",
                    //ImageBigUrl = $"/assets/{EnvironmentPath}images/bracket-image3-big.jpg",
                    ImageUrl = $"/assets/{EnvironmentPath}images/bracket-image-3-random-anim-small.gif",
                    ImageBigUrl = $"/assets/{EnvironmentPath}images/bracket-image-3-random-anim.gif",
                    Title = Localizer["Public_RandomPickBracket_Title"],
                    SubTitle = Localizer["Public_RandomPickBracket_Subtitle"],
                    Description = Localizer["Public_RandomPickBracket_Description"],
                    Delay = ".8s",
                    VideoOneUrl = $"/assets/{EnvironmentPath}videos/BT-Random-Pick.webm",
                    VideoOneType = "video/webm",
                    VideoTwoUrl = $"/assets/{EnvironmentPath}videos/BT-Random-Pick.mp4",
                    VideoTwoType = "video/mp4"
                }
            });
        }

        private string GetImageId(BracketModel model)
        {
            return $"tournamentChallengeImage{model.Id}";
        }

        private string GetVideoId(BracketModel model)
        {
            return $"tournamentChallengeVideo{model.Id}";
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
        public required string VideoOneUrl { get; set; }
        public required string VideoOneType { get; set; }
        public required string VideoTwoUrl { get; set; }
        public required string VideoTwoType { get; set; }
    }
}
