//
// Class	:	TFantasyEntryBase.cs
// Author	:  	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
// Date		:	8/12/2024 2:32:26 PM
//

using System.Data;
using System.Data.Common;

namespace Ignyte.MOTB.DataLayer
{

    /// <summary>
    /// Class for the properties of the object
    /// </summary>
    public partial class TFantasyEntryFields
    {
        public const string Key = "Key";
        public const string TIdentityUserId = "TIdentityUserId";
        public const string TOfficialTournamentToGameTypeKey = "TOfficialTournamentToGameTypeKey";
        public const string TGroupToTournamentKey = "TGroupToTournamentKey";
        public const string Name = "Name";
        public const string DateTimeEntered = "DateTimeEntered";
        public const string DateTimeUpdated = "DateTimeUpdated";
        public const string TStamp = "TStamp";
        public const string DateCreated = "DateCreated";
        public const string CreatedBy = "CreatedBy";
        public const string LastUpdatedBy = "LastUpdatedBy";
        public const string Source = "Source";
    }

    /// <summary>
    /// Data access class for the "TFantasyEntry" table.
    /// </summary>
    [Serializable]
    public class TFantasyEntryBase
    {

        #region Class Level Variables

        private DatabaseHelper? _databaseHelper = null;

        private Guid? _key = null;
        private Guid _tIdentityUserId = Guid.Empty;
        private Guid? _tOfficialTournamentToGameTypeKey = null;
        private Guid? _tGroupToTournamentKey = null;
        private string _name = string.Empty;
        private DateTime _dateTimeEntered = DateTime.Now;
        private DateTime _dateTimeUpdated = DateTime.Now;
        private DateTime? _tStamp = null;
        private DateTime? _dateCreated = null;
        private string? _createdBy = null;
        private string? _lastUpdatedBy = null;
        private string? _source = null;

        private TFantasyDraftedTeams? _tFantasyDraftedTeamsTFantasyEntryKey = null;
        private TLeaderboardRecords? _tLeaderboardRecordsTFantasyEntryKey = null;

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
        public TFantasyEntryBase(DatabaseHelper? databaseHelper = null)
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
        public Guid TIdentityUserId
        {
            get
            {
                return _tIdentityUserId;
            }
            set
            {

                _tIdentityUserId = value;
            }
        }



        /// <summary>
        /// The foreign key connected with another persistent object. If null, the database will use the default value.
        /// </summary>
        public Guid? TOfficialTournamentToGameTypeKey
        {
            get
            {
                return _tOfficialTournamentToGameTypeKey;
            }
            set
            {

                _tOfficialTournamentToGameTypeKey = value;
            }
        }



        /// <summary>
        /// The foreign key connected with another persistent object. If null, the database will use the default value.
        /// </summary>
        public Guid? TGroupToTournamentKey
        {
            get
            {
                return _tGroupToTournamentKey;
            }
            set
            {

                _tGroupToTournamentKey = value;
            }
        }



        /// <summary>
        /// This property is mapped to the "Name" field. Length must be between 0 and 50 characters. Mandatory.
        /// </summary>
        public string Name
        {
            get
            {
                return _name.Trim();
            }
            set
            {

                if (value is null)
                    throw new ArgumentNullException("value", "Value is null.");

                if (value is not null && value.Length > 50)
                    throw new ArgumentException("Name length must be between 0 and 50 characters.");

                if (value is not null)
                {
                    _name = value.Trim();
                }
            }
        }



        /// <summary>
        /// This property is mapped to the "DateTimeEntered" field.  Mandatory.
        /// </summary>
        public DateTime DateTimeEntered
        {
            get
            {
                return _dateTimeEntered;
            }
            set
            {

                _dateTimeEntered = value;
            }
        }



        /// <summary>
        /// This property is mapped to the "DateTimeUpdated" field.  Mandatory.
        /// </summary>
        public DateTime DateTimeUpdated
        {
            get
            {
                return _dateTimeUpdated;
            }
            set
            {

                _dateTimeUpdated = value;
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
        /// Provides access to the related table 'TFantasyDraftedTeam'
        /// </summary>
        public TFantasyDraftedTeams? TFantasyDraftedTeamsUsingTFantasyEntryKey
        {
            get
            {
                if (_tFantasyDraftedTeamsTFantasyEntryKey is null && Key is not null)
                {
                    _tFantasyDraftedTeamsTFantasyEntryKey = new TFantasyDraftedTeams();
                    _tFantasyDraftedTeamsTFantasyEntryKey = TFantasyDraftedTeam.SelectAllByForeignKeyTFantasyEntryKey(new TFantasyEntryPrimaryKey(Key), _databaseHelper);
                }
                return _tFantasyDraftedTeamsTFantasyEntryKey;
            }
            set
            {
                _tFantasyDraftedTeamsTFantasyEntryKey = value;
            }
        }

        /// <summary>
        /// Provides access to the related table 'TLeaderboardRecord'
        /// </summary>
        public TLeaderboardRecords? TLeaderboardRecordsUsingTFantasyEntryKey
        {
            get
            {
                if (_tLeaderboardRecordsTFantasyEntryKey is null && Key is not null)
                {
                    _tLeaderboardRecordsTFantasyEntryKey = new TLeaderboardRecords();
                    _tLeaderboardRecordsTFantasyEntryKey = TLeaderboardRecord.SelectAllByForeignKeyTFantasyEntryKey(new TFantasyEntryPrimaryKey(Key), _databaseHelper);
                }
                return _tLeaderboardRecordsTFantasyEntryKey;
            }
            set
            {
                _tLeaderboardRecordsTFantasyEntryKey = value;
            }
        }
        //This property is related to the table name that exist in database
        public static string TableName
        {
            get
            {
                return "TFantasyEntry";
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
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TFantasyEntry_Insert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_Insert");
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

                        dh.ExecuteScalarOnBackupServer("gsp_TFantasyEntry_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TFantasyEntry_Insert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server 
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_Insert");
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

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TFantasyEntry_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TFantasyEntry_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TFantasyEntry_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TFantasyEntry_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TFantasyEntry_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// DLGenerator			08/12/2024 2:32:26 PM		Created function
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TFantasyEntry_Upsert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_Upsert");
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

                        dh.ExecuteScalarOnBackupServer("gsp_TFantasyEntry_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
        /// DLGenerator			08/12/2024 2:32:26 PM		Created function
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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TFantasyEntry_Upsert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server 
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_Upsert");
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

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TFantasyEntry_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TFantasyEntry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TFantasyEntry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TFantasyEntry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TFantasyEntry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool Delete(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TFantasyEntry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TFantasyEntry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteAsync(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TFantasyEntry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TFantasyEntry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="field" type="TFantasyEntryFields">Field of the class TFantasyEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TFantasyEntry_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TFantasyEntry_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="field" type="TFantasyEntryFields">Field of the class TFantasyEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TFantasyEntry_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TFantasyEntry_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntry</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntry? SelectOne(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectbyPrimaryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                TFantasyEntry obj = new(databaseHelper);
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
        /// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntry</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntry?> SelectOneAsync(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectbyPrimaryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                TFantasyEntry obj = new(databaseHelper);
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
        /// <returns>list of objects of class TFantasyEntry in the form of object of TFantasyEntries </returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectAll(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAll");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TFantasyEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TFantasyEntry in the form of object of TFantasyEntries </returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectAllAsync(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAll");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TFantasyEntries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// Deprecated. Use SelectByField(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TFantasyEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TFantasyEntry in the form of an object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {
            return SelectByField(field, fieldValue, null, TypeOperation.Equal, databaseHelper);

        }

        /// <summary>
        /// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TFantasyEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TFantasyEntry in the form of an object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {
            return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, databaseHelper);

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TFantasyEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TFantasyEntry in the form of an object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectByField");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TFantasyEntries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TFantasyEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TFantasyEntry in the form of an object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectByField");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TFantasyEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TFantasyEntry in the form of object of TFantasyEntries </returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAllPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TFantasyEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TFantasyEntry in the form of object of TFantasyEntries </returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAllPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TFantasyEntries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will return a list of objects representing the specified number of entries from the specified record number in the table 
        /// using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TFantasyEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="orderByStatement" type="string">The field value to number.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TFantasyEntry in the form of an object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectByFieldPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TFantasyEntries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously return a list of objects representing the specified number of entries from the specified record number in the table 
        /// using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TFantasyEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="orderByStatement" type="string">The field value to number.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TFantasyEntry in the form of an object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectByFieldPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TFantasyEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TFantasyEntry_SelectAllCount");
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
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TFantasyEntry_SelectAllCount");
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
        /// <param name="field" type="TFantasyEntryFields">Field of the class TFantasyEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TFantasyEntry_ExistsByField");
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
        /// <param name="field" type="TFantasyEntryFields">Field of the class TFantasyEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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


            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TFantasyEntry_ExistsByField");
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
        /// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool Exists(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TFantasyEntry_ExistsByPrimaryKey");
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
        /// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>True if succeeded</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> ExistsAsync(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TFantasyEntry_ExistsByPrimaryKey");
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
        /// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntry</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntry? SelectOneWithTFantasyDraftedTeamsUsingTFantasyEntryKey(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntry? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectOneWithTFantasyDraftedTeamsUsingTFantasyEntryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TFantasyEntry(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TFantasyDraftedTeamsUsingTFantasyEntryKey = TFantasyDraftedTeam.PopulateObjectsFromReader(dr, databaseHelper);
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
        /// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntry</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntry?> SelectOneWithTFantasyDraftedTeamsUsingTFantasyEntryKeyAsync(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntry? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectOneWithTFantasyDraftedTeamsUsingTFantasyEntryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TFantasyEntry(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TFantasyDraftedTeamsUsingTFantasyEntryKey = TFantasyDraftedTeam.PopulateObjectsFromReader(dr, databaseHelper);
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
        /// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntry</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntry? SelectOneWithTLeaderboardRecordsUsingTFantasyEntryKey(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntry? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectOneWithTLeaderboardRecordsUsingTFantasyEntryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TFantasyEntry(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TLeaderboardRecordsUsingTFantasyEntryKey = TLeaderboardRecord.PopulateObjectsFromReader(dr, databaseHelper);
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
        /// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntry</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntry?> SelectOneWithTLeaderboardRecordsUsingTFantasyEntryKeyAsync(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntry? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectOneWithTLeaderboardRecordsUsingTFantasyEntryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TFantasyEntry(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TLeaderboardRecordsUsingTFantasyEntryKey = TLeaderboardRecord.PopulateObjectsFromReader(dr, databaseHelper);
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
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectAllByForeignKeyTGroupToTournamentKey(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAllByForeignKeyTGroupToTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TFantasyEntries></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectAllByForeignKeyTGroupToTournamentKeyAsync(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAllByForeignKeyTGroupToTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will count row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static int SelectAllCountByForeignKeyTGroupToTournamentKey(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAllCountByForeignKeyTGroupToTournamentKey");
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
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TFantasyEntries></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<int> SelectAllCountByForeignKeyTGroupToTournamentKeyAsync(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAllCountByForeignKeyTGroupToTournamentKey");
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
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectAllByForeignKeyTGroupToTournamentKeyPaged(TGroupToTournamentPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAllByForeignKeyTGroupToTournamentKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectAllByForeignKeyTGroupToTournamentKeyPagedAsync(TGroupToTournamentPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAllByForeignKeyTGroupToTournamentKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will delete row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool DeleteAllByForeignKeyTGroupToTournamentKey(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TFantasyEntry_DeleteAllByForeignKeyTGroupToTournamentKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TFantasyEntry_DeleteAllByForeignKeyTGroupToTournamentKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteAllByForeignKeyTGroupToTournamentKeyAsync(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TFantasyEntry_DeleteAllByForeignKeyTGroupToTournamentKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TFantasyEntry_DeleteAllByForeignKeyTGroupToTournamentKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectAllByForeignKeyTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAllByForeignKeyTIdentityUserId");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TFantasyEntries></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectAllByForeignKeyTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAllByForeignKeyTIdentityUserId");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will count row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static int SelectAllCountByForeignKeyTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAllCountByForeignKeyTIdentityUserId");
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
        /// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TFantasyEntries></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<int> SelectAllCountByForeignKeyTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAllCountByForeignKeyTIdentityUserId");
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
        /// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectAllByForeignKeyTIdentityUserIdPaged(TIdentityUserPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAllByForeignKeyTIdentityUserIdPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectAllByForeignKeyTIdentityUserIdPagedAsync(TIdentityUserPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAllByForeignKeyTIdentityUserIdPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will delete row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool DeleteAllByForeignKeyTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TFantasyEntry_DeleteAllByForeignKeyTIdentityUserId");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TFantasyEntry_DeleteAllByForeignKeyTIdentityUserId", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteAllByForeignKeyTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TFantasyEntry_DeleteAllByForeignKeyTIdentityUserId");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TFantasyEntry_DeleteAllByForeignKeyTIdentityUserId", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectAllByForeignKeyTOfficialTournamentToGameTypeKey(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TFantasyEntries></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyAsync(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will count row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static int SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey");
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
        /// <param name="pk" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TFantasyEntries></returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<int> SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKeyAsync(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey");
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
        /// <param name="pk" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged(TOfficialTournamentToGameTypePrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TFantasyEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TFantasyEntries> SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPagedAsync(TOfficialTournamentToGameTypePrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TFantasyEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TFantasyEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TFantasyEntries();
            obj = TFantasyEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will delete row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TFantasyEntry_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TFantasyEntry_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be deleted.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of boolean type as an indicator for operation success .</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> DeleteAllByForeignKeyTOfficialTournamentToGameTypeKeyAsync(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TFantasyEntry_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TFantasyEntry_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="obj" type="TFantasyEntry">Object of TFantasyEntry to populate</param>
        /// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static void PopulateObjectFromReader(TFantasyEntryBase obj, IDataReader rdr)
        {

            obj.Key = rdr.GetGuid(rdr.GetOrdinal(TFantasyEntryFields.Key));
            obj.TIdentityUserId = rdr.GetGuid(rdr.GetOrdinal(TFantasyEntryFields.TIdentityUserId));
            if (!rdr.IsDBNull(rdr.GetOrdinal(TFantasyEntryFields.TOfficialTournamentToGameTypeKey)))
            {
                obj.TOfficialTournamentToGameTypeKey = rdr.GetGuid(rdr.GetOrdinal(TFantasyEntryFields.TOfficialTournamentToGameTypeKey));
            }

            if (!rdr.IsDBNull(rdr.GetOrdinal(TFantasyEntryFields.TGroupToTournamentKey)))
            {
                obj.TGroupToTournamentKey = rdr.GetGuid(rdr.GetOrdinal(TFantasyEntryFields.TGroupToTournamentKey));
            }

            obj.Name = rdr.GetString(rdr.GetOrdinal(TFantasyEntryFields.Name));
            obj.DateTimeEntered = rdr.GetDateTime(rdr.GetOrdinal(TFantasyEntryFields.DateTimeEntered));
            obj.DateTimeUpdated = rdr.GetDateTime(rdr.GetOrdinal(TFantasyEntryFields.DateTimeUpdated));
            obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(TFantasyEntryFields.TStamp));
            obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(TFantasyEntryFields.DateCreated));
            obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(TFantasyEntryFields.CreatedBy));
            if (!rdr.IsDBNull(rdr.GetOrdinal(TFantasyEntryFields.LastUpdatedBy)))
            {
                obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(TFantasyEntryFields.LastUpdatedBy));
            }

            obj.Source = rdr.GetString(rdr.GetOrdinal(TFantasyEntryFields.Source));

        }

        /// <summary>
        /// Populates the fields for multiple objects from the columns found in an open reader.
        /// </summary>
        ///
        /// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TFantasyEntries PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
        {
            TFantasyEntries list = new();

            while (rdr.Read())
            {
                TFantasyEntry obj = new(databaseHelper);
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
        /// <returns>Object of TFantasyEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        internal static TFantasyEntries PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper)
        {

            TFantasyEntries list = new();

            if (rdr.Read())
            {
                TFantasyEntry obj = new(databaseHelper);
                PopulateObjectFromReader(obj, rdr);
                list.Add(obj);
                while (rdr.Read())
                {
                    obj = new TFantasyEntry(databaseHelper);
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
        /// Populates the parameters for the TFantasyEntry table stored procedures.
        /// </summary>
        ///
        /// <param name="dh" type="DatabaseHelper">DatabaseHelper to populate parameters on</param>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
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

            // Pass the value of '_tIdentityUserId' as parameter 'TIdentityUserId' of the stored procedure.
            dh.AddParameter("@TIdentityUserId", _tIdentityUserId);

            // Pass the value of '_tOfficialTournamentToGameTypeKey' as parameter 'TOfficialTournamentToGameTypeKey' of the stored procedure.
            if (_tOfficialTournamentToGameTypeKey is not null)
                dh.AddParameter("@TOfficialTournamentToGameTypeKey", _tOfficialTournamentToGameTypeKey);
            else
                dh.AddParameter("@TOfficialTournamentToGameTypeKey", DBNull.Value);

            // Pass the value of '_tGroupToTournamentKey' as parameter 'TGroupToTournamentKey' of the stored procedure.
            if (_tGroupToTournamentKey is not null)
                dh.AddParameter("@TGroupToTournamentKey", _tGroupToTournamentKey);
            else
                dh.AddParameter("@TGroupToTournamentKey", DBNull.Value);

            // Pass the value of '_name' as parameter 'Name' of the stored procedure.
            dh.AddParameter("@Name", _name);

            // Pass the value of '_dateTimeEntered' as parameter 'DateTimeEntered' of the stored procedure.
            dh.AddParameter("@DateTimeEntered", _dateTimeEntered);

            // Pass the value of '_dateTimeUpdated' as parameter 'DateTimeUpdated' of the stored procedure.
            dh.AddParameter("@DateTimeUpdated", _dateTimeUpdated);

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
