using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public class DebounceFilterDecimal
    {
        public decimal Filter { get; set; } = 0;
        public Timer? Timer { get; set; }
    }
}
