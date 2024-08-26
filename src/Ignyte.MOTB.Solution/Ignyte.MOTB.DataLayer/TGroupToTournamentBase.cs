//
// Class	:	TGroupToTournamentBase.cs
// Author	:  	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
// Date		:	8/12/2024 2:32:27 PM
//

using System.Data;
using System.Data.Common;

namespace Ignyte.MOTB.DataLayer
{

    /// <summary>
    /// Class for the properties of the object
    /// </summary>
    public partial class TGroupToTournamentFields
    {
        public const string Key = "Key";
        public const string TGroupKey = "TGroupKey";
        public const string TTournamentKey = "TTournamentKey";
        public const string TGameTypeKey = "TGameTypeKey";
        public const string TMessageBoard = "TMessageBoard";
        public const string MaxEntriesPerPlayer = "MaxEntriesPerPlayer";
        public const string IncludesPrizePool = "IncludesPrizePool";
        public const string EntryPaymentMethod = "EntryPaymentMethod";
        public const string EntryPrice = "EntryPrice";
        public const string TStamp = "TStamp";
        public const string DateCreated = "DateCreated";
        public const string CreatedBy = "CreatedBy";
        public const string LastUpdatedBy = "LastUpdatedBy";
        public const string Source = "Source";
    }

    /// <summary>
    /// Data access class for the "TGroupToTournament" table.
    /// </summary>
    [Serializable]
    public class TGroupToTournamentBase
    {

        #region Class Level Variables

        private DatabaseHelper? _databaseHelper = null;

        private Guid? _key = null;
        private Guid _tGroupKey = Guid.Empty;
        private Guid _tTournamentKey = Guid.Empty;
        private Guid _tGameTypeKey = Guid.Empty;
        private Guid _tMessageBoard = Guid.Empty;
        private int? _maxEntriesPerPlayer = 1;
        private bool? _includesPrizePool = false;
        private string? _entryPaymentMethod = "";
        private decimal _entryPrice = 0.0M;
        private DateTime? _tStamp = null;
        private DateTime? _dateCreated = null;
        private string? _createdBy = null;
        private string? _lastUpdatedBy = null;
        private string? _source = null;

        private TFantasyEntries? _tFantasyEntriesTGroupToTournamentKey = null;
        private TTraditionalEntries? _tTraditionalEntriesTGroupToTournamentKey = null;

        #endregion

        #region DatabaseHelper Properties

        public static int CommandTimeOut
        {
            get; set;
        }

        #endregion

        #region Constants

        #endregion

        #region Constructors / Destructors

        /// <summary>
        /// Class Constructor
        ///</summary>
        public TGroupToTournamentBase(DatabaseHelper? databaseHelper = null)
        {
            _databaseHelper = databaseHelper;
        }

        #endregion

        #region Properties


        /// <summary>
        /// Returns the identifier of the persistent object. If null, the database will use the default value.
        /// </summary>
        public Guid? Key
        {
            get
            {
                return _key;
            }
            set
            {

                _key = value;
            }
        }



        /// <summary>
        /// The foreign key connected with another persistent object. Mandatory.
        /// </summary>
        public Guid TGroupKey
        {
            get
            {
                return _tGroupKey;
            }
            set
            {

                _tGroupKey = value;
            }
        }



        /// <summary>
        /// The foreign key connected with another persistent object. Mandatory.
        /// </summary>
        public Guid TTournamentKey
        {
            get
            {
                return _tTournamentKey;
            }
            set
            {

                _tTournamentKey = value;
            }
        }



        /// <summary>
        /// The foreign key connected with another persistent object. Mandatory.
        /// </summary>
        public Guid TGameTypeKey
        {
            get
            {
                return _tGameTypeKey;
            }
            set
            {

                _tGameTypeKey = value;
            }
        }



        /// <summary>
        /// The foreign key connected with another persistent object. Mandatory.
        /// </summary>
        public Guid TMessageBoard
        {
            get
            {
                return _tMessageBoard;
            }
            set
            {

                _tMessageBoard = value;
            }
        }



        /// <summary>
        /// This property is mapped to the "MaxEntriesPerPlayer" field.  If null, the database will use the default value.
        /// </summary>
        public int? MaxEntriesPerPlayer
        {
            get
            {
                return _maxEntriesPerPlayer;
            }
            set
            {

                _maxEntriesPerPlayer = value;
            }
        }



        /// <summary>
        /// This property is mapped to the "IncludesPrizePool" field.  If null, the database will use the default value.
        /// </summary>
        public bool? IncludesPrizePool
        {
            get
            {
                return _includesPrizePool;
            }
            set
            {

                _includesPrizePool = value;
            }
        }



        /// <summary>
        /// This property is mapped to the "EntryPaymentMethod" field. Length must be between 0 and 50 characters. If null, the database will use the default value.
        /// </summary>
        public string? EntryPaymentMethod
        {
            get
            {
                if (_entryPaymentMethod is null) return _entryPaymentMethod;
                return _entryPaymentMethod.Trim();
            }
            set
            {
                if (value is null)
                    _entryPaymentMethod = value;


                if (value is not null && value.Length > 50)
                    throw new ArgumentException("EntryPaymentMethod length must be between 0 and 50 characters.");

                if (value is not null)
                {
                    _entryPaymentMethod = value.Trim();
                }
            }
        }



        /// <summary>
        /// This property is mapped to the "EntryPrice" field.  Mandatory.
        /// </summary>
        public decimal EntryPrice
        {
            get
            {
                return _entryPrice;
            }
            set
            {

                _entryPrice = value;
            }
        }



        /// <summary>
        /// This property is mapped to the "TStamp" field.  If null, the database will use the default value.
        /// </summary>
        public DateTime? TStamp
        {
            get
            {
                return _tStamp;
            }
            set
            {

                _tStamp = value;
            }
        }



        /// <summary>
        /// This property is mapped to the "DateCreated" field.  If null, the database will use the default value.
        /// </summary>
        public DateTime? DateCreated
        {
            get
            {
                return _dateCreated;
            }
            set
            {

                _dateCreated = value;
            }
        }



        /// <summary>
        /// This property is mapped to the "CreatedBy" field. Length must be between 0 and 50 characters. If null, the database will use the default value.
        /// </summary>
        public string? CreatedBy
        {
            get
            {
                if (_createdBy is null) return _createdBy;
                return _createdBy.Trim();
            }
            set
            {
                if (value is null)
                    _createdBy = value;


                if (value is not null && value.Length > 50)
                    throw new ArgumentException("CreatedBy length must be between 0 and 50 characters.");

                if (value is not null)
                {
                    _createdBy = value.Trim();
                }
            }
        }



        /// <summary>
        /// This property is mapped to the "LastUpdatedBy" field. Length must be between 0 and 50 characters. If null, the database will use the default value.
        /// </summary>
        public string? LastUpdatedBy
        {
            get
            {
                if (_lastUpdatedBy is null) return _lastUpdatedBy;
                return _lastUpdatedBy.Trim();
            }
            set
            {
                if (value is null)
                    _lastUpdatedBy = value;


                if (value is not null && value.Length > 50)
                    throw new ArgumentException("LastUpdatedBy length must be between 0 and 50 characters.");

                if (value is not null)
                {
                    _lastUpdatedBy = value.Trim();
                }
            }
        }



        /// <summary>
        /// This property is mapped to the "Source" field. Length must be between 0 and 50 characters. If null, the database will use the default value.
        /// </summary>
        public string? Source
        {
            get
            {
                if (_source is null) return _source;
                return _source.Trim();
            }
            set
            {
                if (value is null)
                    _source = value;


                if (value is not null && value.Length > 50)
                    throw new ArgumentException("Source length must be between 0 and 50 characters.");

                if (value is not null)
                {
                    _source = value.Trim();
                }
            }
        }


        /// <summary>
        /// Provides access to the related table 'TFantasyEntry'
        /// </summary>
        public TFantasyEntries? TFantasyEntriesUsingTGroupToTournamentKey
        {
            get
            {
                if (_tFantasyEntriesTGroupToTournamentKey is null && Key is not null)
                {
                    _tFantasyEntriesTGroupToTournamentKey = new TFantasyEntries();
                    _tFantasyEntriesTGroupToTournamentKey = TFantasyEntry.SelectAllByForeignKeyTGroupToTournamentKey(new TGroupToTournamentPrimaryKey(Key), _databaseHelper);
                }
                return _tFantasyEntriesTGroupToTournamentKey;
            }
            set
            {
                _tFantasyEntriesTGroupToTournamentKey = value;
            }
        }

        /// <summary>
        /// Provides access to the related table 'TTraditionalEntry'
        /// </summary>
        public TTraditionalEntries? TTraditionalEntriesUsingTGroupToTournamentKey
        {
            get
            {
                if (_tTraditionalEntriesTGroupToTournamentKey is null && Key is not null)
                {
                    _tTraditionalEntriesTGroupToTournamentKey = new TTraditionalEntries();
                    _tTraditionalEntriesTGroupToTournamentKey = TTraditionalEntry.SelectAllByForeignKeyTGroupToTournamentKey(new TGroupToTournamentPrimaryKey(Key), _databaseHelper);
                }
                return _tTraditionalEntriesTGroupToTournamentKey;
            }
            set
            {
                _tTraditionalEntriesTGroupToTournamentKey = value;
            }
        }
        //This property is related to the table name that exist in database
        public static string TableName
        {
            get
            {
                return "TGroupToTournament";
            }
        }


        #endregion

        #region Methods (Public)

        /// <summary>
        /// This method will insert one new row into the database using the property Information
        /// </summary>
        /// <param name="getBackValues" type="bool">Should re-populate values returned from database.</param>
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public virtual bool Insert(bool getBackValues = false)
        {

            bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            PopulateDatabaseHelperParameters(dh);

            try
            {
                if (!getBackValues && !dh.ShouldUseBackupServer)
                {
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_Insert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_Insert");
                    dr = executionResult.Result!;
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                    if (dr.Read())
                    {
                        PopulateObjectFromReader(this, dr);
                    }
                    dr.Close();
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (wasExecutionSuccessful && dh.ShouldUseBackupServer && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TGroupToTournament_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }

            }
            catch
            {
                if (dr is not null && !dr.IsClosed)
                {
                    dr.Close();
                }
                throw;
            }
            finally
            {
                dh.Dispose();
            }

            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously insert one new row into the database using the property Information
        /// </summary>
        /// <param name="getBackValues" type="bool">Should re-populate values returned from database.</param>
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public virtual async Task<bool> InsertAsync(bool getBackValues = false)
        {

            bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            PopulateDatabaseHelperParameters(dh);

            try
            {
                if (!getBackValues && !dh.ShouldUseBackupServer)
                {
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_Insert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server 
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_Insert");
                    dr = executionResult.Result!;
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                    if (dr.Read())
                    {
                        PopulateObjectFromReader(this, dr);
                    }
                    dr.Close();
                }

                if (wasExecutionSuccessful && dh.ShouldUseBackupServer && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroupToTournament_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }

            }
            catch
            {
                if (dr is not null && !dr.IsClosed)
                {
                    dr.Close();
                }
                throw;
            }
            finally
            {
                dh.Dispose();
            }

            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will Update one new row into the database using the property Information
        /// </summary>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public virtual bool Update()
        {

            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            PopulateDatabaseHelperParameters(dh);
            try
            {
                //Try Primary Server
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TGroupToTournament_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously Update one new row into the database using the property Information
        /// </summary>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public virtual async Task<bool> UpdateAsync()
        {

            bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            PopulateDatabaseHelperParameters(dh);
            try
            {
                //Try Primary Server
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroupToTournament_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                if (dr is not null && !dr.IsClosed)
                {
                    dr.Close();
                }
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will insert/update one new row into the database using the property Information
        /// </summary>
        /// 
        /// <param name="getBackValues" type="bool">Should re-populate values returned from database.</param>
        /// 
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM		Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public virtual bool Upsert(bool getBackValues = false)
        {
            bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            PopulateDatabaseHelperParameters(dh);

            try
            {
                if (!getBackValues && !dh.ShouldUseBackupServer)
                {
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_Upsert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_Upsert");
                    dr = executionResult.Result!;
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                    if (dr.Read())
                    {
                        PopulateObjectFromReader(this, dr);
                    }
                    dr.Close();
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (wasExecutionSuccessful && dh.ShouldUseBackupServer && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TGroupToTournament_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }

            }
            catch
            {
                if (dr is not null && !dr.IsClosed)
                {
                    dr.Close();
                }
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously insert/update one new row into the database using the property Information
        /// </summary>
        /// 
        /// <param name="getBackValues" type="bool">Should re-populate values returned from database.</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM		Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public virtual async Task<bool> UpsertAsync(bool getBackValues = false)
        {
            bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            PopulateDatabaseHelperParameters(dh);

            try
            {
                if (!getBackValues && !dh.ShouldUseBackupServer)
                {
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_Upsert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server 
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_Upsert");
                    dr = executionResult.Result!;
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                    if (dr.Read())
                    {
                        PopulateObjectFromReader(this, dr);
                    }
                    dr.Close();
                }

                if (wasExecutionSuccessful && dh.ShouldUseBackupServer && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroupToTournament_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }

            }
            catch
            {
                if (dr is not null && !dr.IsClosed)
                {
                    dr.Close();
                }
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will Delete one row from the database using the property Information
        /// </summary>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public virtual bool Delete()
        {

            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            // Pass the value of '_key' as parameter 'Key' of the stored procedure.
            if (_key is not null)
                dh.AddParameter("@Key", _key);
            else
                dh.AddParameter("@Key", DBNull.Value);
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TGroupToTournament_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously Delete one row from the database using the property Information
        /// </summary>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public virtual async Task<bool> DeleteAsync()
        {

            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            // Pass the value of '_key' as parameter 'Key' of the stored procedure.
            if (_key is not null)
                dh.AddParameter("@Key", _key);
            else
                dh.AddParameter("@Key", DBNull.Value);
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroupToTournament_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will Delete one row from the database using the primary key information
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool Delete(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TGroupToTournament_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously Delete one row from the database using the primary key information
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteAsync(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroupToTournament_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will Delete row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="TGroupToTournamentFields">Field of the class TGroupToTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool DeleteByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Field", field);
            dh.AddParameter("@Value", fieldValue);
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TGroupToTournament_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously Delete row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="TGroupToTournamentFields">Field of the class TGroupToTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Field", field);
            dh.AddParameter("@Value", fieldValue);
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroupToTournament_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will return an object representing the record matching the primary key information specified.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournament</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournament? SelectOne(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectbyPrimaryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                TGroupToTournament obj = new(databaseHelper);
                PopulateObjectFromReader(obj, dr);
                dr.Close();
                dh.Dispose();
                return obj;
            }
            else
            {
                dr.Close();
                dh.Dispose();
                return null;
            }

        }

        /// <summary>
        /// This method will asynchronously return an object representing the record matching the primary key information specified.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournament</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournament?> SelectOneAsync(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectbyPrimaryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                TGroupToTournament obj = new(databaseHelper);
                PopulateObjectFromReader(obj, dr);
                dr.Close();
                dh.Dispose();
                return obj;
            }
            else
            {
                dr.Close();
                dh.Dispose();
                return null;
            }

        }

        /// <summary>
        /// This method will return a list of objects representing all records in the table.
        /// </summary>
        ///
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>list of objects of class TGroupToTournament in the form of object of TGroupToTournaments </returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectAll(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAll");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupToTournaments list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously return a list of objects representing all records in the table.
        /// </summary>
        ///
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>list of objects of class TGroupToTournament in the form of object of TGroupToTournaments </returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectAllAsync(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAll");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupToTournaments list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// Deprecated. Use SelectByField(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TGroupToTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TGroupToTournament in the form of an object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {
            return SelectByField(field, fieldValue, null, TypeOperation.Equal, databaseHelper);

        }

        /// <summary>
        /// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TGroupToTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TGroupToTournament in the form of an object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {
            return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, databaseHelper);

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TGroupToTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TGroupToTournament in the form of an object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Field", field);
            dh.AddParameter("@Value", fieldValue);
            if (fieldValue2 is not null)
                dh.AddParameter("@Value2", fieldValue2);
            else
                dh.AddParameter("@Value2", DBNull.Value);
            dh.AddParameter("@Operation", OperationCollection.Operation[(int)typeOperation]);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectByField");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupToTournaments list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TGroupToTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TGroupToTournament in the form of an object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Field", field);
            dh.AddParameter("@Value", fieldValue);
            if (fieldValue2 is not null)
                dh.AddParameter("@Value2", fieldValue2);
            else
                dh.AddParameter("@Value2", DBNull.Value);
            dh.AddParameter("@Operation", OperationCollection.Operation[(int)typeOperation]);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectByField");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupToTournaments list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will return a list of objects representing the specified number of entries from the specified record number in the table.
        /// </summary>
        ///
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The method to sort the field on.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>list of objects of class TGroupToTournament in the form of object of TGroupToTournaments </returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupToTournaments list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously return a list of objects representing the specified number of entries from the specified record number in the table.
        /// </summary>
        ///
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The method to sort the field on.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>list of objects of class TGroupToTournament in the form of object of TGroupToTournaments </returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupToTournaments list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will return a list of objects representing the specified number of entries from the specified record number in the table 
        /// using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TGroupToTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="orderByStatement" type="string">The field value to number.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TGroupToTournament in the form of an object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Field", field);
            dh.AddParameter("@Value", fieldValue);
            if (fieldValue2 is not null)
                dh.AddParameter("@Value2", fieldValue2);
            else
                dh.AddParameter("@Value2", DBNull.Value);
            dh.AddParameter("@Operation", OperationCollection.Operation[(int)typeOperation]);
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectByFieldPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupToTournaments list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously return a list of objects representing the specified number of entries from the specified record number in the table 
        /// using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TGroupToTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="orderByStatement" type="string">The field value to number.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TGroupToTournament in the form of an object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Field", field);
            dh.AddParameter("@Value", fieldValue);
            if (fieldValue2 is not null)
                dh.AddParameter("@Value2", fieldValue2);
            else
                dh.AddParameter("@Value2", DBNull.Value);
            dh.AddParameter("@Operation", OperationCollection.Operation[(int)typeOperation]);
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectByFieldPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupToTournaments list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will return a count all records in the table.
        /// </summary>
        ///
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>count records</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static int SelectAllCount(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_SelectAllCount");
            object? obj = executionResult.Result;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            dh.Dispose();
            try
            {
                return Convert.ToInt32(obj);
            }
            catch
            {
                return 0;
            }

        }

        /// <summary>
        /// This method will asynchronously return a count all records in the table.
        /// </summary>
        ///
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>count records</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<int> SelectAllCountAsync(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_SelectAllCount");
            object? obj = executionResult.Result;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            dh.Dispose();

            try
            {
                return Convert.ToInt32(obj);
            }
            catch
            {
                return 0;
            }

        }

        /// <summary>
        /// This method will check if a row exists in the table using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="TGroupToTournamentFields">Field of the class TGroupToTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool ExistsByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {

            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Field", field);
            dh.AddParameter("@Value", fieldValue);
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_ExistsByField");
            object? obj = executionResult.Result;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            dh.Dispose();

            try
            {
                return Convert.ToBoolean(obj);
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// This method will asynchronously check if a row exists in the table using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="TGroupToTournamentFields">Field of the class TGroupToTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> ExistsByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Field", field);
            dh.AddParameter("@Value", fieldValue);
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);


            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_ExistsByField");
            object? obj = executionResult.Result;
            bool wasExecutionSuccessful = executionResult.WasSuccessful;
            dh.Dispose();

            try
            {
                return Convert.ToBoolean(obj);
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// This method will check if a row exists in the table using the value of the primary key
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool Exists(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                if (nvc[nvcKey] is null)
                    dh.AddParameter("@" + nvcKey, DBNull.Value);
                else
                    dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_ExistsByPrimaryKey");
            object? obj = executionResult.Result;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            dh.Dispose();

            try
            {
                return Convert.ToBoolean(obj);
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// This method will asynchronously check if a row exists in the table using the value of the primary key
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> ExistsAsync(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                if (nvc[nvcKey] is null)
                    dh.AddParameter("@" + nvcKey, DBNull.Value);
                else
                    dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_ExistsByPrimaryKey");
            object? obj = executionResult.Result;
            bool wasExecutionSuccessful = executionResult.WasSuccessful;
            dh.Dispose();

            try
            {
                return Convert.ToBoolean(obj);
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournament</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournament? SelectOneWithTFantasyEntriesUsingTGroupToTournamentKey(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournament? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectOneWithTFantasyEntriesUsingTGroupToTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TGroupToTournament(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TFantasyEntriesUsingTGroupToTournamentKey = TFantasyEntry.PopulateObjectsFromReader(dr, databaseHelper);
            }
            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will asynchronously get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournament</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournament?> SelectOneWithTFantasyEntriesUsingTGroupToTournamentKeyAsync(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournament? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectOneWithTFantasyEntriesUsingTGroupToTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TGroupToTournament(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TFantasyEntriesUsingTGroupToTournamentKey = TFantasyEntry.PopulateObjectsFromReader(dr, databaseHelper);
            }
            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournament</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournament? SelectOneWithTTraditionalEntriesUsingTGroupToTournamentKey(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournament? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectOneWithTTraditionalEntriesUsingTGroupToTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TGroupToTournament(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TTraditionalEntriesUsingTGroupToTournamentKey = TTraditionalEntry.PopulateObjectsFromReader(dr, databaseHelper);
            }
            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will asynchronously get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournament</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournament?> SelectOneWithTTraditionalEntriesUsingTGroupToTournamentKeyAsync(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournament? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectOneWithTTraditionalEntriesUsingTGroupToTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TGroupToTournament(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TTraditionalEntriesUsingTGroupToTournamentKey = TTraditionalEntry.PopulateObjectsFromReader(dr, databaseHelper);
            }
            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will select record based on the unique key value
        /// </summary>
        ///
        /// <param name="tGameTypeKey" type="Guid?">tGameTypeKey</param>
        /// <param name="tGroupKey" type="Guid?">tGroupKey</param>
        /// <param name="tTournamentKey" type="Guid?">tTournamentKey</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of class TGroupToTournament</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournament? SelectOneByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey(Guid? tGameTypeKey, Guid? tGroupKey, Guid? tTournamentKey, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'tGameTypeKey' as parameter 'TGameTypeKey' of the stored procedure.
            dh.AddParameter("@TGameTypeKey", tGameTypeKey);

            // Pass the value of 'tGroupKey' as parameter 'TGroupKey' of the stored procedure.
            dh.AddParameter("@TGroupKey", tGroupKey);

            // Pass the value of 'tTournamentKey' as parameter 'TTournamentKey' of the stored procedure.
            dh.AddParameter("@TTournamentKey", tTournamentKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupToTournament obj = new(databaseHelper);
            if (dr.Read())
            {
                PopulateObjectFromReader(obj, dr);
                dr.Close();
                //close connection
                dh.Dispose();
                return obj;
            }
            else
            {
                dr.Close();
                //close connection
                dh.Dispose();
                return null;
            }

        }

        /// <summary>
        /// This method will asynchronously select record based on the unique key value
        /// </summary>
        ///
        /// <param name="tGameTypeKey" type="Guid?">tGameTypeKey</param>
        /// <param name="tGroupKey" type="Guid?">tGroupKey</param>
        /// <param name="tTournamentKey" type="Guid?">tTournamentKey</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of class TGroupToTournament</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournament?> SelectOneByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKeyAsync(Guid? tGameTypeKey, Guid? tGroupKey, Guid? tTournamentKey, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'tGameTypeKey' as parameter 'TGameTypeKey' of the stored procedure.
            dh.AddParameter("@TGameTypeKey", tGameTypeKey);

            // Pass the value of 'tGroupKey' as parameter 'TGroupKey' of the stored procedure.
            dh.AddParameter("@TGroupKey", tGroupKey);

            // Pass the value of 'tTournamentKey' as parameter 'TTournamentKey' of the stored procedure.
            dh.AddParameter("@TTournamentKey", tTournamentKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupToTournament obj = new(databaseHelper);
            if (dr.Read())
            {
                PopulateObjectFromReader(obj, dr);
                dr.Close();
                //close connection
                dh.Dispose();
                return obj;
            }
            else
            {
                dr.Close();
                //close connection
                dh.Dispose();
                return null;
            }

        }

        /// <summary>
        /// This method will delete record based on the unique key value
        /// </summary>
        ///    
        /// <param name="tGameTypeKey" type="Guid?">tGameTypeKey</param>
        /// <param name="tGroupKey" type="Guid?">tGroupKey</param>
        /// <param name="tTournamentKey" type="Guid?">tTournamentKey</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Boolean flag to indicate success of execution (true).</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool DeleteOneByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey(Guid? tGameTypeKey, Guid? tGroupKey, Guid? tTournamentKey, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'tGameTypeKey' as parameter 'TGameTypeKey' of the stored procedure.
            dh.AddParameter("@TGameTypeKey", tGameTypeKey);

            // Pass the value of 'tGroupKey' as parameter 'TGroupKey' of the stored procedure.
            dh.AddParameter("@TGroupKey", tGroupKey);

            // Pass the value of 'tTournamentKey' as parameter 'TTournamentKey' of the stored procedure.
            dh.AddParameter("@TTournamentKey", tTournamentKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TGroupToTournament_DeleteByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey");
            wasExecutionSuccessful = executionResult.WasSuccessful;

            //close connection
            dh.Dispose();
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously delete record based on the unique key value
        /// </summary>
        ///    
        /// <param name="tGameTypeKey" type="Guid?">tGameTypeKey</param>
        /// <param name="tGroupKey" type="Guid?">tGroupKey</param>
        /// <param name="tTournamentKey" type="Guid?">tTournamentKey</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Boolean flag to indicate success of execution (true).</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteOneByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKeyAsync(Guid? tGameTypeKey, Guid? tGroupKey, Guid? tTournamentKey, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'tGameTypeKey' as parameter 'TGameTypeKey' of the stored procedure.
            dh.AddParameter("@TGameTypeKey", tGameTypeKey);

            // Pass the value of 'tGroupKey' as parameter 'TGroupKey' of the stored procedure.
            dh.AddParameter("@TGroupKey", tGroupKey);

            // Pass the value of 'tTournamentKey' as parameter 'TTournamentKey' of the stored procedure.
            dh.AddParameter("@TTournamentKey", tTournamentKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroupToTournament_DeleteByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey");
            wasExecutionSuccessful = executionResult.WasSuccessful;

            //close connection
            dh.Dispose();
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will insert/update one new row into the database using the property Information
        /// </summary>
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM		Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public bool UpsertUsingUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey(bool getBackValues = false)
        {
            bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;


            PopulateDatabaseHelperParameters(dh);

            try
            {
                //Try Primary Server 
                if (getBackValues || dh.ShouldUseBackupServer)
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_UpsertUsingUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey");
                    dr = executionResult.Result!;
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                    if (dr.Read())
                    {
                        PopulateObjectFromReader(this, dr);
                    }
                    dr.Close();
                }
                else
                {
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_UpsertUsingUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TGroupToTournament_UpsertUsingUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                if (dr is not null && !dr.IsClosed)
                {
                    dr.Close();
                }
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously insert/update one new row into the database using the property Information
        /// </summary>
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM		Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public async Task<bool> UpsertUsingUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKeyAsync(bool getBackValues = false)
        {
            bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;


            PopulateDatabaseHelperParameters(dh);
            try
            {
                //Try Primary Server 
                if (getBackValues || dh.ShouldUseBackupServer)
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_UpsertUsingUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey");
                    dr = executionResult.Result!;
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                    if (dr.Read())
                    {
                        PopulateObjectFromReader(this, dr);
                    }
                    dr.Close();
                }
                else
                {
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_UpsertUsingUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroupToTournament_UpsertUsingUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                if (dr is not null && !dr.IsClosed)
                {
                    dr.Close();
                }
                throw;
            }
            finally
            {
                dh.Dispose();
            }
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will check if a row exists in the table based on unique key value
        /// </summary>
        ///

        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool ExistsByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey(Guid? tGameTypeKey, Guid? tGroupKey, Guid? tTournamentKey, DatabaseHelper? databaseHelper = null)
        {

            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@TGameTypeKey", tGameTypeKey);

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@TGroupKey", tGroupKey);

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@TTournamentKey", tTournamentKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TGroupToTournament_ExistsByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey");
            object? obj = executionResult.Result;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            dh.Dispose();
            try
            {
                return Convert.ToBoolean(obj);
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// This method will asynchronously check if a row exists in the table using the value of the field specified
        /// </summary>
        ///

        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> ExistsByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKeyAsync(Guid? tGameTypeKey, Guid? tGroupKey, Guid? tTournamentKey, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@TGameTypeKey", tGameTypeKey);

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@TGroupKey", tGroupKey);

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@TTournamentKey", tTournamentKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TGroupToTournament_ExistsByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey");
            object? obj = executionResult.Result;
            bool wasExecutionSuccessful = executionResult.WasSuccessful;
            dh.Dispose();
            try
            {
                return Convert.ToBoolean(obj);
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectAllByForeignKeyTGameTypeKey(TGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllByForeignKeyTGameTypeKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TGroupToTournaments></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectAllByForeignKeyTGameTypeKeyAsync(TGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllByForeignKeyTGameTypeKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will count row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static int SelectAllCountByForeignKeyTGameTypeKey(TGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllCountByForeignKeyTGameTypeKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            int count = 0;
            using (DataTable dt = new())
            {
                dt.Load(dr);
                count = Convert.ToInt32(dt.Rows[0][0]);
            }
            dh.Dispose();
            return count;

        }

        /// <summary>
        /// This method will count row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TGroupToTournaments></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<int> SelectAllCountByForeignKeyTGameTypeKeyAsync(TGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllCountByForeignKeyTGameTypeKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            int count = 0;
            using (DataTable dt = new())
            {
                dt.Load(dr);
                count = Convert.ToInt32(dt.Rows[0][0]);
            }
            dh.Dispose();
            return count;

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectAllByForeignKeyTGameTypeKeyPaged(TGameTypePrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllByForeignKeyTGameTypeKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectAllByForeignKeyTGameTypeKeyPagedAsync(TGameTypePrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllByForeignKeyTGameTypeKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will delete row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGameTypePrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool DeleteAllByForeignKeyTGameTypeKey(TGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TGroupToTournament_DeleteAllByForeignKeyTGameTypeKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TGroupToTournament_DeleteAllByForeignKeyTGameTypeKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }

            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will delete row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGameTypePrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteAllByForeignKeyTGameTypeKeyAsync(TGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroupToTournament_DeleteAllByForeignKeyTGameTypeKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TGroupToTournament_DeleteAllByForeignKeyTGameTypeKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }

            return wasExecutionSuccessful;

        }



        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectAllByForeignKeyTGroupKey(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllByForeignKeyTGroupKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TGroupToTournaments></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectAllByForeignKeyTGroupKeyAsync(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllByForeignKeyTGroupKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will count row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static int SelectAllCountByForeignKeyTGroupKey(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllCountByForeignKeyTGroupKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            int count = 0;
            using (DataTable dt = new())
            {
                dt.Load(dr);
                count = Convert.ToInt32(dt.Rows[0][0]);
            }
            dh.Dispose();
            return count;

        }

        /// <summary>
        /// This method will count row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TGroupToTournaments></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<int> SelectAllCountByForeignKeyTGroupKeyAsync(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllCountByForeignKeyTGroupKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            int count = 0;
            using (DataTable dt = new())
            {
                dt.Load(dr);
                count = Convert.ToInt32(dt.Rows[0][0]);
            }
            dh.Dispose();
            return count;

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectAllByForeignKeyTGroupKeyPaged(TGroupPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllByForeignKeyTGroupKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectAllByForeignKeyTGroupKeyPagedAsync(TGroupPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllByForeignKeyTGroupKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will delete row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool DeleteAllByForeignKeyTGroupKey(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TGroupToTournament_DeleteAllByForeignKeyTGroupKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TGroupToTournament_DeleteAllByForeignKeyTGroupKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }

            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will delete row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteAllByForeignKeyTGroupKeyAsync(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroupToTournament_DeleteAllByForeignKeyTGroupKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TGroupToTournament_DeleteAllByForeignKeyTGroupKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }

            return wasExecutionSuccessful;

        }



        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectAllByForeignKeyTMessageBoard(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllByForeignKeyTMessageBoard");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TGroupToTournaments></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectAllByForeignKeyTMessageBoardAsync(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllByForeignKeyTMessageBoard");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will count row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static int SelectAllCountByForeignKeyTMessageBoard(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllCountByForeignKeyTMessageBoard");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            int count = 0;
            using (DataTable dt = new())
            {
                dt.Load(dr);
                count = Convert.ToInt32(dt.Rows[0][0]);
            }
            dh.Dispose();
            return count;

        }

        /// <summary>
        /// This method will count row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TGroupToTournaments></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<int> SelectAllCountByForeignKeyTMessageBoardAsync(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllCountByForeignKeyTMessageBoard");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            int count = 0;
            using (DataTable dt = new())
            {
                dt.Load(dr);
                count = Convert.ToInt32(dt.Rows[0][0]);
            }
            dh.Dispose();
            return count;

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectAllByForeignKeyTMessageBoardPaged(TMessageBoardPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllByForeignKeyTMessageBoardPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectAllByForeignKeyTMessageBoardPagedAsync(TMessageBoardPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllByForeignKeyTMessageBoardPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will delete row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool DeleteAllByForeignKeyTMessageBoard(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TGroupToTournament_DeleteAllByForeignKeyTMessageBoard");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TGroupToTournament_DeleteAllByForeignKeyTMessageBoard", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }

            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will delete row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteAllByForeignKeyTMessageBoardAsync(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroupToTournament_DeleteAllByForeignKeyTMessageBoard");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TGroupToTournament_DeleteAllByForeignKeyTMessageBoard", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }

            return wasExecutionSuccessful;

        }



        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectAllByForeignKeyTTournamentKey(TTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllByForeignKeyTTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TGroupToTournaments></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectAllByForeignKeyTTournamentKeyAsync(TTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllByForeignKeyTTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will count row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static int SelectAllCountByForeignKeyTTournamentKey(TTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllCountByForeignKeyTTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            int count = 0;
            using (DataTable dt = new())
            {
                dt.Load(dr);
                count = Convert.ToInt32(dt.Rows[0][0]);
            }
            dh.Dispose();
            return count;

        }

        /// <summary>
        /// This method will count row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TGroupToTournaments></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<int> SelectAllCountByForeignKeyTTournamentKeyAsync(TTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllCountByForeignKeyTTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            int count = 0;
            using (DataTable dt = new())
            {
                dt.Load(dr);
                count = Convert.ToInt32(dt.Rows[0][0]);
            }
            dh.Dispose();
            return count;

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments SelectAllByForeignKeyTTournamentKeyPaged(TTournamentPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TGroupToTournament_SelectAllByForeignKeyTTournamentKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupToTournaments> SelectAllByForeignKeyTTournamentKeyPagedAsync(TTournamentPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TGroupToTournaments? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }
            dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TGroupToTournament_SelectAllByForeignKeyTTournamentKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TGroupToTournaments();
            obj = TGroupToTournament.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will delete row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TTournamentPrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool DeleteAllByForeignKeyTTournamentKey(TTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TGroupToTournament_DeleteAllByForeignKeyTTournamentKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TGroupToTournament_DeleteAllByForeignKeyTTournamentKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }

            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will delete row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TTournamentPrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteAllByForeignKeyTTournamentKeyAsync(TTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroupToTournament_DeleteAllByForeignKeyTTournamentKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TGroupToTournament_DeleteAllByForeignKeyTTournamentKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
                    }
                    catch (Exception ex)
                    {
                        dh.ProcessException(ex, false);
                    }
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                dh.Dispose();
            }

            return wasExecutionSuccessful;

        }

        #endregion

        #region Methods (Private)

        /// <summary>
        /// Populates the fields of a single objects from the columns found in an open reader.
        /// </summary>
        /// <param name="obj" type="TGroupToTournament">Object of TGroupToTournament to populate</param>
        /// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static void PopulateObjectFromReader(TGroupToTournamentBase obj, IDataReader rdr)
        {

            obj.Key = rdr.GetGuid(rdr.GetOrdinal(TGroupToTournamentFields.Key));
            obj.TGroupKey = rdr.GetGuid(rdr.GetOrdinal(TGroupToTournamentFields.TGroupKey));
            obj.TTournamentKey = rdr.GetGuid(rdr.GetOrdinal(TGroupToTournamentFields.TTournamentKey));
            obj.TGameTypeKey = rdr.GetGuid(rdr.GetOrdinal(TGroupToTournamentFields.TGameTypeKey));
            obj.TMessageBoard = rdr.GetGuid(rdr.GetOrdinal(TGroupToTournamentFields.TMessageBoard));
            obj.MaxEntriesPerPlayer = rdr.GetInt32(rdr.GetOrdinal(TGroupToTournamentFields.MaxEntriesPerPlayer));
            obj.IncludesPrizePool = rdr.GetBoolean(rdr.GetOrdinal(TGroupToTournamentFields.IncludesPrizePool));
            obj.EntryPaymentMethod = rdr.GetString(rdr.GetOrdinal(TGroupToTournamentFields.EntryPaymentMethod));
            obj.EntryPrice = rdr.GetDecimal(rdr.GetOrdinal(TGroupToTournamentFields.EntryPrice));
            obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(TGroupToTournamentFields.TStamp));
            obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(TGroupToTournamentFields.DateCreated));
            obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(TGroupToTournamentFields.CreatedBy));
            if (!rdr.IsDBNull(rdr.GetOrdinal(TGroupToTournamentFields.LastUpdatedBy)))
            {
                obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(TGroupToTournamentFields.LastUpdatedBy));
            }

            obj.Source = rdr.GetString(rdr.GetOrdinal(TGroupToTournamentFields.Source));

        }

        /// <summary>
        /// Populates the fields for multiple objects from the columns found in an open reader.
        /// </summary>
        ///
        /// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupToTournaments PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
        {
            TGroupToTournaments list = new();

            while (rdr.Read())
            {
                TGroupToTournament obj = new(databaseHelper);
                PopulateObjectFromReader(obj, rdr);
                list.Add(obj);
            }
            return list;

        }

        /// <summary>
        /// Populates the fields for multiple objects from the columns found in an open reader.
        /// </summary>
        ///
        /// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of TGroupToTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        internal static TGroupToTournaments PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper)
        {

            TGroupToTournaments list = new();

            if (rdr.Read())
            {
                TGroupToTournament obj = new(databaseHelper);
                PopulateObjectFromReader(obj, rdr);
                list.Add(obj);
                while (rdr.Read())
                {
                    obj = new TGroupToTournament(databaseHelper);
                    PopulateObjectFromReader(obj, rdr);
                    list.Add(obj);
                }
                //dh.Dispose();
                return list;
            }
            else
            {
                //dh.Dispose();
                return list;
            }

        }

        /// <summary>
        /// Populates the parameters for the TGroupToTournament table stored procedures.
        /// </summary>
        ///
        /// <param name="dh" type="DatabaseHelper">DatabaseHelper to populate parameters on</param>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        internal void PopulateDatabaseHelperParameters(DatabaseHelper dh)
        {
            // Pass the value of '_key' as parameter 'Key' of the stored procedure.
            if (_key is not null)
                dh.AddParameter("@Key", _key);
            else
                dh.AddParameter("@Key", DBNull.Value);

            // Pass the value of '_tGroupKey' as parameter 'TGroupKey' of the stored procedure.
            dh.AddParameter("@TGroupKey", _tGroupKey);

            // Pass the value of '_tTournamentKey' as parameter 'TTournamentKey' of the stored procedure.
            dh.AddParameter("@TTournamentKey", _tTournamentKey);

            // Pass the value of '_tGameTypeKey' as parameter 'TGameTypeKey' of the stored procedure.
            dh.AddParameter("@TGameTypeKey", _tGameTypeKey);

            // Pass the value of '_tMessageBoard' as parameter 'TMessageBoard' of the stored procedure.
            dh.AddParameter("@TMessageBoard", _tMessageBoard);

            // Pass the value of '_maxEntriesPerPlayer' as parameter 'MaxEntriesPerPlayer' of the stored procedure.
            if (_maxEntriesPerPlayer is not null)
                dh.AddParameter("@MaxEntriesPerPlayer", _maxEntriesPerPlayer);
            else
                dh.AddParameter("@MaxEntriesPerPlayer", DBNull.Value);

            // Pass the value of '_includesPrizePool' as parameter 'IncludesPrizePool' of the stored procedure.
            if (_includesPrizePool is not null)
                dh.AddParameter("@IncludesPrizePool", _includesPrizePool);
            else
                dh.AddParameter("@IncludesPrizePool", DBNull.Value);

            // Pass the value of '_entryPaymentMethod' as parameter 'EntryPaymentMethod' of the stored procedure.
            if (_entryPaymentMethod is not null)
                dh.AddParameter("@EntryPaymentMethod", _entryPaymentMethod);
            else
                dh.AddParameter("@EntryPaymentMethod", DBNull.Value);

            // Pass the value of '_entryPrice' as parameter 'EntryPrice' of the stored procedure.
            dh.AddParameter("@EntryPrice", _entryPrice);

            // Pass the value of '_tStamp' as parameter 'TStamp' of the stored procedure.
            if (_tStamp is not null)
                dh.AddParameter("@TStamp", _tStamp);
            else
                dh.AddParameter("@TStamp", DBNull.Value);

            // Pass the value of '_dateCreated' as parameter 'DateCreated' of the stored procedure.
            if (_dateCreated is not null)
                dh.AddParameter("@DateCreated", _dateCreated);
            else
                dh.AddParameter("@DateCreated", DBNull.Value);

            // Pass the value of '_createdBy' as parameter 'CreatedBy' of the stored procedure.
            if (_createdBy is not null)
                dh.AddParameter("@CreatedBy", _createdBy);
            else
                dh.AddParameter("@CreatedBy", DBNull.Value);

            // Pass the value of '_lastUpdatedBy' as parameter 'LastUpdatedBy' of the stored procedure.
            if (_lastUpdatedBy is not null)
                dh.AddParameter("@LastUpdatedBy", _lastUpdatedBy);
            else
                dh.AddParameter("@LastUpdatedBy", DBNull.Value);

            // Pass the value of '_source' as parameter 'Source' of the stored procedure.
            if (_source is not null)
                dh.AddParameter("@Source", _source);
            else
                dh.AddParameter("@Source", DBNull.Value);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);


        }


        #endregion

    }
}
