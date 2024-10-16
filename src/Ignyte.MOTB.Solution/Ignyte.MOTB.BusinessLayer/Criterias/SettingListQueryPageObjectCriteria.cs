using Csla;
using Ignyte.MOTB.DataAccess.Settings.Query;

namespace Ignyte.MOTB.BusinessLayer.Criterias;

[Serializable]
public class SettingListQueryPageObjectCriteria : CriteriaBase<SettingListQueryPageObjectCriteria>
{
    public SettingListQueryPageObject? SettingListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public SettingListQueryPageObjectCriteria()
    { }

    public SettingListQueryPageObjectCriteria(SettingListQueryPageObject settingListQueryPageObject)
    {
        SettingListQueryPageObject = settingListQueryPageObject ?? throw new ArgumentNullException(nameof(settingListQueryPageObject)); ;
    }
}