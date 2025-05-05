using Microsoft.AspNetCore.Components;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public static class Extensions
    {
        public static MarkupString AsMarkup(this string s) => (MarkupString)s;
    }
}
