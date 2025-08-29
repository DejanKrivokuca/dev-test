using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Components
{
    public partial class PricingOptionsComponent : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }
        [Parameter] public PricingOptionsEnum? PricingOptionMode { get; set; }

        [Parameter] public EventCallback<string> PricingChanged { get; set; }
        [Parameter] public EventCallback<bool> ValidSelectionChanged { get; set; }
        [Parameter] public bool IsFreeOption { get; set; } = false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pricingModel"></param>
        /// <returns></returns>
        private async Task OnPricingChanged(string pricingModel)
        {
            await PricingChanged.InvokeAsync(pricingModel);
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="validSelectionState"></param>
        private async Task OnValidSelectionChanged(bool validSelectionState)
        {

            await ValidSelectionChanged.InvokeAsync(validSelectionState);
        }

    }
}
