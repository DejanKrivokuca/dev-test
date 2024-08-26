//
// Class	:	TTraditionalEntryBase.cs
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
    public partial class TTraditionalEntryFields
    {
        public const string Key = "Key";
        public const string TIdentityUserId = "TIdentityUserId";
        public const string TBracketKey = "TBracketKey";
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
    /// Data access class for the "TTraditionalEntry" table.
    /// </summary>
    [Serializable]
    public class TTraditionalEntryBase
    {

        #region Class Level Variables

        private DatabaseHelper? _databaseHelper = null;

        private Guid? _key = null;
        private Guid _tIdentityUserId = Guid.Empty;
        private Guid _tBracketKey = Guid.Empty;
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

        private TLeaderboardRecords? _tLeaderboardRecordsTTraditionalEntryKey = null;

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
        public TTraditionalEntryBase(DatabaseHelper? databaseHelper = null)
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
        /// The foreign key connected with another persistent object. Mandatory.
        /// </summary>
        public Guid TBracketKey
        {
            get
            {
                return _tBracketKey;
            }
            set
            {

                _tBracketKey = value;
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
        /// Provides access to the related table 'TLeaderboardRecord'
        /// </summary>
        public TLeaderboardRecords? TLeaderboardRecordsUsingTTraditionalEntryKey
        {
            get
            {
                if (_tLeaderboardRecordsTTraditionalEntryKey is null && Key is not null)
                {
                    _tLeaderboardRecordsTTraditionalEntryKey = new TLeaderboardRecords();
                    _tLeaderboardRecordsTTraditionalEntryKey = TLeaderboardRecord.SelectAllByForeignKeyTTraditionalEntryKey(new TTraditionalEntryPrimaryKey(Key), _databaseHelper);
                }
                return _tLeaderboardRecordsTTraditionalEntryKey;
            }
            set
            {
                _tLeaderboardRecordsTTraditionalEntryKey = value;
            }
        }
        //This property is related to the table name that exist in database
        public static string TableName
        {
            get
            {
                return "TTraditionalEntry";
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TTraditionalEntry_Insert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_Insert");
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

                        dh.ExecuteScalarOnBackupServer("gsp_TTraditionalEntry_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TTraditionalEntry_Insert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server 
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_Insert");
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

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TTraditionalEntry_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TTraditionalEntry_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TTraditionalEntry_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TTraditionalEntry_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TTraditionalEntry_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TTraditionalEntry_Upsert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_Upsert");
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

                        dh.ExecuteScalarOnBackupServer("gsp_TTraditionalEntry_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TTraditionalEntry_Upsert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server 
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_Upsert");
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

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TTraditionalEntry_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TTraditionalEntry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TTraditionalEntry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TTraditionalEntry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TTraditionalEntry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static bool Delete(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TTraditionalEntry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TTraditionalEntry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static async Task<bool> DeleteAsync(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TTraditionalEntry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TTraditionalEntry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="field" type="TTraditionalEntryFields">Field of the class TTraditionalEntry</param>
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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TTraditionalEntry_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TTraditionalEntry_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="field" type="TTraditionalEntryFields">Field of the class TTraditionalEntry</param>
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TTraditionalEntry_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TTraditionalEntry_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TTraditionalEntry</returns>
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
        public static TTraditionalEntry? SelectOne(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectbyPrimaryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                TTraditionalEntry obj = new(databaseHelper);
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
        /// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TTraditionalEntry</returns>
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
        public static async Task<TTraditionalEntry?> SelectOneAsync(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectbyPrimaryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                TTraditionalEntry obj = new(databaseHelper);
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
        /// <returns>list of objects of class TTraditionalEntry in the form of object of TTraditionalEntries </returns>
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
        public static TTraditionalEntries SelectAll(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAll");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TTraditionalEntry in the form of object of TTraditionalEntries </returns>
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
        public static async Task<TTraditionalEntries> SelectAllAsync(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAll");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// Deprecated. Use SelectByField(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TTraditionalEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TTraditionalEntry in the form of an object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {
            return SelectByField(field, fieldValue, null, TypeOperation.Equal, databaseHelper);

        }

        /// <summary>
        /// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TTraditionalEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TTraditionalEntry in the form of an object of class TTraditionalEntries</returns>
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
        public static async Task<TTraditionalEntries> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {
            return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, databaseHelper);

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TTraditionalEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TTraditionalEntry in the form of an object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectByField");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TTraditionalEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TTraditionalEntry in the form of an object of class TTraditionalEntries</returns>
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
        public static async Task<TTraditionalEntries> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectByField");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TTraditionalEntry in the form of object of TTraditionalEntries </returns>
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
        public static TTraditionalEntries SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TTraditionalEntry in the form of object of TTraditionalEntries </returns>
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
        public static async Task<TTraditionalEntries> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will return a list of objects representing the specified number of entries from the specified record number in the table 
        /// using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TTraditionalEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="orderByStatement" type="string">The field value to number.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TTraditionalEntry in the form of an object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectByFieldPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously return a list of objects representing the specified number of entries from the specified record number in the table 
        /// using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TTraditionalEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="orderByStatement" type="string">The field value to number.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TTraditionalEntry in the form of an object of class TTraditionalEntries</returns>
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
        public static async Task<TTraditionalEntries> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectByFieldPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TTraditionalEntry_SelectAllCount");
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

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TTraditionalEntry_SelectAllCount");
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
        /// <param name="field" type="TTraditionalEntryFields">Field of the class TTraditionalEntry</param>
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TTraditionalEntry_ExistsByField");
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
        /// <param name="field" type="TTraditionalEntryFields">Field of the class TTraditionalEntry</param>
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


            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TTraditionalEntry_ExistsByField");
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
        /// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static bool Exists(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TTraditionalEntry_ExistsByPrimaryKey");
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
        /// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static async Task<bool> ExistsAsync(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TTraditionalEntry_ExistsByPrimaryKey");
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
        /// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TTraditionalEntry</returns>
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
        public static TTraditionalEntry? SelectOneWithTLeaderboardRecordsUsingTTraditionalEntryKey(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntry? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectOneWithTLeaderboardRecordsUsingTTraditionalEntryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TTraditionalEntry(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TLeaderboardRecordsUsingTTraditionalEntryKey = TLeaderboardRecord.PopulateObjectsFromReader(dr, databaseHelper);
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
        /// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TTraditionalEntry</returns>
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
        public static async Task<TTraditionalEntry?> SelectOneWithTLeaderboardRecordsUsingTTraditionalEntryKeyAsync(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntry? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectOneWithTLeaderboardRecordsUsingTTraditionalEntryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TTraditionalEntry(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TLeaderboardRecordsUsingTTraditionalEntryKey = TLeaderboardRecord.PopulateObjectsFromReader(dr, databaseHelper);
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
        /// <param name="pk" type="TBracketPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectAllByForeignKeyTBracketKey(TBracketPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllByForeignKeyTBracketKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TBracketPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TTraditionalEntries></returns>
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
        public static async Task<TTraditionalEntries> SelectAllByForeignKeyTBracketKeyAsync(TBracketPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllByForeignKeyTBracketKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will count row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TBracketPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static int SelectAllCountByForeignKeyTBracketKey(TBracketPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllCountByForeignKeyTBracketKey");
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
        /// <param name="pk" type="TBracketPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class Task<TTraditionalEntries></returns>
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
        public static async Task<int> SelectAllCountByForeignKeyTBracketKeyAsync(TBracketPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllCountByForeignKeyTBracketKey");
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
        /// <param name="pk" type="TBracketPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectAllByForeignKeyTBracketKeyPaged(TBracketPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllByForeignKeyTBracketKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will get row(s) asynchronously from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TBracketPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="orderByStatement" type="string">The field value to number</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static async Task<TTraditionalEntries> SelectAllByForeignKeyTBracketKeyPagedAsync(TBracketPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllByForeignKeyTBracketKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will delete row(s) from the database using the value of the field specified 
        /// along with the details of the child table.
        /// </summary>
        ///
        /// <param name="pk" type="TBracketPrimaryKey">Primary Key information based on which data is to be deleted.</param>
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
        public static bool DeleteAllByForeignKeyTBracketKey(TBracketPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TTraditionalEntry_DeleteAllByForeignKeyTBracketKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TTraditionalEntry_DeleteAllByForeignKeyTBracketKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TBracketPrimaryKey">Primary Key information based on which data is to be deleted.</param>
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
        public static async Task<bool> DeleteAllByForeignKeyTBracketKeyAsync(TBracketPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TTraditionalEntry_DeleteAllByForeignKeyTBracketKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TTraditionalEntry_DeleteAllByForeignKeyTBracketKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TGroupToTournamentPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectAllByForeignKeyTGroupToTournamentKey(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllByForeignKeyTGroupToTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class Task<TTraditionalEntries></returns>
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
        public static async Task<TTraditionalEntries> SelectAllByForeignKeyTGroupToTournamentKeyAsync(TGroupToTournamentPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllByForeignKeyTGroupToTournamentKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class TTraditionalEntries</returns>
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
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllCountByForeignKeyTGroupToTournamentKey");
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
        /// <returns>object of class Task<TTraditionalEntries></returns>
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
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllCountByForeignKeyTGroupToTournamentKey");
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
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectAllByForeignKeyTGroupToTournamentKeyPaged(TGroupToTournamentPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllByForeignKeyTGroupToTournamentKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static async Task<TTraditionalEntries> SelectAllByForeignKeyTGroupToTournamentKeyPagedAsync(TGroupToTournamentPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllByForeignKeyTGroupToTournamentKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TTraditionalEntry_DeleteAllByForeignKeyTGroupToTournamentKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TTraditionalEntry_DeleteAllByForeignKeyTGroupToTournamentKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TTraditionalEntry_DeleteAllByForeignKeyTGroupToTournamentKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TTraditionalEntry_DeleteAllByForeignKeyTGroupToTournamentKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectAllByForeignKeyTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllByForeignKeyTIdentityUserId");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class Task<TTraditionalEntries></returns>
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
        public static async Task<TTraditionalEntries> SelectAllByForeignKeyTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllByForeignKeyTIdentityUserId");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class TTraditionalEntries</returns>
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
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllCountByForeignKeyTIdentityUserId");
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
        /// <returns>object of class Task<TTraditionalEntries></returns>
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
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllCountByForeignKeyTIdentityUserId");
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
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectAllByForeignKeyTIdentityUserIdPaged(TIdentityUserPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllByForeignKeyTIdentityUserIdPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static async Task<TTraditionalEntries> SelectAllByForeignKeyTIdentityUserIdPagedAsync(TIdentityUserPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllByForeignKeyTIdentityUserIdPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TTraditionalEntry_DeleteAllByForeignKeyTIdentityUserId");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TTraditionalEntry_DeleteAllByForeignKeyTIdentityUserId", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TTraditionalEntry_DeleteAllByForeignKeyTIdentityUserId");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TTraditionalEntry_DeleteAllByForeignKeyTIdentityUserId", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectAllByForeignKeyTOfficialTournamentToGameTypeKey(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class Task<TTraditionalEntries></returns>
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
        public static async Task<TTraditionalEntries> SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyAsync(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class TTraditionalEntries</returns>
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
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey");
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
        /// <returns>object of class Task<TTraditionalEntries></returns>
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
            TTraditionalEntries? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey");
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
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static TTraditionalEntries SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged(TOfficialTournamentToGameTypePrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TTraditionalEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class TTraditionalEntries</returns>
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
        public static async Task<TTraditionalEntries> SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPagedAsync(TOfficialTournamentToGameTypePrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TTraditionalEntries? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TTraditionalEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TTraditionalEntries();
            obj = TTraditionalEntry.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TTraditionalEntry_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TTraditionalEntry_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TTraditionalEntry_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TTraditionalEntry_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="obj" type="TTraditionalEntry">Object of TTraditionalEntry to populate</param>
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
        public static void PopulateObjectFromReader(TTraditionalEntryBase obj, IDataReader rdr)
        {

            obj.Key = rdr.GetGuid(rdr.GetOrdinal(TTraditionalEntryFields.Key));
            obj.TIdentityUserId = rdr.GetGuid(rdr.GetOrdinal(TTraditionalEntryFields.TIdentityUserId));
            obj.TBracketKey = rdr.GetGuid(rdr.GetOrdinal(TTraditionalEntryFields.TBracketKey));
            if (!rdr.IsDBNull(rdr.GetOrdinal(TTraditionalEntryFields.TOfficialTournamentToGameTypeKey)))
            {
                obj.TOfficialTournamentToGameTypeKey = rdr.GetGuid(rdr.GetOrdinal(TTraditionalEntryFields.TOfficialTournamentToGameTypeKey));
            }

            if (!rdr.IsDBNull(rdr.GetOrdinal(TTraditionalEntryFields.TGroupToTournamentKey)))
            {
                obj.TGroupToTournamentKey = rdr.GetGuid(rdr.GetOrdinal(TTraditionalEntryFields.TGroupToTournamentKey));
            }

            obj.Name = rdr.GetString(rdr.GetOrdinal(TTraditionalEntryFields.Name));
            obj.DateTimeEntered = rdr.GetDateTime(rdr.GetOrdinal(TTraditionalEntryFields.DateTimeEntered));
            obj.DateTimeUpdated = rdr.GetDateTime(rdr.GetOrdinal(TTraditionalEntryFields.DateTimeUpdated));
            obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(TTraditionalEntryFields.TStamp));
            obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(TTraditionalEntryFields.DateCreated));
            obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(TTraditionalEntryFields.CreatedBy));
            if (!rdr.IsDBNull(rdr.GetOrdinal(TTraditionalEntryFields.LastUpdatedBy)))
            {
                obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(TTraditionalEntryFields.LastUpdatedBy));
            }

            obj.Source = rdr.GetString(rdr.GetOrdinal(TTraditionalEntryFields.Source));

        }

        /// <summary>
        /// Populates the fields for multiple objects from the columns found in an open reader.
        /// </summary>
        ///
        /// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of TTraditionalEntries</returns>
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
        public static TTraditionalEntries PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
        {
            TTraditionalEntries list = new();

            while (rdr.Read())
            {
                TTraditionalEntry obj = new(databaseHelper);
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
        /// <returns>Object of TTraditionalEntries</returns>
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
        internal static TTraditionalEntries PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper)
        {

            TTraditionalEntries list = new();

            if (rdr.Read())
            {
                TTraditionalEntry obj = new(databaseHelper);
                PopulateObjectFromReader(obj, rdr);
                list.Add(obj);
                while (rdr.Read())
                {
                    obj = new TTraditionalEntry(databaseHelper);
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
        /// Populates the parameters for the TTraditionalEntry table stored procedures.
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

            // Pass the value of '_tBracketKey' as parameter 'TBracketKey' of the stored procedure.
            dh.AddParameter("@TBracketKey", _tBracketKey);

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
