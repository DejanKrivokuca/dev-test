using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Csla;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.Games.Models;

namespace Ignyte.MOTB.BusinessLayer.Game
{
    [Serializable]
    public class GameTypeList() : BusinessListBase<GameTypeList, GameType>
    {

        // Example of an additional property
        public int TotalCount { get; set; }

        [Fetch]
        private void Fetch([Inject] IGameTypeDal dal, [Inject] IChildDataPortal<GameType> portal)
        {
            Fetch(name: null, dal, portal);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IGameTypeDal dal, [Inject] IChildDataPortal<GameType> portal)
        {
            using (LoadListMode)
            {
                List<GameTypeDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        //[Fetch]
        //private void Fetch(GameTypeListQueryPageObjectCriteria criteria, [Inject] IGameTypeDal dal, [Inject] IChildDataPortal<GameType> portal)
        //{
        //    AddRange(new List<GameType>());

        //    using (LoadListMode)
        //    {
        //        if (criteria.GameTypeListQueryPageObject == null) return;
        //        var GameTypeListWithTotalCountModel = dal.FetchPaged(criteria.GameTypeListQueryPageObject);
        //        TotalCount = GameTypeListWithTotalCountModel.TotalCount;

        //        foreach (var item in GameTypeListWithTotalCountModel.GameTypeList)
        //            Add(portal.FetchChild(item));
        //    }
        //}

        //[Fetch]
        //private void Fetch(string jsonData, string emptyElement, [Inject] IGameTypeDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        //{

        //    using (LoadListMode)
        //    {
        //        var portal = childPortalFactory.GetPortal<GameType>();
        //        // Deserialize the JSON data
        //        var myData = JsonSerializer.Deserialize<GameTypeListQueryPageObject>(jsonData);
        //        if (myData == null) return;
        //        var GameTypeListWithTotalCountModel = dal.FetchPaged(myData);

        //        foreach (var item in GameTypeListWithTotalCountModel.GameTypeList)
        //            Add(portal.FetchChild(item));
        //    }
        //}

        [Update]
        private void Update()
        {
            using (LoadListMode)
            {
                Child_Update();
            }
        }

    }

    //[Serializable]
    //public class GameTypeListQueryPageObjectCriteria : CriteriaBase<GameTypeListQueryPageObjectCriteria>
    //{
    //    public GameTypeListQueryPageObject? GameTypeListQueryPageObject { get; private set; }

    //    // Parameterless constructor for serialization
    //    public GameTypeListQueryPageObjectCriteria()
    //    { }

    //    public GameTypeListQueryPageObjectCriteria(GameTypeListQueryPageObject GameTypeListQueryPageObject)
    //    {
    //        GameTypeListQueryPageObject = GameTypeListQueryPageObject ?? throw new ArgumentNullException(nameof(GameTypeListQueryPageObject)); ;
    //    }
    //}
}
