using Csla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    [Serializable]
    public partial class ReadOnlyGroupListTotalCount() : ReadOnlyBase<ReadOnlyGroupListTotalCount>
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
