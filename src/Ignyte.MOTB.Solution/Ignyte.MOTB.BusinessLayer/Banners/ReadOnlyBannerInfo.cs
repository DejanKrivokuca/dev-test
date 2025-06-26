using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Banners
{
    [Serializable]
    public partial class ReadOnlyBannerInfo : ReadOnlyBase<ReadOnlyBannerInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> TitleProperty = RegisterProperty<string>(c => c.Title);

        [Required]
        public string Title
        {
            get => GetProperty(TitleProperty);
            private set => LoadProperty(TitleProperty, value);
        }


        public static readonly PropertyInfo<string?> DescriptionProperty = RegisterProperty<string?>(c => c.Description);

        public string? Description
        {
            get => GetProperty(DescriptionProperty);
            private set => LoadProperty(DescriptionProperty, value);
        }

        public static readonly PropertyInfo<string?> ImageUrlProperty = RegisterProperty<string?>(c => c.ImageUrl);

        public string? ImageUrl
        {
            get => GetProperty(ImageUrlProperty);
            private set => LoadProperty(ImageUrlProperty, value);
        }

        public static readonly PropertyInfo<string?> ButtonTextProperty = RegisterProperty<string?>(c => c.ButtonText);

        public string? ButtonText
        {
            get => GetProperty(ButtonTextProperty);
            private set => LoadProperty(ButtonTextProperty, value);
        }

        public static readonly PropertyInfo<string?> ButtonUrlProperty = RegisterProperty<string?>(c => c.ButtonUrl);

        public string? ButtonUrl
        {
            get => GetProperty(ButtonUrlProperty);
            private set => LoadProperty(ButtonUrlProperty, value);
        }

        public static readonly PropertyInfo<bool> IsActiveProperty = RegisterProperty<bool>(c => c.IsActive);

        public bool IsActive
        {
            get => GetProperty(IsActiveProperty);
            private set => LoadProperty(IsActiveProperty, value);
        }

        public static readonly PropertyInfo<int> ViewOrderIndexProperty = RegisterProperty<int>(c => c.ViewOrderIndex);

        public int ViewOrderIndex
        {
            get => GetProperty(ViewOrderIndexProperty);
            private set => LoadProperty(ViewOrderIndexProperty, value);
        }

        public static readonly PropertyInfo<string?> CSSClassProperty = RegisterProperty<string?>(c => c.CSSClass);

        public string? CSSClass
        {
            get => GetProperty(CSSClassProperty);
            private set => LoadProperty(CSSClassProperty, value);
        }
    }
}

