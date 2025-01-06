using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using Csla;
using Csla.Rules;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams.Query;

namespace Ignyte.MOTB.BusinessLayer.TournamentToTeams
{
    [Serializable]
    public class TournamentToTeamList() : BusinessListBase<TournamentToTeamList, TournamentToTeam>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] ITournamentToTeamDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] ITournamentToTeamDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TournamentToTeam>();
                List<TournamentToTeamDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(TournamentToTeamListQueryPageObjectCriteria criteria, [Inject] ITournamentToTeamDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TournamentToTeam>();
                if (criteria.TournamentToTeamListQueryPageObject == null) return;
                var tournamentToTeamListWithTotalCountModel = dal.FetchPaged(criteria.TournamentToTeamListQueryPageObject);

                foreach (var item in tournamentToTeamListWithTotalCountModel.TournamentToTeamList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] ITournamentToTeamDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TournamentToTeam>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<TournamentToTeamListQueryPageObject>(jsonData);
                if (myData == null) return;
                var tournamentToTeamListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in tournamentToTeamListWithTotalCountModel.TournamentToTeamList)
                    Add(portal.FetchChild(item));
            }
        }

        [FetchChild]
        private void Child_Fetch( [Inject] ITournamentToTeamDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TournamentToTeam>();
                // Deserialize the JSON data
                var tournamentToTeamListWithTotalCountModel = dal.Fetch();

                foreach (var item in tournamentToTeamListWithTotalCountModel)
                    Add(portal.FetchChild(item));
            }
        }

        [FetchChild]
        private void Child_Fetch(Guid tournamentKey, [Inject] ITournamentToTeamDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TournamentToTeam>();
                // Deserialize the JSON data
                var tournamentToTeamListWithTotalCountModel = dal.FetchByTournamentKey(tournamentKey);

                foreach (var item in tournamentToTeamListWithTotalCountModel)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] ITournamentToTeamDal dal, [Inject] IChildDataPortal<TournamentToTeam> portal)
        {
            var data = dal.FetchByTournamentKey(key);
            foreach (var item in data)
                Add(portal.FetchChild(item));
        }

        [Fetch]
        //private void Fetch(Guid userId, [Inject] IGroupDal dal, [Inject] IChildDataPortal<Group> portal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<GroupDTO> list = dal.FetchByUserId(userId);
        //        foreach (var item in list)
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
}

