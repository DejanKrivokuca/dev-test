using Microsoft.Extensions.Logging;
using Ignyte.MOTB.DataAccess.SharedConstants;

namespace Ignyte.MOTB.DataLayer.Scripts;

public class DatabaseTGameTypesController
{
    #region Constants/Fields

    public enum TGameTypeKeys
    {
        Fantasy,
        RandomPick,
        Traditional
    }

    private static readonly Dictionary<TGameTypeKeys, GameType> TGameTypes = new Dictionary<TGameTypeKeys, GameType>
    {
        { TGameTypeKeys.Fantasy, new GameType(
            "Fantasy",
            true,
            true,
            EntityConstants.GameTypes.Fantasy
        )},
        { TGameTypeKeys.RandomPick, new GameType(
            "Random Pick",
            true,
            false,
            EntityConstants.GameTypes.RandomPick
        )},
        { TGameTypeKeys.Traditional, new GameType(
            "Traditional",
            true,
            true,
            EntityConstants.GameTypes.Traditional
        )}
    };

    private const string SeederClassName = "DatabaseTGameTypesController";

    #endregion

    #region Public methods

    public static void ForcePushTGameTypesToDataBase(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {GameTypeCount} game types to database",
            SeederClassName, TGameTypes.Count);

        foreach (KeyValuePair<TGameTypeKeys, GameType> gameType in TGameTypes)
        {
            try
            {
                CheckTGameTypeToDataBase(gameType.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsTGameTypeInDataBase)
                {
                    var missingGameTypeEx = ex as NonExistsTGameTypeInDataBase;
                    logger.LogWarning("{Component} Game type {GameTypeId} {GameTypeName} not found in database. Adding game type",
                        SeederClassName, missingGameTypeEx.GameType.Key, missingGameTypeEx.GameType.Name);

                    InsertTGameTypeToDataBase(gameType.Value);

                    logger.LogInformation("{Component} Game type {GameTypeId} {GameTypeName} successfully added to database",
                        SeederClassName, gameType.Value.Key, gameType.Value.Name);
                }
                else if (ex is IncorrectDataOfTGameTypeInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfTGameTypeInDataBase;
                    logger.LogWarning("{Component} Game type {GameTypeId} {GameTypeName} has incorrect data in database. Updating game type",
                        SeederClassName, incorrectDataEx.GameType.Key, incorrectDataEx.GameType.Name);

                    UpdateTGameTypeInDataBase(gameType.Value);

                    logger.LogInformation("{Component} Game type {GameTypeId} {GameTypeName} successfully updated in database",
                        SeederClassName, gameType.Value.Key, gameType.Value.Name);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of game types to database", SeederClassName);
    }

    public static async Task ForcePushTGameTypesToDataBaseAsync(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {GameTypeCount} game types to database",
            SeederClassName, TGameTypes.Count);

        foreach (KeyValuePair<TGameTypeKeys, GameType> gameType in TGameTypes)
        {
            try
            {
                await CheckTGameTypeToDataBaseAsync(gameType.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsTGameTypeInDataBase)
                {
                    var missingGameTypeEx = ex as NonExistsTGameTypeInDataBase;
                    logger.LogWarning("{Component} Game type {GameTypeId} {GameTypeName} not found in database. Adding game type",
                        SeederClassName, missingGameTypeEx.GameType.Key, missingGameTypeEx.GameType.Name);

                    await InsertTGameTypeToDataBaseAsync(gameType.Value);

                    logger.LogInformation("{Component} Game type {GameTypeId} {GameTypeName} successfully added to database",
                        SeederClassName, gameType.Value.Key, gameType.Value.Name);
                }
                else if (ex is IncorrectDataOfTGameTypeInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfTGameTypeInDataBase;
                    logger.LogWarning("{Component} Game type {GameTypeId} {GameTypeName} has incorrect data in database. Updating game type",
                        SeederClassName, incorrectDataEx.GameType.Key, incorrectDataEx.GameType.Name);

                    await UpdateTGameTypeInDataBaseAsync(gameType.Value);

                    logger.LogInformation("{Component} Game type {GameTypeId} {GameTypeName} successfully updated in database",
                        SeederClassName, gameType.Value.Key, gameType.Value.Name);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of game types to database", SeederClassName);
    }

    #endregion

    #region Internal methods

    internal static GameType GetTGameTypeByKey(TGameTypeKeys gameTypeKey)
    {
        if (!TGameTypes.ContainsKey(gameTypeKey))
        {
            throw new KeyNotFoundException($"Game type key {gameTypeKey} not found in TGameTypes dictionary");
        }
        return TGameTypes[gameTypeKey];
    }

    internal static void InsertTGameTypesToDataBase()
    {
        foreach (KeyValuePair<TGameTypeKeys, GameType> gameType in TGameTypes)
        {
            InsertTGameTypeToDataBase(gameType.Value);
        }
    }

    internal static async Task InsertTGameTypesToDataBaseAsync()
    {
        foreach (KeyValuePair<TGameTypeKeys, GameType> gameType in TGameTypes)
        {
            await InsertTGameTypeToDataBaseAsync(gameType.Value);
        }
    }

    internal static void CheckTGameTypesToDataBase()
    {
        foreach (KeyValuePair<TGameTypeKeys, GameType> gameType in TGameTypes)
        {
            CheckTGameTypeToDataBase(gameType.Value);
        }
    }

    internal static async Task CheckTGameTypesToDataBaseAsync()
    {
        foreach (KeyValuePair<TGameTypeKeys, GameType> gameType in TGameTypes)
        {
            await CheckTGameTypeToDataBaseAsync(gameType.Value);
        }
    }

    #endregion

    #region Private methods

    private static void CheckTGameTypeToDataBase(GameType gameType)
    {
        if (TGameType.Exists(new TGameTypePrimaryKey(gameType.Key)))
        {
            TGameType tGameTypeFromDataBase = TGameType.SelectOne(new TGameTypePrimaryKey(gameType.Key))!;

            if (!tGameTypeFromDataBase.Name!.Equals(gameType.Name) ||
                tGameTypeFromDataBase.IsPlayableOfficially != gameType.IsPlayableOfficially ||
                tGameTypeFromDataBase.IsPlayableByGroup != gameType.IsPlayableByGroup)
            {
                throw new IncorrectDataOfTGameTypeInDataBase(gameType);
            }
        }
        else
        {
            throw new NonExistsTGameTypeInDataBase(gameType);
        }
    }

    private static async Task CheckTGameTypeToDataBaseAsync(GameType gameType)
    {
        if (await TGameType.ExistsAsync(new TGameTypePrimaryKey(gameType.Key)))
        {
            TGameType tGameTypeFromDataBase = (await TGameType.SelectOneAsync(new TGameTypePrimaryKey(gameType.Key)))!;

            if (!tGameTypeFromDataBase.Name!.Equals(gameType.Name) ||
                tGameTypeFromDataBase.IsPlayableOfficially != gameType.IsPlayableOfficially ||
                tGameTypeFromDataBase.IsPlayableByGroup != gameType.IsPlayableByGroup)
            {
                throw new IncorrectDataOfTGameTypeInDataBase(gameType);
            }
        }
        else
        {
            throw new NonExistsTGameTypeInDataBase(gameType);
        }
    }

    private static void InsertTGameTypeToDataBase(GameType gameType)
    {
        var tGameType = ConvertToTGameType(gameType);
        tGameType.Insert();
    }

    private static async Task InsertTGameTypeToDataBaseAsync(GameType gameType)
    {
        var tGameType = ConvertToTGameType(gameType);
        await tGameType.InsertAsync();
    }

    private static void UpdateTGameTypeInDataBase(GameType gameType)
    {
        var tGameType = TGameType.SelectOne(new TGameTypePrimaryKey(gameType.Key))!;
        tGameType.Name = gameType.Name;
        tGameType.IsPlayableOfficially = gameType.IsPlayableOfficially;
        tGameType.IsPlayableByGroup = gameType.IsPlayableByGroup;
        tGameType.LastUpdatedBy = SeederClassName;
        tGameType.Update();
    }

    private static async Task UpdateTGameTypeInDataBaseAsync(GameType gameType)
    {
        var tGameType = (await TGameType.SelectOneAsync(new TGameTypePrimaryKey(gameType.Key)))!;
        tGameType.Name = gameType.Name;
        tGameType.IsPlayableOfficially = gameType.IsPlayableOfficially;
        tGameType.IsPlayableByGroup = gameType.IsPlayableByGroup;
        tGameType.LastUpdatedBy = SeederClassName;
        await tGameType.UpdateAsync();
    }

    private static TGameType ConvertToTGameType(GameType gameType)
    {
        return new TGameType()
        {
            Key = gameType.Key,
            Name = gameType.Name,
            IsPlayableOfficially = gameType.IsPlayableOfficially,
            IsPlayableByGroup = gameType.IsPlayableByGroup,
            DateCreated = DateTime.UtcNow,
            CreatedBy = SeederClassName,
            LastUpdatedBy = SeederClassName,
            Source = "System"
        };
    }

    #endregion

    #region Nested types

    internal class GameType
    {
        public string Name { get; private set; }
        public bool IsPlayableOfficially { get; private set; }
        public bool IsPlayableByGroup { get; private set; }
        public Guid Key { get; private set; }

        public GameType(string name, bool isPlayableOfficially, bool isPlayableByGroup, Guid key)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Game type name cannot be null or empty", nameof(name));
            if (key == Guid.Empty)
                throw new ArgumentException("Game type key cannot be empty", nameof(key));

            Name = name;
            IsPlayableOfficially = isPlayableOfficially;
            IsPlayableByGroup = isPlayableByGroup;
            Key = key;
        }
    }

    internal class NonExistsTGameTypeInDataBase : Exception
    {
        internal GameType GameType;

        internal NonExistsTGameTypeInDataBase(GameType gameType) :
            base($"Game type {gameType.Key} '{gameType.Name}' does not exist in database")
        {
            GameType = gameType;
        }
    }

    internal class IncorrectDataOfTGameTypeInDataBase : Exception
    {
        internal GameType GameType;

        internal IncorrectDataOfTGameTypeInDataBase(GameType gameType) :
            base($"Game type {gameType.Key} '{gameType.Name}' exists in database but has incorrect data")
        {
            GameType = gameType;
        }
    }

    #endregion
}