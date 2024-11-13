using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Countries
{
    [Serializable]
    public partial class ReadOnlyCountryInfo : ReadOnlyBase<ReadOnlyCountryInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);

        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            private set => LoadProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<string> CodeProperty = RegisterProperty<string>(c => c.Code);

        [Required]
        public string Code
        {
            get => GetProperty(CodeProperty);
            private set => LoadProperty(CodeProperty, value);
        }

        public static readonly PropertyInfo<string?> PhoneCodeProperty = RegisterProperty<string?>(c => c.PhoneCode);

        public string? PhoneCode
        {
            get => GetProperty(PhoneCodeProperty);
            private set => LoadProperty(PhoneCodeProperty, value);
        }
    }
}
