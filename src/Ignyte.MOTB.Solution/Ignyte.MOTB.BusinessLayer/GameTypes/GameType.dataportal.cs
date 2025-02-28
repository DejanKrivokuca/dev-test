using Csla;
using Ignyte.MOTB.DataAccess.Games;

namespace Ignyte.MOTB.BusinessLayer.GameTypes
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


