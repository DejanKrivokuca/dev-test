using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Groups
{
    public partial class JoinByShortName : CustomComponentBase
    {
        [Parameter]
        public string ShortName { get; set; } = string.Empty;

        private bool _notFound;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            try
            {
                var groupList = await groupListPortal.FetchAsync(ShortName);
                if (groupList.Count > 0)
                {
                    var group = groupList[0];
                    NavigationManagerInstance.NavigateTo($"/customer/groups?joinGroupId={group.Key}");
                    return;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "Failed to fetch group by ShortName '{ShortName}'", ShortName);
            }

            _notFound = true;
        }
    }
}
