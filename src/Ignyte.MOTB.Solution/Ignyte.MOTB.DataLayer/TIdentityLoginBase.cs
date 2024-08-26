//
// Class	:	TIdentityLoginBase.cs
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
    public partial class TIdentityLoginFields
    {
        public const string Id = "Id";
        public const string UserId = "UserId";
        public const string LoginProvider = "LoginProvider";
        public const string ProviderKey = "ProviderKey";
        public const string Name = "Name";
        public const string LastUpdatedBy = "LastUpdatedBy";
        public const string Source = "Source";
        public const string TStamp = "TStamp";
        public const string DateCreated = "DateCreated";
        public const string CreatedBy = "CreatedBy";
    }

    /// <summary>
    /// Data access class for the "TIdentityLogin" table.
    /// </summary>
    [Serializable]
    public class TIdentityLoginBase
    {

        #region Class Level Variables

        private DatabaseHelper? _databaseHelper = null;

        private Guid? _id = null;
        private Guid _userId = Guid.Empty;
        private string _loginProvider = string.Empty;
        private string _providerKey = string.Empty;
        private string _name = string.Empty;
        private string? _lastUpdatedBy = null;
        private string? _source = null;
        private DateTime? _tStamp = null;
        private DateTime? _dateCreated = null;
        private string? _createdBy = null;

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
        public TIdentityLoginBase(DatabaseHelper? databaseHelper = null)
        {
            _databaseHelper = databaseHelper;
        }

        #endregion

        #region Properties


        /// <summary>
        /// Returns the identifier of the persistent object. If null, the database will use the default value.
        /// </summary>
        public Guid? Id
        {
            get
            {
                return _id;
            }
            set
            {

                _id = value;
            }
        }



        /// <summary>
        /// The foreign key connected with another persistent object. Mandatory.
        /// </summary>
        public Guid UserId
        {
            get
            {
                return _userId;
            }
            set
            {

                _userId = value;
            }
        }



        /// <summary>
        /// This property is mapped to the "LoginProvider" field. Length must be between 0 and 128 characters. Mandatory.
        /// </summary>
        public string LoginProvider
        {
            get
            {
                return _loginProvider.Trim();
            }
            set
            {

                if (value is null)
                    throw new ArgumentNullException("value", "Value is null.");

                if (value is not null && value.Length > 128)
                    throw new ArgumentException("LoginProvider length must be between 0 and 128 characters.");

                if (value is not null)
                {
                    _loginProvider = value.Trim();
                }
            }
        }



        /// <summary>
        /// This property is mapped to the "ProviderKey" field. Length must be between 0 and 128 characters. Mandatory.
        /// </summary>
        public string ProviderKey
        {
            get
            {
                return _providerKey.Trim();
            }
            set
            {

                if (value is null)
                    throw new ArgumentNullException("value", "Value is null.");

                if (value is not null && value.Length > 128)
                    throw new ArgumentException("ProviderKey length must be between 0 and 128 characters.");

                if (value is not null)
                {
                    _providerKey = value.Trim();
                }
            }
        }



        /// <summary>
        /// This property is mapped to the "Name" field. Length must be between 0 and 256 characters. Mandatory.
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

                if (value is not null && value.Length > 256)
                    throw new ArgumentException("Name length must be between 0 and 256 characters.");

                if (value is not null)
                {
                    _name = value.Trim();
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

        //This property is related to the table name that exist in database
        public static string TableName
        {
            get
            {
                return "TIdentityLogin";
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_Insert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_Insert");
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

                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityLogin_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_Insert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server 
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_Insert");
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

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityLogin_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityLogin_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityLogin_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_Upsert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_Upsert");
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

                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityLogin_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_Upsert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server 
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_Upsert");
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

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityLogin_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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

            // Pass the value of '_id' as parameter 'Id' of the stored procedure.
            if (_id is not null)
                dh.AddParameter("@Id", _id);
            else
                dh.AddParameter("@Id", DBNull.Value);
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityLogin_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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

            // Pass the value of '_id' as parameter 'Id' of the stored procedure.
            if (_id is not null)
                dh.AddParameter("@Id", _id);
            else
                dh.AddParameter("@Id", DBNull.Value);
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            try
            {
                //Try Primary Server
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityLogin_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TIdentityLoginPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static bool Delete(TIdentityLoginPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityLogin_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TIdentityLoginPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static async Task<bool> DeleteAsync(TIdentityLoginPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityLogin_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="field" type="TIdentityLoginFields">Field of the class TIdentityLogin</param>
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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityLogin_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="field" type="TIdentityLoginFields">Field of the class TIdentityLogin</param>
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityLogin_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TIdentityLoginPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TIdentityLogin</returns>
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
        public static TIdentityLogin? SelectOne(TIdentityLoginPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_SelectbyPrimaryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                TIdentityLogin obj = new(databaseHelper);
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
        /// <param name="pk" type="TIdentityLoginPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TIdentityLogin</returns>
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
        public static async Task<TIdentityLogin?> SelectOneAsync(TIdentityLoginPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_SelectbyPrimaryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                TIdentityLogin obj = new(databaseHelper);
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
        /// <returns>list of objects of class TIdentityLogin in the form of object of TIdentityLogins </returns>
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
        public static TIdentityLogins SelectAll(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_SelectAll");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityLogins list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TIdentityLogin in the form of object of TIdentityLogins </returns>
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
        public static async Task<TIdentityLogins> SelectAllAsync(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_SelectAll");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityLogins list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// Deprecated. Use SelectByField(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TIdentityLogin</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TIdentityLogin in the form of an object of class TIdentityLogins</returns>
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
        public static TIdentityLogins SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {
            return SelectByField(field, fieldValue, null, TypeOperation.Equal, databaseHelper);

        }

        /// <summary>
        /// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TIdentityLogin</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TIdentityLogin in the form of an object of class TIdentityLogins</returns>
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
        public static async Task<TIdentityLogins> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {
            return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, databaseHelper);

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TIdentityLogin</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TIdentityLogin in the form of an object of class TIdentityLogins</returns>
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
        public static TIdentityLogins SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_SelectByField");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityLogins list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TIdentityLogin</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TIdentityLogin in the form of an object of class TIdentityLogins</returns>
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
        public static async Task<TIdentityLogins> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_SelectByField");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityLogins list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TIdentityLogin in the form of object of TIdentityLogins </returns>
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
        public static TIdentityLogins SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_SelectAllPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityLogins list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TIdentityLogin in the form of object of TIdentityLogins </returns>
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
        public static async Task<TIdentityLogins> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_SelectAllPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityLogins list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will return a list of objects representing the specified number of entries from the specified record number in the table 
        /// using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TIdentityLogin</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="orderByStatement" type="string">The field value to number.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TIdentityLogin in the form of an object of class TIdentityLogins</returns>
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
        public static TIdentityLogins SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_SelectByFieldPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityLogins list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously return a list of objects representing the specified number of entries from the specified record number in the table 
        /// using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TIdentityLogin</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="orderByStatement" type="string">The field value to number.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TIdentityLogin in the form of an object of class TIdentityLogins</returns>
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
        public static async Task<TIdentityLogins> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_SelectByFieldPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityLogins list = PopulateObjectsFromReader(dr, dh);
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_SelectAllCount");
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

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_SelectAllCount");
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
        /// <param name="field" type="TIdentityLoginFields">Field of the class TIdentityLogin</param>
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_ExistsByField");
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
        /// <param name="field" type="TIdentityLoginFields">Field of the class TIdentityLogin</param>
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


            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_ExistsByField");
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
        /// <param name="pk" type="TIdentityLoginPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static bool Exists(TIdentityLoginPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_ExistsByPrimaryKey");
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
        /// <param name="pk" type="TIdentityLoginPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static async Task<bool> ExistsAsync(TIdentityLoginPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_ExistsByPrimaryKey");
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
        /// This method will select record based on the unique key value
        /// </summary>
        ///
        /// <param name="loginProvider" type="string">loginProvider</param>
        /// <param name="providerKey" type="string">providerKey</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of class TIdentityLogin</returns>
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
        public static TIdentityLogin? SelectOneByUQ_TIdentityLogin_LoginProviderProviderKey(string loginProvider, string providerKey, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'loginProvider' as parameter 'LoginProvider' of the stored procedure.
            dh.AddParameter("@LoginProvider", loginProvider);

            // Pass the value of 'providerKey' as parameter 'ProviderKey' of the stored procedure.
            dh.AddParameter("@ProviderKey", providerKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_SelectByUQ_TIdentityLogin_LoginProviderProviderKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityLogin obj = new(databaseHelper);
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
        /// <param name="loginProvider" type="string">loginProvider</param>
        /// <param name="providerKey" type="string">providerKey</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of class TIdentityLogin</returns>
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
        public static async Task<TIdentityLogin?> SelectOneByUQ_TIdentityLogin_LoginProviderProviderKeyAsync(string loginProvider, string providerKey, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'loginProvider' as parameter 'LoginProvider' of the stored procedure.
            dh.AddParameter("@LoginProvider", loginProvider);

            // Pass the value of 'providerKey' as parameter 'ProviderKey' of the stored procedure.
            dh.AddParameter("@ProviderKey", providerKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_SelectByUQ_TIdentityLogin_LoginProviderProviderKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityLogin obj = new(databaseHelper);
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
        /// <param name="loginProvider" type="string">loginProvider</param>
        /// <param name="providerKey" type="string">providerKey</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Boolean flag to indicate success of execution (true).</returns>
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
        public static bool DeleteOneByUQ_TIdentityLogin_LoginProviderProviderKey(string loginProvider, string providerKey, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'loginProvider' as parameter 'LoginProvider' of the stored procedure.
            dh.AddParameter("@LoginProvider", loginProvider);

            // Pass the value of 'providerKey' as parameter 'ProviderKey' of the stored procedure.
            dh.AddParameter("@ProviderKey", providerKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TIdentityLogin_DeleteByUQ_TIdentityLogin_LoginProviderProviderKey");
            wasExecutionSuccessful = executionResult.WasSuccessful;

            //close connection
            dh.Dispose();
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously delete record based on the unique key value
        /// </summary>
        ///    
        /// <param name="loginProvider" type="string">loginProvider</param>
        /// <param name="providerKey" type="string">providerKey</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Boolean flag to indicate success of execution (true).</returns>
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
        public static async Task<bool> DeleteOneByUQ_TIdentityLogin_LoginProviderProviderKeyAsync(string loginProvider, string providerKey, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'loginProvider' as parameter 'LoginProvider' of the stored procedure.
            dh.AddParameter("@LoginProvider", loginProvider);

            // Pass the value of 'providerKey' as parameter 'ProviderKey' of the stored procedure.
            dh.AddParameter("@ProviderKey", providerKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TIdentityLogin_DeleteByUQ_TIdentityLogin_LoginProviderProviderKey");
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
        /// DLGenerator			08/12/2024 2:32:26 PM		Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public bool UpsertUsingUQ_TIdentityLogin_LoginProviderProviderKey(bool getBackValues = false)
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
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_UpsertUsingUQ_TIdentityLogin_LoginProviderProviderKey");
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_UpsertUsingUQ_TIdentityLogin_LoginProviderProviderKey");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityLogin_UpsertUsingUQ_TIdentityLogin_LoginProviderProviderKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// DLGenerator			08/12/2024 2:32:26 PM		Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public async Task<bool> UpsertUsingUQ_TIdentityLogin_LoginProviderProviderKeyAsync(bool getBackValues = false)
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
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_UpsertUsingUQ_TIdentityLogin_LoginProviderProviderKey");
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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_UpsertUsingUQ_TIdentityLogin_LoginProviderProviderKey");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityLogin_UpsertUsingUQ_TIdentityLogin_LoginProviderProviderKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static bool ExistsByUQ_TIdentityLogin_LoginProviderProviderKey(string loginProvider, string providerKey, DatabaseHelper? databaseHelper = null)
        {

            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@LoginProvider", loginProvider);

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@ProviderKey", providerKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TIdentityLogin_ExistsByUQ_TIdentityLogin_LoginProviderProviderKey");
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
        /// DLGenerator			08/12/2024 2:32:26 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<bool> ExistsByUQ_TIdentityLogin_LoginProviderProviderKeyAsync(string loginProvider, string providerKey, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@LoginProvider", loginProvider);

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@ProviderKey", providerKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityLogin_ExistsByUQ_TIdentityLogin_LoginProviderProviderKey");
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
        /// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TIdentityLogins</returns>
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
        public static TIdentityLogins SelectAllByForeignKeyUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TIdentityLogins? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_SelectAllByForeignKeyUserId");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TIdentityLogins();
            obj = TIdentityLogin.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class Task<TIdentityLogins></returns>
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
        public static async Task<TIdentityLogins> SelectAllByForeignKeyUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TIdentityLogins? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_SelectAllByForeignKeyUserId");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TIdentityLogins();
            obj = TIdentityLogin.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class TIdentityLogins</returns>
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
        public static int SelectAllCountByForeignKeyUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TIdentityLogins? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_SelectAllCountByForeignKeyUserId");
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
        /// <returns>object of class Task<TIdentityLogins></returns>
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
        public static async Task<int> SelectAllCountByForeignKeyUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TIdentityLogins? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_SelectAllCountByForeignKeyUserId");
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
        /// <returns>object of class TIdentityLogins</returns>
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
        public static TIdentityLogins SelectAllByForeignKeyUserIdPaged(TIdentityUserPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TIdentityLogins? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TIdentityLogin_SelectAllByForeignKeyUserIdPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            obj = new TIdentityLogins();
            obj = TIdentityLogin.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        /// <returns>object of class TIdentityLogins</returns>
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
        public static async Task<TIdentityLogins> SelectAllByForeignKeyUserIdPagedAsync(TIdentityUserPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TIdentityLogins? obj = null;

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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityLogin_SelectAllByForeignKeyUserIdPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;

            obj = new TIdentityLogins();
            obj = TIdentityLogin.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);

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
        public static bool DeleteAllByForeignKeyUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TIdentityLogin_DeleteAllByForeignKeyUserId");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TIdentityLogin_DeleteAllByForeignKeyUserId", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        public static async Task<bool> DeleteAllByForeignKeyUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TIdentityLogin_DeleteAllByForeignKeyUserId");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TIdentityLogin_DeleteAllByForeignKeyUserId", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="obj" type="TIdentityLogin">Object of TIdentityLogin to populate</param>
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
        public static void PopulateObjectFromReader(TIdentityLoginBase obj, IDataReader rdr)
        {

            obj.Id = rdr.GetGuid(rdr.GetOrdinal(TIdentityLoginFields.Id));
            obj.UserId = rdr.GetGuid(rdr.GetOrdinal(TIdentityLoginFields.UserId));
            obj.LoginProvider = rdr.GetString(rdr.GetOrdinal(TIdentityLoginFields.LoginProvider));
            obj.ProviderKey = rdr.GetString(rdr.GetOrdinal(TIdentityLoginFields.ProviderKey));
            obj.Name = rdr.GetString(rdr.GetOrdinal(TIdentityLoginFields.Name));
            if (!rdr.IsDBNull(rdr.GetOrdinal(TIdentityLoginFields.LastUpdatedBy)))
            {
                obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(TIdentityLoginFields.LastUpdatedBy));
            }

            obj.Source = rdr.GetString(rdr.GetOrdinal(TIdentityLoginFields.Source));
            obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(TIdentityLoginFields.TStamp));
            obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(TIdentityLoginFields.DateCreated));
            obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(TIdentityLoginFields.CreatedBy));

        }

        /// <summary>
        /// Populates the fields for multiple objects from the columns found in an open reader.
        /// </summary>
        ///
        /// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of TIdentityLogins</returns>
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
        public static TIdentityLogins PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
        {
            TIdentityLogins list = new();

            while (rdr.Read())
            {
                TIdentityLogin obj = new(databaseHelper);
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
        /// <returns>Object of TIdentityLogins</returns>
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
        internal static TIdentityLogins PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper)
        {

            TIdentityLogins list = new();

            if (rdr.Read())
            {
                TIdentityLogin obj = new(databaseHelper);
                PopulateObjectFromReader(obj, rdr);
                list.Add(obj);
                while (rdr.Read())
                {
                    obj = new TIdentityLogin(databaseHelper);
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
        /// Populates the parameters for the TIdentityLogin table stored procedures.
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
            // Pass the value of '_id' as parameter 'Id' of the stored procedure.
            if (_id is not null)
                dh.AddParameter("@Id", _id);
            else
                dh.AddParameter("@Id", DBNull.Value);

            // Pass the value of '_userId' as parameter 'UserId' of the stored procedure.
            dh.AddParameter("@UserId", _userId);

            // Pass the value of '_loginProvider' as parameter 'LoginProvider' of the stored procedure.
            dh.AddParameter("@LoginProvider", _loginProvider);

            // Pass the value of '_providerKey' as parameter 'ProviderKey' of the stored procedure.
            dh.AddParameter("@ProviderKey", _providerKey);

            // Pass the value of '_name' as parameter 'Name' of the stored procedure.
            dh.AddParameter("@Name", _name);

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

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);


        }


        #endregion

    }
}
