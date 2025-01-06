using Csla;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.Groups;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Ignyte.MOTB.BusinessLayer.Game
{
    public partial class GameType
    {
        [Create]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(GameTypeDTO data)
        {
            Key = data.Key;
            Name = data.Name;
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IGameTypeDal dal)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
                Csla.Data.DataMapper.Map(data, this);
            BusinessRules.CheckRules();
        }
    }
}


