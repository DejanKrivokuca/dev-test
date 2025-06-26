using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Banners
{
    [Serializable]
    public partial class Banner : BusinessBase<Banner>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> TitleProperty = RegisterProperty<string>(c => c.Title);

        [Required]
        public string Title
        {
            get => GetProperty(TitleProperty);
            set => SetProperty(TitleProperty, value);
        }

        public static readonly PropertyInfo<int> TitleLengthProperty = RegisterProperty<int>(nameof(TitleLength));
        public int TitleLength
        {
            get => GetProperty(TitleLengthProperty);
            set => SetProperty(TitleLengthProperty, value);
        }


        public static readonly PropertyInfo<string?> DescriptionProperty = RegisterProperty<string?>(c => c.Description);

        public string? Description
        {
            get => GetProperty(DescriptionProperty);
            set => SetProperty(DescriptionProperty, value);
        }

        public static readonly PropertyInfo<string?> ImageUrlProperty = RegisterProperty<string?>(c => c.ImageUrl);

        public string? ImageUrl
        {
            get => GetProperty(ImageUrlProperty);
            set => SetProperty(ImageUrlProperty, value);
        }

        public static readonly PropertyInfo<string?> ButtonTextProperty = RegisterProperty<string?>(c => c.ButtonText);

        public string? ButtonText
        {
            get => GetProperty(ButtonTextProperty);
            set => SetProperty(ButtonTextProperty, value);
        }

        public static readonly PropertyInfo<string?> ButtonUrlProperty = RegisterProperty<string?>(c => c.ButtonUrl);

        public string? ButtonUrl
        {
            get => GetProperty(ButtonUrlProperty);
            set => SetProperty(ButtonUrlProperty, value);
        }

        public static readonly PropertyInfo<bool> IsActiveProperty = RegisterProperty<bool>(c => c.IsActive);

        public bool IsActive
        {
            get => GetProperty(IsActiveProperty);
            set => SetProperty(IsActiveProperty, value);
        }

        public static readonly PropertyInfo<int> ViewOrderIndexProperty = RegisterProperty<int>(c => c.ViewOrderIndex);

        public int ViewOrderIndex
        {
            get => GetProperty(ViewOrderIndexProperty);
            set => SetProperty(ViewOrderIndexProperty, value);
        }

        public static readonly PropertyInfo<string> CreatedByProperty = RegisterProperty<string>(c => c.CreatedBy, friendlyName: "Created by");
        [StringLength(50, ErrorMessage = "CreatedBy must not exceed 50 characters.")]
        public string CreatedBy
        {
            get => GetProperty(CreatedByProperty);
            set => SetProperty(CreatedByProperty, value);
        }

        public static readonly PropertyInfo<string?> LastUpdatedByProperty =
            RegisterProperty<string?>(c => c.LastUpdatedBy, friendlyName: "Last updated by");
        [StringLength(50, ErrorMessage = "LastUpdatedBy must not exceed 50 characters.")]
        public string? LastUpdatedBy
        {
            get => GetProperty(LastUpdatedByProperty);
            set => SetProperty(LastUpdatedByProperty, value);
        }

        public static readonly PropertyInfo<string?> CSSClassProperty = RegisterProperty<string?>(c => c.CSSClass);
        public string? CSSClass
        {
            get => GetProperty(CSSClassProperty);
            private set => LoadProperty(CSSClassProperty, value);
        }


        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}

