using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Countries;
using Ignyte.MOTB.DataAccess.Countries.Query;

namespace Ignyte.MOTB.BusinessLayer.Countries
{
    [Serializable]
    public class CountryList() : BusinessListBase<CountryList, Country>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] ICountryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] ICountryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Country>();
                List<CountryDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(CountryListQueryPageObjectCriteria criteria, [Inject] ICountryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Country>();
                if (criteria.CountryListQueryPageObject == null) return;
                var countryListWithTotalCountModel = dal.FetchPaged(criteria.CountryListQueryPageObject);

                foreach (var item in countryListWithTotalCountModel.CountryList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] ICountryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Country>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<CountryListQueryPageObject>(jsonData);
                if (myData == null) return;
                var countryListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in countryListWithTotalCountModel.CountryList)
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
