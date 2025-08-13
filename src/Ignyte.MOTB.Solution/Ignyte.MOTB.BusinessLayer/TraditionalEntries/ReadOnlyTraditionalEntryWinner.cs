using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.TraditionalEntries
{
    [Serializable]
    public partial class ReadOnlyTraditionalEntryWinner() : ReadOnlyBase<ReadOnlyTraditionalEntryWinner>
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

