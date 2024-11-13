using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Countries
{
    [Serializable]
    public partial class ReadOnlyCountryListTotalCount() : ReadOnlyBase<ReadOnlyCountryListTotalCount>
    {

        public static readonly PropertyInfo<int> TotalCountProperty = RegisterProperty<int>(c => c.TotalCount);

        [DataMember]
        public int TotalCount
        {
            get => GetProperty(TotalCountProperty);
            private set => LoadProperty(TotalCountProperty, value);
        }
    }
}
