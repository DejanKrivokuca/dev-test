using Ignyte.MOTB.Blazor.Client.Services;
using Microsoft.JSInterop;
using Stripe;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Sections
{

    public partial class BannerMarquee
    {
        public int MessageCount { get; set; } = 3;
        // private IJSObjectReference? module;
        public int Height { get; set; }
        public int Width { get; set; }

        public BannerMarquee() { }

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();
        }

        #region Respond to window dimensions changes

        //protected override async Task OnAfterRenderAsync(bool firstRender)
        //{
        //    await base.OnAfterRenderAsync(firstRender);
        //    if (firstRender)
        //    {
        //        await GetDimensions();
        //        MessageCount = (int)Math.Round((double)Width / 500); // Explicitly cast Width to double
        //        if (MessageCount < 1)
        //        {
        //            MessageCount = 1; // Ensure at least one message is displayed
        //        }
        //        else if (MessageCount > 10)
        //        {
        //            MessageCount = 10; // Limit to a maximum of 3 messages
        //        }
        //        StateHasChanged();
        //    }
        //}


        //async Task GetDimensions()
        //{
        //    module = await JS.InvokeAsync<IJSObjectReference>("import", "./Pages/Public/Sections/BannerMarquee.razor.js");
        //    var dimensions = await module.InvokeAsync<WindowDimensions>("getWindowDimensions");
        //    Height = dimensions.Height;
        //    Width = dimensions.Width;
        //}

        #endregion

    }

    //public class WindowDimensions
    //{
    //    public int Width { get; set; }
    //    public int Height { get; set; }
    //}
}
