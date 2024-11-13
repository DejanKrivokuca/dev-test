using Csla;
using Ignyte.MOTB.DataAccess.Countries;

namespace Ignyte.MOTB.BusinessLayer.Countries;

public partial class ReadOnlyCountryInfo
{
    [FetchChild]
    private void Fetch(CountryDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        Code = data.Code;
        PhoneCode = data.PhoneCode;
    }
}