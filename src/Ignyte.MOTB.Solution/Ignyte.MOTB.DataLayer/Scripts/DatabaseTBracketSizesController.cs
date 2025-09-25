using Microsoft.Extensions.Logging;
using Ignyte.MOTB.DataAccess.SharedConstants;

namespace Ignyte.MOTB.DataLayer.Scripts;

public class DatabaseTBracketSizesController
{
    #region Constants/Fields

    public enum TBracketSizeKeys
    {
        Size4,
        Size8,
        Size12,
        Size16,
        Size32,
        Size64,
        Size128
    }

    private static readonly Dictionary<TBracketSizeKeys, BracketSize> TBracketSizes = new Dictionary<TBracketSizeKeys, BracketSize>
    {
        { TBracketSizeKeys.Size4, new BracketSize(
            4,
            EntityConstants.BracketSizes.Size4
        )},
        { TBracketSizeKeys.Size8, new BracketSize(
            8,
            EntityConstants.BracketSizes.Size8
        )},
        { TBracketSizeKeys.Size12, new BracketSize(
            12,
            EntityConstants.BracketSizes.Size12
        )},
        { TBracketSizeKeys.Size16, new BracketSize(
            16,
            EntityConstants.BracketSizes.Size16
        )},
        { TBracketSizeKeys.Size32, new BracketSize(
            32,
            EntityConstants.BracketSizes.Size32
        )},
        { TBracketSizeKeys.Size64, new BracketSize(
            64,
            EntityConstants.BracketSizes.Size64
        )},
        { TBracketSizeKeys.Size128, new BracketSize(
            128,
            EntityConstants.BracketSizes.Size128
        )}
    };

    private const string SeederClassName = "DatabaseTBracketSizesController";

    #endregion

    #region Public methods

    public static void ForcePushTBracketSizesToDataBase(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {BracketSizeCount} bracket sizes to database",
            SeederClassName, TBracketSizes.Count);

        foreach (KeyValuePair<TBracketSizeKeys, BracketSize> bracketSize in TBracketSizes)
        {
            try
            {
                CheckTBracketSizeToDataBase(bracketSize.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsTBracketSizeInDataBase)
                {
                    var missingBracketSizeEx = ex as NonExistsTBracketSizeInDataBase;
                    logger.LogWarning("{Component} Bracket size {BracketSizeId} with size {Size} not found in database. Adding bracket size",
                        SeederClassName, missingBracketSizeEx.BracketSize.Key, missingBracketSizeEx.BracketSize.Size);

                    InsertTBracketSizeToDataBase(bracketSize.Value);

                    logger.LogInformation("{Component} Bracket size {BracketSizeId} with size {Size} successfully added to database",
                        SeederClassName, bracketSize.Value.Key, bracketSize.Value.Size);
                }
                else if (ex is IncorrectDataOfTBracketSizeInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfTBracketSizeInDataBase;
                    logger.LogWarning("{Component} Bracket size {BracketSizeId} with size {Size} has incorrect data in database. Updating bracket size",
                        SeederClassName, incorrectDataEx.BracketSize.Key, incorrectDataEx.BracketSize.Size);

                    UpdateTBracketSizeInDataBase(bracketSize.Value);

                    logger.LogInformation("{Component} Bracket size {BracketSizeId} with size {Size} successfully updated in database",
                        SeederClassName, bracketSize.Value.Key, bracketSize.Value.Size);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of bracket sizes to database", SeederClassName);
    }

    public static async Task ForcePushTBracketSizesToDataBaseAsync(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {BracketSizeCount} bracket sizes to database",
            SeederClassName, TBracketSizes.Count);

        foreach (KeyValuePair<TBracketSizeKeys, BracketSize> bracketSize in TBracketSizes)
        {
            try
            {
                await CheckTBracketSizeToDataBaseAsync(bracketSize.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsTBracketSizeInDataBase)
                {
                    var missingBracketSizeEx = ex as NonExistsTBracketSizeInDataBase;
                    logger.LogWarning("{Component} Bracket size {BracketSizeId} with size {Size} not found in database. Adding bracket size",
                        SeederClassName, missingBracketSizeEx.BracketSize.Key, missingBracketSizeEx.BracketSize.Size);

                    await InsertTBracketSizeToDataBaseAsync(bracketSize.Value);

                    logger.LogInformation("{Component} Bracket size {BracketSizeId} with size {Size} successfully added to database",
                        SeederClassName, bracketSize.Value.Key, bracketSize.Value.Size);
                }
                else if (ex is IncorrectDataOfTBracketSizeInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfTBracketSizeInDataBase;
                    logger.LogWarning("{Component} Bracket size {BracketSizeId} with size {Size} has incorrect data in database. Updating bracket size",
                        SeederClassName, incorrectDataEx.BracketSize.Key, incorrectDataEx.BracketSize.Size);

                    await UpdateTBracketSizeInDataBaseAsync(bracketSize.Value);

                    logger.LogInformation("{Component} Bracket size {BracketSizeId} with size {Size} successfully updated in database",
                        SeederClassName, bracketSize.Value.Key, bracketSize.Value.Size);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of bracket sizes to database", SeederClassName);
    }

    #endregion

    #region Internal methods

    internal static BracketSize GetTBracketSizeByKey(TBracketSizeKeys bracketSizeKey)
    {
        if (!TBracketSizes.ContainsKey(bracketSizeKey))
        {
            throw new KeyNotFoundException($"Bracket size key {bracketSizeKey} not found in TBracketSizes dictionary");
        }
        return TBracketSizes[bracketSizeKey];
    }

    internal static void InsertTBracketSizesToDataBase()
    {
        foreach (KeyValuePair<TBracketSizeKeys, BracketSize> bracketSize in TBracketSizes)
        {
            InsertTBracketSizeToDataBase(bracketSize.Value);
        }
    }

    internal static async Task InsertTBracketSizesToDataBaseAsync()
    {
        foreach (KeyValuePair<TBracketSizeKeys, BracketSize> bracketSize in TBracketSizes)
        {
            await InsertTBracketSizeToDataBaseAsync(bracketSize.Value);
        }
    }

    internal static void CheckTBracketSizesToDataBase()
    {
        foreach (KeyValuePair<TBracketSizeKeys, BracketSize> bracketSize in TBracketSizes)
        {
            CheckTBracketSizeToDataBase(bracketSize.Value);
        }
    }

    internal static async Task CheckTBracketSizesToDataBaseAsync()
    {
        foreach (KeyValuePair<TBracketSizeKeys, BracketSize> bracketSize in TBracketSizes)
        {
            await CheckTBracketSizeToDataBaseAsync(bracketSize.Value);
        }
    }

    #endregion

    #region Private methods

    private static void CheckTBracketSizeToDataBase(BracketSize bracketSize)
    {
        if (TBracketSize.Exists(new TBracketSizePrimaryKey(bracketSize.Key)))
        {
            TBracketSize tBracketSizeFromDataBase = TBracketSize.SelectOne(new TBracketSizePrimaryKey(bracketSize.Key))!;

            if (tBracketSizeFromDataBase.Size != bracketSize.Size)
            {
                throw new IncorrectDataOfTBracketSizeInDataBase(bracketSize);
            }
        }
        else
        {
            throw new NonExistsTBracketSizeInDataBase(bracketSize);
        }
    }

    private static async Task CheckTBracketSizeToDataBaseAsync(BracketSize bracketSize)
    {
        if (await TBracketSize.ExistsAsync(new TBracketSizePrimaryKey(bracketSize.Key)))
        {
            TBracketSize tBracketSizeFromDataBase = (await TBracketSize.SelectOneAsync(new TBracketSizePrimaryKey(bracketSize.Key)))!;

            if (tBracketSizeFromDataBase.Size != bracketSize.Size)
            {
                throw new IncorrectDataOfTBracketSizeInDataBase(bracketSize);
            }
        }
        else
        {
            throw new NonExistsTBracketSizeInDataBase(bracketSize);
        }
    }

    private static void InsertTBracketSizeToDataBase(BracketSize bracketSize)
    {
        var tBracketSize = ConvertToTBracketSize(bracketSize);
        tBracketSize.Insert();
    }

    private static async Task InsertTBracketSizeToDataBaseAsync(BracketSize bracketSize)
    {
        var tBracketSize = ConvertToTBracketSize(bracketSize);
        await tBracketSize.InsertAsync();
    }

    private static void UpdateTBracketSizeInDataBase(BracketSize bracketSize)
    {
        var tBracketSize = TBracketSize.SelectOne(new TBracketSizePrimaryKey(bracketSize.Key))!;
        tBracketSize.Size = bracketSize.Size;
        tBracketSize.LastUpdatedBy = SeederClassName;
        tBracketSize.Update();
    }

    private static async Task UpdateTBracketSizeInDataBaseAsync(BracketSize bracketSize)
    {
        var tBracketSize = (await TBracketSize.SelectOneAsync(new TBracketSizePrimaryKey(bracketSize.Key)))!;
        tBracketSize.Size = bracketSize.Size;
        tBracketSize.LastUpdatedBy = SeederClassName;
        await tBracketSize.UpdateAsync();
    }

    private static TBracketSize ConvertToTBracketSize(BracketSize bracketSize)
    {
        return new TBracketSize()
        {
            Key = bracketSize.Key,
            Size = bracketSize.Size,
            DateCreated = DateTime.UtcNow,
            CreatedBy = SeederClassName,
            LastUpdatedBy = SeederClassName,
            Source = "System"
        };
    }

    #endregion

    #region Nested types

    internal class BracketSize
    {
        public int Size { get; private set; }
        public Guid Key { get; private set; }

        public BracketSize(int size, Guid key)
        {
            if (size <= 0)
                throw new ArgumentException("Bracket size must be greater than 0", nameof(size));
            if (key == Guid.Empty)
                throw new ArgumentException("Bracket size key cannot be empty", nameof(key));

            Size = size;
            Key = key;
        }
    }

    internal class NonExistsTBracketSizeInDataBase : Exception
    {
        internal BracketSize BracketSize;

        internal NonExistsTBracketSizeInDataBase(BracketSize bracketSize) :
            base($"Bracket size {bracketSize.Key} with size {bracketSize.Size} does not exist in database")
        {
            BracketSize = bracketSize;
        }
    }

    internal class IncorrectDataOfTBracketSizeInDataBase : Exception
    {
        internal BracketSize BracketSize;

        internal IncorrectDataOfTBracketSizeInDataBase(BracketSize bracketSize) :
            base($"Bracket size {bracketSize.Key} with size {bracketSize.Size} exists in database but has incorrect data")
        {
            BracketSize = bracketSize;
        }
    }

    #endregion
}