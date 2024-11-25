using Csla;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Groups;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournament
{
    public partial class GroupToTournament
    {

        [Create]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [Insert]
        private async Task InsertGroupToTournament([Inject] IGroupToTournamentDal dal, [Inject] IGroupDal dalGroup)
        {
            using (BypassPropertyChecks)
            {
                if (IsPublic == false)
                {
                    var data = new GroupDTO()
                    {
                        Name = Name,
                        IsPublic = IsPublic,
                        ShortName = ShortName ?? string.Empty
                    };
                    var result = await dalGroup.InsertPrivateGroupAsync(data);
                    Key = result.Key;
                }
                else
                {
                    var data = new GroupToTournamentDTO()
                    {
                        TTournamentKey = TTournamentKey,
                        TGameTypeKey = TGameTypeKey,
                        Name = Name,
                        IsPublic = IsPublic,
                        ShortName = ShortName ?? string.Empty
                    };

                    var result = await dal.InsertAsync(data);
                    Key = result.Key;
                }
                
            }
        }
    }
}
