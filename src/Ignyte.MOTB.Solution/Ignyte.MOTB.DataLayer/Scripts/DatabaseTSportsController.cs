using Microsoft.Extensions.Logging;
using Ignyte.MOTB.DataAccess.SharedConstants;

namespace Ignyte.MOTB.DataLayer.Scripts;

public class DatabaseTSportsController
{
    #region Constants/Fields

    public enum TSportKeys
    {
        Baseball,
        Basketball,
        Football,
        Hockey,
        Soccer,
        Tennis,
        Volleyball,
        Other
    }

    private static readonly Dictionary<TSportKeys, Sport> TSports = new Dictionary<TSportKeys, Sport>
    {
        { TSportKeys.Baseball, new Sport(
            "Baseball",
            true,
            EntityConstants.Sports.Baseball
        )},
        { TSportKeys.Basketball, new Sport(
            "Basketball",
            true,
            EntityConstants.Sports.Basketball
        )},
        { TSportKeys.Football, new Sport(
            "Football",
            true,
            EntityConstants.Sports.Football
        )},
        { TSportKeys.Hockey, new Sport(
            "Hockey",
            true,
            EntityConstants.Sports.Hockey
        )},
        { TSportKeys.Soccer, new Sport(
            "Soccer",
            true,
            EntityConstants.Sports.Soccer
        )},
        { TSportKeys.Tennis, new Sport(
            "Tennis",
            true,
            EntityConstants.Sports.Tennis
        )},
        { TSportKeys.Volleyball, new Sport(
            "Volleyball",
            true,
            EntityConstants.Sports.Volleyball
        )},
        { TSportKeys.Other, new Sport(
            "Other",
            true,
            EntityConstants.Sports.Other
        )}
    };

    private const string SeederClassName = "DatabaseTSportsController";

    #endregion

    #region Public methods

    public static void ForcePushTSportsToDataBase(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {SportCount} sports to database",
            SeederClassName, TSports.Count);

        foreach (KeyValuePair<TSportKeys, Sport> sport in TSports)
        {
            try
            {
                CheckTSportToDataBase(sport.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsTSportInDataBase)
                {
                    var missingSportEx = ex as NonExistsTSportInDataBase;
                    logger.LogWarning("{Component} Sport {SportId} {SportName} not found in database. Adding sport",
                        SeederClassName, missingSportEx.Sport.Key, missingSportEx.Sport.Name);

                    InsertTSportToDataBase(sport.Value);

                    logger.LogInformation("{Component} Sport {SportId} {SportName} successfully added to database",
                        SeederClassName, sport.Value.Key, sport.Value.Name);
                }
                else if (ex is IncorrectDataOfTSportInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfTSportInDataBase;
                    logger.LogWarning("{Component} Sport {SportId} {SportName} has incorrect data in database. Updating sport",
                        SeederClassName, incorrectDataEx.Sport.Key, incorrectDataEx.Sport.Name);

                    UpdateTSportInDataBase(sport.Value);

                    logger.LogInformation("{Component} Sport {SportId} {SportName} successfully updated in database",
                        SeederClassName, sport.Value.Key, sport.Value.Name);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of sports to database", SeederClassName);
    }

    public static async Task ForcePushTSportsToDataBaseAsync(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {SportCount} sports to database",
            SeederClassName, TSports.Count);

        foreach (KeyValuePair<TSportKeys, Sport> sport in TSports)
        {
            try
            {
                await CheckTSportToDataBaseAsync(sport.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsTSportInDataBase)
                {
                    var missingSportEx = ex as NonExistsTSportInDataBase;
                    logger.LogWarning("{Component} Sport {SportId} {SportName} not found in database. Adding sport",
                        SeederClassName, missingSportEx.Sport.Key, missingSportEx.Sport.Name);

                    await InsertTSportToDataBaseAsync(sport.Value);

                    logger.LogInformation("{Component} Sport {SportId} {SportName} successfully added to database",
                        SeederClassName, sport.Value.Key, sport.Value.Name);
                }
                else if (ex is IncorrectDataOfTSportInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfTSportInDataBase;
                    logger.LogWarning("{Component} Sport {SportId} {SportName} has incorrect data in database. Updating sport",
                        SeederClassName, incorrectDataEx.Sport.Key, incorrectDataEx.Sport.Name);

                    await UpdateTSportInDataBaseAsync(sport.Value);

                    logger.LogInformation("{Component} Sport {SportId} {SportName} successfully updated in database",
                        SeederClassName, sport.Value.Key, sport.Value.Name);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of sports to database", SeederClassName);
    }

    #endregion

    #region Internal methods

    internal static Sport GetTSportByKey(TSportKeys sportKey)
    {
        if (!TSports.ContainsKey(sportKey))
        {
            throw new KeyNotFoundException($"Sport key {sportKey} not found in TSports dictionary");
        }
        return TSports[sportKey];
    }

    internal static void InsertTSportsToDataBase()
    {
        foreach (KeyValuePair<TSportKeys, Sport> sport in TSports)
        {
            InsertTSportToDataBase(sport.Value);
        }
    }

    internal static async Task InsertTSportsToDataBaseAsync()
    {
        foreach (KeyValuePair<TSportKeys, Sport> sport in TSports)
        {
            await InsertTSportToDataBaseAsync(sport.Value);
        }
    }

    internal static void CheckTSportsToDataBase()
    {
        foreach (KeyValuePair<TSportKeys, Sport> sport in TSports)
        {
            CheckTSportToDataBase(sport.Value);
        }
    }

    internal static async Task CheckTSportsToDataBaseAsync()
    {
        foreach (KeyValuePair<TSportKeys, Sport> sport in TSports)
        {
            await CheckTSportToDataBaseAsync(sport.Value);
        }
    }

    #endregion

    #region Private methods

    private static void CheckTSportToDataBase(Sport sport)
    {
        if (TSport.Exists(new TSportPrimaryKey(sport.Key)))
        {
            TSport tSportFromDataBase = TSport.SelectOne(new TSportPrimaryKey(sport.Key))!;

            if (!tSportFromDataBase.Name!.Equals(sport.Name) ||
                tSportFromDataBase.IsActive != sport.IsActive)
            {
                throw new IncorrectDataOfTSportInDataBase(sport);
            }
        }
        else
        {
            throw new NonExistsTSportInDataBase(sport);
        }
    }

    private static async Task CheckTSportToDataBaseAsync(Sport sport)
    {
        if (await TSport.ExistsAsync(new TSportPrimaryKey(sport.Key)))
        {
            TSport tSportFromDataBase = (await TSport.SelectOneAsync(new TSportPrimaryKey(sport.Key)))!;

            if (!tSportFromDataBase.Name!.Equals(sport.Name) ||
                tSportFromDataBase.IsActive != sport.IsActive)
            {
                throw new IncorrectDataOfTSportInDataBase(sport);
            }
        }
        else
        {
            throw new NonExistsTSportInDataBase(sport);
        }
    }

    private static void InsertTSportToDataBase(Sport sport)
    {
        var tSport = ConvertToTSport(sport);
        tSport.Insert();
    }

    private static async Task InsertTSportToDataBaseAsync(Sport sport)
    {
        var tSport = ConvertToTSport(sport);
        await tSport.InsertAsync();
    }

    private static void UpdateTSportInDataBase(Sport sport)
    {
        var tSport = TSport.SelectOne(new TSportPrimaryKey(sport.Key))!;
        tSport.Name = sport.Name;
        tSport.IsActive = sport.IsActive;
        tSport.LastUpdatedBy = SeederClassName;
        tSport.Update();
    }

    private static async Task UpdateTSportInDataBaseAsync(Sport sport)
    {
        var tSport = (await TSport.SelectOneAsync(new TSportPrimaryKey(sport.Key)))!;
        tSport.Name = sport.Name;
        tSport.IsActive = sport.IsActive;
        tSport.LastUpdatedBy = SeederClassName;
        await tSport.UpdateAsync();
    }

    private static TSport ConvertToTSport(Sport sport)
    {
        return new TSport()
        {
            Key = sport.Key,
            Name = sport.Name,
            IsActive = sport.IsActive,
            DateCreated = DateTime.UtcNow,
            CreatedBy = SeederClassName,
            LastUpdatedBy = SeederClassName,
            Source = "System"
        };
    }

    #endregion

    #region Nested types

    internal class Sport
    {
        public string Name { get; private set; }
        public bool IsActive { get; private set; }
        public Guid Key { get; private set; }

        public Sport(string name, bool isActive, Guid key)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Sport name cannot be null or empty", nameof(name));
            if (key == Guid.Empty)
                throw new ArgumentException("Sport key cannot be empty", nameof(key));

            Name = name;
            IsActive = isActive;
            Key = key;
        }
    }

    internal class NonExistsTSportInDataBase : Exception
    {
        internal Sport Sport;

        internal NonExistsTSportInDataBase(Sport sport) :
            base($"Sport {sport.Key} '{sport.Name}' does not exist in database")
        {
            Sport = sport;
        }
    }

    internal class IncorrectDataOfTSportInDataBase : Exception
    {
        internal Sport Sport;

        internal IncorrectDataOfTSportInDataBase(Sport sport) :
            base($"Sport {sport.Key} '{sport.Name}' exists in database but has incorrect data")
        {
            Sport = sport;
        }
    }

    #endregion
}