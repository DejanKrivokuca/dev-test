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
    public class BracketListTotalCount() : BusinessBase<BracketListTotalCount>
    {

        public static readonly PropertyInfo<int> TotalCountProperty = RegisterProperty<int>(c => c.TotalCount);

        [DataMember]
        public int TotalCount
        {
            get => GetProperty(TotalCountProperty);
            set => SetProperty(TotalCountProperty, value);
        }
        // Example of an additional property


        [Fetch]
        private void Fetch(BracketListQueryPageObjectCriteria criteria, [Inject] IBracketDal dal)
        {
            using (BypassPropertyChecks)
            {
                if (criteria.BracketListQueryPageObject == null) return;
                TotalCount = dal.FetchPagedTotalCount(criteria.BracketListQueryPageObject);
            }
        }

        [Fetch]
        private void Fetch(string jsonData, [Inject] IBracketDal dal)
        {
            using (BypassPropertyChecks)
            {
                // Deserialize the JSON data
                Debug.WriteLine(jsonData);
                var myData = JsonSerializer.Deserialize<BracketListQueryPageObject>(jsonData);
                if (myData == null) return;
                TotalCount = dal.FetchPagedTotalCount(myData);
            }
            BusinessRules.CheckRules();

            Debug.WriteLine($"Total number of elements: {this.TotalCount}");
        }



    }
}

