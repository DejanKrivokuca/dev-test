using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Brackets;
using Ignyte.MOTB.DataAccess.Brackets.Query;

namespace Ignyte.MOTB.BusinessLayer.Brackets
{
    [Serializable]
    public class BracketList() : BusinessListBase<BracketList, BracketEdit>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IBracketDal dal,  [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal,  childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IBracketDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<BracketEdit>();
                List<BracketDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(BracketListQueryPageObjectCriteria criteria, [Inject] IBracketDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<BracketEdit>();
                if (criteria.BracketListQueryPageObject == null) return;
                var bracketListWithTotalCountModel = dal.FetchPaged(criteria.BracketListQueryPageObject);

                foreach (var item in bracketListWithTotalCountModel.BracketList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement,  [Inject] IBracketDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<BracketEdit>();
                // Deserialize the JSON data
                Debug.WriteLine(jsonData);
                var myData = JsonSerializer.Deserialize<BracketListQueryPageObject>(jsonData);
                if (myData == null) return;
                var bracketListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in bracketListWithTotalCountModel.BracketList)
                    Add(portal.FetchChild(item));
            }
        }

        [Update]
        private void Update()
        {
            using (LoadListMode)
            {
                Child_Update();
            }
        }
    }
}

