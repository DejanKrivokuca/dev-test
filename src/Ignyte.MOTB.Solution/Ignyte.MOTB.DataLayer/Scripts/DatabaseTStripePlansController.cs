using Microsoft.Extensions.Logging;
using Ignyte.MOTB.DataAccess.SharedConstants;

namespace Ignyte.MOTB.DataLayer.Scripts;

public class DatabaseTStripePlansController
{
    #region Constants/Fields

    public enum TStripePlanKeys
    {
        MOTBExtendedSubscription,
        MOTBStandardPerTournamentFee,
        MOTBStandardSubscription
    }

    private static readonly Dictionary<TStripePlanKeys, StripePlan> TStripePlans = new Dictionary<TStripePlanKeys, StripePlan>
    {
        { TStripePlanKeys.MOTBExtendedSubscription, new StripePlan(
            "MOTB Extended Subscription",
            "MOTB Extended Yearly subscription",
            "price_1RDmlwP9kIfSZlTLUviSNFD2",
            true,
            false,
            true,
            EntityConstants.StripePlans.ExtendedSubscription
        )},
        { TStripePlanKeys.MOTBStandardPerTournamentFee, new StripePlan(
            "MOTB Standard Per Torunament Fee",
            "MOTB Standard Per Torunament Fee",
            "price_1S0LxBP9kIfSZlTLKzUKxbbX",
            false,
            true,
            true,
            EntityConstants.StripePlans.StandardPerTournamentFee
        )},
        { TStripePlanKeys.MOTBStandardSubscription, new StripePlan(
            "MOTB Standard Subscription",
            "MOTB Standard Yearly Subscription",
            "price_1S0M03P9kIfSZlTL3xtWwJV0",
            true,
            false,
            true,
            EntityConstants.StripePlans.StandardSubscription
        )}
    };

    private const string SeederClassName = "DatabaseTStripePlansController";

    #endregion

    #region Public methods

    public static void ForcePushTStripePlansToDataBase(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {StripePlanCount} stripe plans to database",
            SeederClassName, TStripePlans.Count);

        foreach (KeyValuePair<TStripePlanKeys, StripePlan> stripePlan in TStripePlans)
        {
            try
            {
                CheckTStripePlanToDataBase(stripePlan.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsTStripePlanInDataBase)
                {
                    var missingStripePlanEx = ex as NonExistsTStripePlanInDataBase;
                    logger.LogWarning("{Component} Stripe plan {StripePlanId} {StripePlanName} not found in database. Adding stripe plan",
                        SeederClassName, missingStripePlanEx.StripePlan.Key, missingStripePlanEx.StripePlan.Name);

                    InsertTStripePlanToDataBase(stripePlan.Value);

                    logger.LogInformation("{Component} Stripe plan {StripePlanId} {StripePlanName} successfully added to database",
                        SeederClassName, stripePlan.Value.Key, stripePlan.Value.Name);
                }
                else if (ex is IncorrectDataOfTStripePlanInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfTStripePlanInDataBase;
                    logger.LogWarning("{Component} Stripe plan {StripePlanId} {StripePlanName} has incorrect data in database. Updating stripe plan",
                        SeederClassName, incorrectDataEx.StripePlan.Key, incorrectDataEx.StripePlan.Name);

                    UpdateTStripePlanInDataBase(stripePlan.Value);

                    logger.LogInformation("{Component} Stripe plan {StripePlanId} {StripePlanName} successfully updated in database",
                        SeederClassName, stripePlan.Value.Key, stripePlan.Value.Name);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of stripe plans to database", SeederClassName);
    }

    public static async Task ForcePushTStripePlansToDataBaseAsync(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {StripePlanCount} stripe plans to database",
            SeederClassName, TStripePlans.Count);

        foreach (KeyValuePair<TStripePlanKeys, StripePlan> stripePlan in TStripePlans)
        {
            try
            {
                await CheckTStripePlanToDataBaseAsync(stripePlan.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsTStripePlanInDataBase)
                {
                    var missingStripePlanEx = ex as NonExistsTStripePlanInDataBase;
                    logger.LogWarning("{Component} Stripe plan {StripePlanId} {StripePlanName} not found in database. Adding stripe plan",
                        SeederClassName, missingStripePlanEx.StripePlan.Key, missingStripePlanEx.StripePlan.Name);

                    await InsertTStripePlanToDataBaseAsync(stripePlan.Value);

                    logger.LogInformation("{Component} Stripe plan {StripePlanId} {StripePlanName} successfully added to database",
                        SeederClassName, stripePlan.Value.Key, stripePlan.Value.Name);
                }
                else if (ex is IncorrectDataOfTStripePlanInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfTStripePlanInDataBase;
                    logger.LogWarning("{Component} Stripe plan {StripePlanId} {StripePlanName} has incorrect data in database. Updating stripe plan",
                        SeederClassName, incorrectDataEx.StripePlan.Key, incorrectDataEx.StripePlan.Name);

                    await UpdateTStripePlanInDataBaseAsync(stripePlan.Value);

                    logger.LogInformation("{Component} Stripe plan {StripePlanId} {StripePlanName} successfully updated in database",
                        SeederClassName, stripePlan.Value.Key, stripePlan.Value.Name);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of stripe plans to database", SeederClassName);
    }

    #endregion

    #region Internal methods

    internal static StripePlan GetTStripePlanByKey(TStripePlanKeys stripePlanKey)
    {
        if (!TStripePlans.ContainsKey(stripePlanKey))
        {
            throw new KeyNotFoundException($"Stripe plan key {stripePlanKey} not found in TStripePlans dictionary");
        }
        return TStripePlans[stripePlanKey];
    }

    internal static void InsertTStripePlansToDataBase()
    {
        foreach (KeyValuePair<TStripePlanKeys, StripePlan> stripePlan in TStripePlans)
        {
            InsertTStripePlanToDataBase(stripePlan.Value);
        }
    }

    internal static async Task InsertTStripePlansToDataBaseAsync()
    {
        foreach (KeyValuePair<TStripePlanKeys, StripePlan> stripePlan in TStripePlans)
        {
            await InsertTStripePlanToDataBaseAsync(stripePlan.Value);
        }
    }

    internal static void CheckTStripePlansToDataBase()
    {
        foreach (KeyValuePair<TStripePlanKeys, StripePlan> stripePlan in TStripePlans)
        {
            CheckTStripePlanToDataBase(stripePlan.Value);
        }
    }

    internal static async Task CheckTStripePlansToDataBaseAsync()
    {
        foreach (KeyValuePair<TStripePlanKeys, StripePlan> stripePlan in TStripePlans)
        {
            await CheckTStripePlanToDataBaseAsync(stripePlan.Value);
        }
    }

    #endregion

    #region Private methods

    private static void CheckTStripePlanToDataBase(StripePlan stripePlan)
    {
        if (TStripePlan.Exists(new TStripePlanPrimaryKey(stripePlan.Key)))
        {
            TStripePlan tStripePlanFromDataBase = TStripePlan.SelectOne(new TStripePlanPrimaryKey(stripePlan.Key))!;

            if (!tStripePlanFromDataBase.Name!.Equals(stripePlan.Name) ||
                !tStripePlanFromDataBase.Description!.Equals(stripePlan.Description) ||
                !tStripePlanFromDataBase.StripeKey!.Equals(stripePlan.StripeKey) ||
                tStripePlanFromDataBase.IsSubscription != stripePlan.IsSubscription ||
                tStripePlanFromDataBase.IsSinglePayment != stripePlan.IsSinglePayment ||
                tStripePlanFromDataBase.IsActive != stripePlan.IsActive)
            {
                throw new IncorrectDataOfTStripePlanInDataBase(stripePlan);
            }
        }
        else
        {
            throw new NonExistsTStripePlanInDataBase(stripePlan);
        }
    }

    private static async Task CheckTStripePlanToDataBaseAsync(StripePlan stripePlan)
    {
        if (await TStripePlan.ExistsAsync(new TStripePlanPrimaryKey(stripePlan.Key)))
        {
            TStripePlan tStripePlanFromDataBase = (await TStripePlan.SelectOneAsync(new TStripePlanPrimaryKey(stripePlan.Key)))!;

            if (!tStripePlanFromDataBase.Name!.Equals(stripePlan.Name) ||
                !tStripePlanFromDataBase.Description!.Equals(stripePlan.Description) ||
                !tStripePlanFromDataBase.StripeKey!.Equals(stripePlan.StripeKey) ||
                tStripePlanFromDataBase.IsSubscription != stripePlan.IsSubscription ||
                tStripePlanFromDataBase.IsSinglePayment != stripePlan.IsSinglePayment ||
                tStripePlanFromDataBase.IsActive != stripePlan.IsActive)
            {
                throw new IncorrectDataOfTStripePlanInDataBase(stripePlan);
            }
        }
        else
        {
            throw new NonExistsTStripePlanInDataBase(stripePlan);
        }
    }

    private static void InsertTStripePlanToDataBase(StripePlan stripePlan)
    {
        var tStripePlan = ConvertToTStripePlan(stripePlan);
        tStripePlan.Insert();
    }

    private static async Task InsertTStripePlanToDataBaseAsync(StripePlan stripePlan)
    {
        var tStripePlan = ConvertToTStripePlan(stripePlan);
        await tStripePlan.InsertAsync();
    }

    private static void UpdateTStripePlanInDataBase(StripePlan stripePlan)
    {
        var tStripePlan = TStripePlan.SelectOne(new TStripePlanPrimaryKey(stripePlan.Key))!;
        tStripePlan.Name = stripePlan.Name;
        tStripePlan.Description = stripePlan.Description;
        tStripePlan.StripeKey = stripePlan.StripeKey;
        tStripePlan.IsSubscription = stripePlan.IsSubscription;
        tStripePlan.IsSinglePayment = stripePlan.IsSinglePayment;
        tStripePlan.IsActive = stripePlan.IsActive;
        tStripePlan.LastUpdatedBy = SeederClassName;
        tStripePlan.Update();
    }

    private static async Task UpdateTStripePlanInDataBaseAsync(StripePlan stripePlan)
    {
        var tStripePlan = (await TStripePlan.SelectOneAsync(new TStripePlanPrimaryKey(stripePlan.Key)))!;
        tStripePlan.Name = stripePlan.Name;
        tStripePlan.Description = stripePlan.Description;
        tStripePlan.StripeKey = stripePlan.StripeKey;
        tStripePlan.IsSubscription = stripePlan.IsSubscription;
        tStripePlan.IsSinglePayment = stripePlan.IsSinglePayment;
        tStripePlan.IsActive = stripePlan.IsActive;
        tStripePlan.LastUpdatedBy = SeederClassName;
        await tStripePlan.UpdateAsync();
    }

    private static TStripePlan ConvertToTStripePlan(StripePlan stripePlan)
    {
        return new TStripePlan()
        {
            Key = stripePlan.Key,
            Name = stripePlan.Name,
            Description = stripePlan.Description,
            StripeKey = stripePlan.StripeKey,
            IsSubscription = stripePlan.IsSubscription,
            IsSinglePayment = stripePlan.IsSinglePayment,
            IsActive = stripePlan.IsActive,
            DateCreated = DateTime.UtcNow,
            CreatedBy = SeederClassName,
            LastUpdatedBy = SeederClassName,
            Source = "System"
        };
    }

    #endregion

    #region Nested types

    internal class StripePlan
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string StripeKey { get; private set; }
        public bool IsSubscription { get; private set; }
        public bool IsSinglePayment { get; private set; }
        public bool IsActive { get; private set; }
        public Guid Key { get; private set; }

        public StripePlan(string name, string description, string stripeKey, bool isSubscription, bool isSinglePayment, bool isActive, Guid key)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Stripe plan name cannot be null or empty", nameof(name));
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Stripe plan description cannot be null or empty", nameof(description));
            if (string.IsNullOrWhiteSpace(stripeKey))
                throw new ArgumentException("Stripe plan key cannot be null or empty", nameof(stripeKey));
            if (key == Guid.Empty)
                throw new ArgumentException("Stripe plan key cannot be empty", nameof(key));

            Name = name;
            Description = description;
            StripeKey = stripeKey;
            IsSubscription = isSubscription;
            IsSinglePayment = isSinglePayment;
            IsActive = isActive;
            Key = key;
        }
    }

    internal class NonExistsTStripePlanInDataBase : Exception
    {
        internal StripePlan StripePlan;

        internal NonExistsTStripePlanInDataBase(StripePlan stripePlan) :
            base($"Stripe plan {stripePlan.Key} '{stripePlan.Name}' does not exist in database")
        {
            StripePlan = stripePlan;
        }
    }

    internal class IncorrectDataOfTStripePlanInDataBase : Exception
    {
        internal StripePlan StripePlan;

        internal IncorrectDataOfTStripePlanInDataBase(StripePlan stripePlan) :
            base($"Stripe plan {stripePlan.Key} '{stripePlan.Name}' exists in database but has incorrect data")
        {
            StripePlan = stripePlan;
        }
    }

    #endregion
}