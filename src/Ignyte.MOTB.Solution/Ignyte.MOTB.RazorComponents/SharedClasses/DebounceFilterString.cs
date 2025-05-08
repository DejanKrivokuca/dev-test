using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public class DebounceFilterString
    {
        public string Filter { get; set; } = string.Empty;
        public Timer? Timer { get; set; }
    }
}
