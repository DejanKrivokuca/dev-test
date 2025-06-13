using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketMobile
    {
        [Parameter] public BracketMode Mode { get; set; } = BracketMode.View;
    }
}
