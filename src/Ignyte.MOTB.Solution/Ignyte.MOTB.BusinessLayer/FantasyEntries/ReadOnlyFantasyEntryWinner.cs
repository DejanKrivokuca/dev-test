using Csla;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.FantasyEntries
{
    [Serializable]
    public partial class ReadOnlyFantasyEntryWinner() : ReadOnlyBase<ReadOnlyFantasyEntryWinner>
    {

        public static readonly PropertyInfo<Guid?> WinnerTeamKeyProperty = RegisterProperty<Guid?>(c => c.WinnerTeamKey);
        public Guid? WinnerTeamKey
        {
            get => GetProperty(WinnerTeamKeyProperty);
            private set => LoadProperty(WinnerTeamKeyProperty, value);
        }


        public static readonly PropertyInfo<string> WinnerTeamNameProperty = RegisterProperty<string>(c => c.WinnerTeamName);

        [Required]
        public string WinnerTeamName
        {
            get => GetProperty(WinnerTeamNameProperty);
            private set => LoadProperty(WinnerTeamNameProperty, value);
        }
    }
}

