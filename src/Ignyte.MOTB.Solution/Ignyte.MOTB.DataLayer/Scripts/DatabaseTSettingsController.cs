using Microsoft.Extensions.Logging;
using Ignyte.MOTB.DataAccess.SharedConstants;

namespace Ignyte.MOTB.DataLayer.Scripts;

public class DatabaseTSettingsController
{
    #region Constants/Fields

    public enum TSettingKeys
    {
        StripePlanStandardPerTournamentFee,
        ShowRenderMode,
        GroupMaxStandardSubscriptionMembers,
        GroupMaxExtendedSubscriptionMembers,
        StripePlanExtendedYearlySubscription,
        GroupMaxFreeMembers,
        StripePlanStandardYearlySubscription,
        StripePlanCurrentCurrency,
        ShowStatistictabs,
        BracketMode
    }

    private static readonly Dictionary<TSettingKeys, SettingData> TSettings = new Dictionary<TSettingKeys, SettingData>
    {
        { TSettingKeys.StripePlanStandardPerTournamentFee, new SettingData(
            "StripePlanStandardPerTournamentFee",
            "9d081a1c-a43f-f011-885b-2c9c5897fcd6",
            "TStripePlan Key for MOTB Standard Per Tournament Fee",
            new Guid("7A2EB294-953F-F011-885B-2C9C5897FCD6")
        )},
        { TSettingKeys.ShowRenderMode, new SettingData(
            "Show render mode",
            "OFF",
            "It is usufull to turn on or off render mode. Default value is OFF, ON if it is need to be seen.",
            new Guid("18CF8E8F-F810-44BA-9B74-7D528D74A8D1")
        )},
        { TSettingKeys.GroupMaxStandardSubscriptionMembers, new SettingData(
            "GroupMaxStandardSubscriptionMembers",
            "5",
            "Group - Max standard subscription members",
            new Guid("A7D4A960-9113-F011-8802-9C6B008FD0FA")
        )},
        { TSettingKeys.GroupMaxExtendedSubscriptionMembers, new SettingData(
            "GroupMaxExtendedSubscriptionMembers",
            "7",
            "Group - Max extended subscription members",
            new Guid("C0152F8C-7414-F011-8803-9C6B008FD0FA")
        )},
        { TSettingKeys.StripePlanExtendedYearlySubscription, new SettingData(
            "StripePlanExtendedYearlySubscription",
            "BB11318C-531D-F011-8814-9C6B008FD0FA",
            "TStripePlan Key for  MOTB Extended Yearly Subscription",
            new Guid("A2E0541C-2920-F011-881A-9C6B008FD0FA")
        )},
        { TSettingKeys.GroupMaxFreeMembers, new SettingData(
            "GroupMaxFreeMembers",
            "2",
            "Group - Max free members",
            new Guid("29D74E0F-3F24-F011-8820-9C6B008FD0FA")
        )},
        { TSettingKeys.StripePlanStandardYearlySubscription, new SettingData(
            "StripePlanStandardYearlySubscription",
            "b57bb1aa-2025-f011-8821-9c6b008fd0fa",
            "TStripePlan Key for  MOTB Standard Yearly Subscription",
            new Guid("4A1745FF-2025-F011-8821-9C6B008FD0FA")
        )},
        { TSettingKeys.StripePlanCurrentCurrency, new SettingData(
            "StripePlanCurrentCurrency",
            "{\"currency_sign\":\"$\",\"iso_name\":\"USD\"}",
            "Stripe Plan current currency",
            new Guid("7E253EA1-612A-F011-882D-9C6B008FD0FA")
        )},
        { TSettingKeys.ShowStatistictabs, new SettingData(
            "Show Statisctic tabs",
            "OFF",
            "Show statisctic tabs. If it is set to ON it will be shown, any other value put it to OFF",
            new Guid("B13CEB16-DF36-4056-A910-AA1F4ACD84FE")
        )},
        { TSettingKeys.BracketMode, new SettingData(
            "Bracket Mode",
            "HTML",
            "Administrator can change from HTML to SVG bracket mode. Default value is HTML",
            new Guid("44F717F7-7C40-46EA-A77A-EF68469753A6")
        )}
    };

    private const string SeederClassName = "DatabaseTSettingsController";

    #endregion

    #region Public methods

    public static void ForcePushTSettingsToDataBase(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {SettingsCount} settings to database",
            SeederClassName, TSettings.Count);

        foreach (KeyValuePair<TSettingKeys, SettingData> setting in TSettings)
        {
            try
            {
                CheckTSettingToDataBase(setting.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsTSettingInDataBase)
                {
                    var missingSettingEx = ex as NonExistsTSettingInDataBase;
                    logger.LogWarning("{Component} Setting {SettingId} {SettingName} not found in database. Adding setting with value {SettingValue}",
                        SeederClassName, missingSettingEx.TSetting.Key, missingSettingEx.TSetting.Name, missingSettingEx.TSetting.Value);

                    InsertTSettingToDataBase(setting.Value);

                    logger.LogInformation("{Component} Setting {SettingId} {SettingName} successfully added to database with value {SettingValue}",
                        SeederClassName, setting.Value.Key, setting.Value.Name, setting.Value.Value);
                }
                else if (ex is IncorrectDataOfTSettingInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfTSettingInDataBase;
                    logger.LogWarning("{Component} Setting {SettingId} {SettingName} has incorrect data in database. Updating setting with value {SettingValue}",
                        SeederClassName, incorrectDataEx.TSetting.Key, incorrectDataEx.TSetting.Name, incorrectDataEx.TSetting.Value);

                    UpdateTSettingInDataBase(setting.Value);

                    logger.LogInformation("{Component} Setting {SettingId} {SettingName} successfully updated in database with value {SettingValue}",
                        SeederClassName, setting.Value.Key, setting.Value.Name, setting.Value.Value);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of settings to database", SeederClassName);
    }

    public static async Task ForcePushTSettingsToDataBaseAsync(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {SettingsCount} settings to database",
            SeederClassName, TSettings.Count);

        foreach (KeyValuePair<TSettingKeys, SettingData> setting in TSettings)
        {
            try
            {
                await CheckTSettingToDataBaseAsync(setting.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsTSettingInDataBase)
                {
                    var missingSettingEx = ex as NonExistsTSettingInDataBase;
                    logger.LogWarning("{Component} Setting {SettingId} {SettingName} not found in database. Adding setting with value {SettingValue}",
                        SeederClassName, missingSettingEx.TSetting.Key, missingSettingEx.TSetting.Name, missingSettingEx.TSetting.Value);

                    await InsertTSettingToDataBaseAsync(setting.Value);

                    logger.LogInformation("{Component} Setting {SettingId} {SettingName} successfully added to database with value {SettingValue}",
                        SeederClassName, setting.Value.Key, setting.Value.Name, setting.Value.Value);
                }
                else if (ex is IncorrectDataOfTSettingInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfTSettingInDataBase;
                    logger.LogWarning("{Component} Setting {SettingId} {SettingName} has incorrect data in database. Updating setting with value {SettingValue}",
                        SeederClassName, incorrectDataEx.TSetting.Key, incorrectDataEx.TSetting.Name, incorrectDataEx.TSetting.Value);

                    await UpdateTSettingInDataBaseAsync(setting.Value);

                    logger.LogInformation("{Component} Setting {SettingId} {SettingName} successfully updated in database with value {SettingValue}",
                        SeederClassName, setting.Value.Key, setting.Value.Name, setting.Value.Value);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of settings to database", SeederClassName);
    }

    #endregion

    #region Internal methods

    internal static SettingData GetTSettingByKey(TSettingKeys settingKey)
    {
        if (!TSettings.ContainsKey(settingKey))
        {
            throw new KeyNotFoundException($"Setting key {settingKey} not found in TSettings dictionary");
        }
        return TSettings[settingKey];
    }

    internal static void InsertTSettingsToDataBase()
    {
        foreach (KeyValuePair<TSettingKeys, SettingData> setting in TSettings)
        {
            InsertTSettingToDataBase(setting.Value);
        }
    }

    internal static async Task InsertTSettingsToDataBaseAsync()
    {
        foreach (KeyValuePair<TSettingKeys, SettingData> setting in TSettings)
        {
            await InsertTSettingToDataBaseAsync(setting.Value);
        }
    }

    internal static void CheckTSettingsToDataBase()
    {
        foreach (KeyValuePair<TSettingKeys, SettingData> setting in TSettings)
        {
            CheckTSettingToDataBase(setting.Value);
        }
    }

    internal static async Task CheckTSettingsToDataBaseAsync()
    {
        foreach (KeyValuePair<TSettingKeys, SettingData> setting in TSettings)
        {
            await CheckTSettingToDataBaseAsync(setting.Value);
        }
    }

    #endregion

    #region Private methods

    private static void CheckTSettingToDataBase(SettingData setting)
    {
        if (TSetting.Exists(new TSettingPrimaryKey(setting.Key!.Value)))
        {
            TSetting tSettingFromDataBase = TSetting.SelectOne(new TSettingPrimaryKey(setting.Key.Value))!;

            if (!tSettingFromDataBase.Name!.Equals(setting.Name) ||
                !tSettingFromDataBase.Value!.Equals(setting.Value) ||
                !tSettingFromDataBase.Description!.Equals(setting.Description))
            {
                throw new IncorrectDataOfTSettingInDataBase(setting);
            }
        }
        else
        {
            throw new NonExistsTSettingInDataBase(setting);
        }
    }

    private static async Task CheckTSettingToDataBaseAsync(SettingData setting)
    {
        if (await TSetting.ExistsAsync(new TSettingPrimaryKey(setting.Key!.Value)))
        {
            TSetting tSettingFromDataBase = (await TSetting.SelectOneAsync(new TSettingPrimaryKey(setting.Key.Value)))!;

            if (!tSettingFromDataBase.Name!.Equals(setting.Name) ||
                !tSettingFromDataBase.Value!.Equals(setting.Value) ||
                !tSettingFromDataBase.Description!.Equals(setting.Description))
            {
                throw new IncorrectDataOfTSettingInDataBase(setting);
            }
        }
        else
        {
            throw new NonExistsTSettingInDataBase(setting);
        }
    }

    private static void InsertTSettingToDataBase(SettingData setting)
    {
        var tSetting = ConvertToTSetting(setting);
        tSetting.Insert();
    }

    private static async Task InsertTSettingToDataBaseAsync(SettingData setting)
    {
        var tSetting = ConvertToTSetting(setting);
        await tSetting.InsertAsync();
    }

    private static void UpdateTSettingInDataBase(SettingData setting)
    {
        var tSetting = TSetting.SelectOne(new TSettingPrimaryKey(setting.Key!.Value))!;
        tSetting.Name = setting.Name;
        tSetting.Value = setting.Value;
        tSetting.Description = setting.Description;
        tSetting.LastUpdatedBy = SeederClassName;
        tSetting.Update();
    }

    private static async Task UpdateTSettingInDataBaseAsync(SettingData setting)
    {
        var tSetting = (await TSetting.SelectOneAsync(new TSettingPrimaryKey(setting.Key!.Value)))!;
        tSetting.Name = setting.Name;
        tSetting.Value = setting.Value;
        tSetting.Description = setting.Description;
        tSetting.LastUpdatedBy = SeederClassName;
        await tSetting.UpdateAsync();
    }

    private static TSetting ConvertToTSetting(SettingData setting)
    {
        var tSetting = new TSetting();
        tSetting.Key = setting.Key.Value;
        tSetting.Name = setting.Name;
        tSetting.Value = setting.Value;
        tSetting.Description = setting.Description;
        tSetting.DateCreated = DateTime.UtcNow;
        tSetting.CreatedBy = SeederClassName;
        tSetting.LastUpdatedBy = SeederClassName;
        tSetting.Source = "System";
        return tSetting;
    }

    #endregion

    #region Nested types

    internal class SettingData
    {
        public string Name { get; private set; }
        public string Value { get; private set; }
        public string? Description { get; private set; }
        public Guid? Key { get; private set; }

        public SettingData(string name, string value, string? description, Guid key)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Setting name cannot be null or empty", nameof(name));
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Setting value cannot be null or empty", nameof(value));
            if (key == Guid.Empty)
                throw new ArgumentException("Setting key cannot be empty", nameof(key));

            Name = name;
            Value = value;
            Description = description;
            Key = key;
        }
    }

    internal class NonExistsTSettingInDataBase : Exception
    {
        internal SettingData TSetting;

        internal NonExistsTSettingInDataBase(SettingData setting) :
            base($"Setting {setting.Key} '{setting.Name}' does not exist in database")
        {
            TSetting = setting;
        }
    }

    internal class IncorrectDataOfTSettingInDataBase : Exception
    {
        internal SettingData TSetting;

        internal IncorrectDataOfTSettingInDataBase(SettingData setting) :
            base($"Setting {setting.Key} '{setting.Name}' exists in database but has incorrect data")
        {
            TSetting = setting;
        }
    }

    #endregion
}