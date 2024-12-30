using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.DataAccess.Entries.TraditionalEntry
{
    public interface ITraditionalEntryDal
    {
        Task<List<TraditionalEntryDTO>> FetchAsync();
        List<TraditionalEntryDTO> Fetch();
        Task<TraditionalEntryDTO> InsertAsync(TraditionalEntryDTO entry);
        Task<TraditionalEntryDTO> UpdateAsync(TraditionalEntryDTO entry);
        Task<bool> DeleteAsync(Guid key);

        TraditionalEntryDTO Fetch(Guid key);

    }
}
