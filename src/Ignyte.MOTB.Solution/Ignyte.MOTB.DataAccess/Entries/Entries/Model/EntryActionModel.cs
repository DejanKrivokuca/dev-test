using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.DataAccess.Entries.Model
{
    public class EntryActionModel
    {
        public bool IsAllowed { get; set; }
        public int MaxEntries { get; set; }
        public int CreatedEntries { get; set; }
        public int TotalCreatedEntries { get; set; }

    }
}
