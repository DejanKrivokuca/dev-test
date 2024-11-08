using System.Diagnostics;
using System.Runtime.Serialization;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Brackets;
using Ignyte.MOTB.DataAccess.Brackets.Query;

namespace Ignyte.MOTB.BusinessLayer.Brackets
{
    [Serializable]
    public partial class ReadOnlyBracketListTotalCount() : BusinessBase<ReadOnlyBracketListTotalCount>
    {

        public static readonly PropertyInfo<int> TotalCountProperty = RegisterProperty<int>(c => c.TotalCount);

        [DataMember]
        public int TotalCount
        {
            get => GetProperty(TotalCountProperty);
            set => SetProperty(TotalCountProperty, value);
        }
        // Example of an additional property
    }
}

