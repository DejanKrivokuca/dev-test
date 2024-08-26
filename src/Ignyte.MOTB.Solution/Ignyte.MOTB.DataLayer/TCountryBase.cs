//
// Class	:	TCountryBase.cs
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
    public partial class TCountryFields
    {
        public const string Key = "Key";
        public const string Code = "Code";
        public const string Name = "Name";
        public const string PhoneCode = "PhoneCode";
        public const string TStamp = "TStamp";
        public const string DateCreated = "DateCreated";
        public const string CreatedBy = "CreatedBy";
        public const string LastUpdatedBy = "LastUpdatedBy";
        public const string Source = "Source";
    }

    /// <summary>
    /// Data access class for the "TCountry" table.
    /// </summary>
    [Serializable]
    public class TCountryBase
    {

        #region Class Level Variables

        private DatabaseHelper? _databaseHelper = null;

        private Guid? _key = null;
        private string _code = string.Empty;
        private string _name = string.Empty;
        private string _phoneCode = string.Empty;
        private DateTime? _tStamp = null;
        private DateTime? _dateCreated = null;
        private string? _createdBy = null;
        private string? _lastUpdatedBy = null;
        private string? _source = null;

        private TStateProvinces? _tStateProvincesTCountryKey = null;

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
        public TCountryBase(DatabaseHelper? databaseHelper = null)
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
        /// This property is mapped to the "Code" field. Length must be between 0 and 3 characters. Mandatory.
        /// </summary>
        public string Code
        {
            get
            {
                return _code.Trim();
            }
            set
            {

                if (value is null)
                    throw new ArgumentNullException("value", "Value is null.");

                if (value is not null && value.Length > 3)
                    throw new ArgumentException("Code length must be between 0 and 3 characters.");

                if (value is not null)
                {
                    _code = value.Trim();
                }
            }
        }



        /// <summary>
        /// This property is mapped to the "Name" field. Length must be between 0 and 100 characters. Mandatory.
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

                if (value is not null && value.Length > 100)
                    throw new ArgumentException("Name length must be between 0 and 100 characters.");

                if (value is not null)
                {
                    _name = value.Trim();
                }
            }
        }



        /// <summary>
        /// This property is mapped to the "PhoneCode" field. Length must be between 0 and 3 characters. Mandatory.
        /// </summary>
        public string PhoneCode
        {
            get
            {
                return _phoneCode.Trim();
            }
            set
            {

                if (value is null)
                    throw new ArgumentNullException("value", "Value is null.");

                if (value is not null && value.Length > 3)
                    throw new ArgumentException("PhoneCode length must be between 0 and 3 characters.");

                if (value is not null)
                {
                    _phoneCode = value.Trim();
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
        /// Provides access to the related table 'TStateProvince'
        /// </summary>
        public TStateProvinces? TStateProvincesUsingTCountryKey
        {
            get
            {
                if (_tStateProvincesTCountryKey is null && Key is not null)
                {
                    _tStateProvincesTCountryKey = new TStateProvinces();
                    _tStateProvincesTCountryKey = TStateProvince.SelectAllByForeignKeyTCountryKey(new TCountryPrimaryKey(Key), _databaseHelper);
                }
                return _tStateProvincesTCountryKey;
            }
            set
            {
                _tStateProvincesTCountryKey = value;
            }
        }
        //This property is related to the table name that exist in database
        public static string TableName
        {
            get
            {
                return "TCountry";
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_Insert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_Insert");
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

                        dh.ExecuteScalarOnBackupServer("gsp_TCountry_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_Insert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server 
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_Insert");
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

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TCountry_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TCountry_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TCountry_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_Upsert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server
                {
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_Upsert");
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

                        dh.ExecuteScalarOnBackupServer("gsp_TCountry_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_Upsert");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }
                else //Try Primary Server 
                {
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_Upsert");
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

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TCountry_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);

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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TCountry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TCountry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TCountryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static bool Delete(TCountryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TCountry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TCountryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static async Task<bool> DeleteAsync(TCountryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TCountry_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="field" type="TCountryFields">Field of the class TCountry</param>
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
                ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TCountry_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="field" type="TCountryFields">Field of the class TCountry</param>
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
                ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TCountry_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        /// <param name="pk" type="TCountryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TCountry</returns>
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
        public static TCountry? SelectOne(TCountryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_SelectbyPrimaryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                TCountry obj = new(databaseHelper);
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
        /// <param name="pk" type="TCountryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TCountry</returns>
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
        public static async Task<TCountry?> SelectOneAsync(TCountryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_SelectbyPrimaryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                TCountry obj = new(databaseHelper);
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
        /// <returns>list of objects of class TCountry in the form of object of TCountries </returns>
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
        public static TCountries SelectAll(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_SelectAll");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TCountry in the form of object of TCountries </returns>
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
        public static async Task<TCountries> SelectAllAsync(DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_SelectAll");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// Deprecated. Use SelectByField(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TCountry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TCountry in the form of an object of class TCountries</returns>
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
        public static TCountries SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {
            return SelectByField(field, fieldValue, null, TypeOperation.Equal, databaseHelper);

        }

        /// <summary>
        /// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TCountry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TCountry in the form of an object of class TCountries</returns>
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
        public static async Task<TCountries> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
        {
            return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, databaseHelper);

        }

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TCountry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TCountry in the form of an object of class TCountries</returns>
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
        public static TCountries SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_SelectByField");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TCountry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TCountry in the form of an object of class TCountries</returns>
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
        public static async Task<TCountries> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_SelectByField");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TCountry in the form of object of TCountries </returns>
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
        public static TCountries SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_SelectAllPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>list of objects of class TCountry in the form of object of TCountries </returns>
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
        public static async Task<TCountries> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_SelectAllPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will return a list of objects representing the specified number of entries from the specified record number in the table 
        /// using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TCountry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="orderByStatement" type="string">The field value to number.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TCountry in the form of an object of class TCountries</returns>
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
        public static TCountries SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_SelectByFieldPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
            dr.Close();
            dh.Dispose();
            return list;

        }

        /// <summary>
        /// This method will asynchronously return a list of objects representing the specified number of entries from the specified record number in the table 
        /// using the value of the field specified
        /// </summary>
        ///
        /// <param name="field" type="string">Field of the class TCountry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="fieldValue2" type="object">Value for the field specified.</param>
        /// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
        /// <param name="orderByStatement" type="string">The field value to number.</param>
        /// <param name="pageSize" type="int">Number of records returned.</param>
        /// <param name="pageNumber" type="int">The page number returned.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TCountry in the form of an object of class TCountries</returns>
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
        public static async Task<TCountries> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_SelectByFieldPaged");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_SelectAllCount");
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

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_SelectAllCount");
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
        /// <param name="field" type="TCountryFields">Field of the class TCountry</param>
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_ExistsByField");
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
        /// <param name="field" type="TCountryFields">Field of the class TCountry</param>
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


            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_ExistsByField");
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
        /// <param name="pk" type="TCountryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static bool Exists(TCountryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_ExistsByPrimaryKey");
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
        /// <param name="pk" type="TCountryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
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
        public static async Task<bool> ExistsAsync(TCountryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_ExistsByPrimaryKey");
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
        /// <param name="pk" type="TCountryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TCountry</returns>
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
        public static TCountry? SelectOneWithTStateProvincesUsingTCountryKey(TCountryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TCountry? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_SelectOneWithTStateProvincesUsingTCountryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TCountry(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TStateProvincesUsingTCountryKey = TStateProvince.PopulateObjectsFromReader(dr, databaseHelper);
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
        /// <param name="pk" type="TCountryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>object of class TCountry</returns>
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
        public static async Task<TCountry?> SelectOneWithTStateProvincesUsingTCountryKeyAsync(TCountryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            TCountry? obj = null;

            // Pass the values of all key parameters to the stored procedure.
            System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
            foreach (string nvcKey in nvc.Keys)
            {
                dh.AddParameter("@" + nvcKey, nvc[nvcKey]);
            }

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_SelectOneWithTStateProvincesUsingTCountryKey");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            if (dr.Read())
            {
                obj = new TCountry(databaseHelper);
                PopulateObjectFromReader(obj, dr);

                dr.NextResult();

                //Get the child records.
                obj.TStateProvincesUsingTCountryKey = TStateProvince.PopulateObjectsFromReader(dr, databaseHelper);
            }
            dr.Close();
            dh.Dispose();
            return obj;

        }

        /// <summary>
        /// This method will select record based on the unique key value
        /// </summary>
        ///
        /// <param name="code" type="string">code</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of class TCountry</returns>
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
        public static TCountry? SelectOneByUQ_TCountry_Code(string code, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'code' as parameter 'Code' of the stored procedure.
            dh.AddParameter("@Code", code);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_SelectByUQ_TCountry_Code");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountry obj = new(databaseHelper);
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
        /// This method will select record based on the unique key value
        /// </summary>
        ///
        /// <param name="name" type="string">name</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of class TCountry</returns>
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
        public static TCountry? SelectOneByUQ_TCountry_Name(string name, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'name' as parameter 'Name' of the stored procedure.
            dh.AddParameter("@Name", name);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_SelectByUQ_TCountry_Name");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountry obj = new(databaseHelper);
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
        /// <param name="code" type="string">code</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of class TCountry</returns>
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
        public static async Task<TCountry?> SelectOneByUQ_TCountry_CodeAsync(string code, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'code' as parameter 'Code' of the stored procedure.
            dh.AddParameter("@Code", code);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_SelectByUQ_TCountry_Code");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountry obj = new(databaseHelper);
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
        /// <param name="name" type="string">name</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of class TCountry</returns>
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
        public static async Task<TCountry?> SelectOneByUQ_TCountry_NameAsync(string name, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'name' as parameter 'Name' of the stored procedure.
            dh.AddParameter("@Name", name);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_SelectByUQ_TCountry_Name");
            DbDataReader dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountry obj = new(databaseHelper);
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
        /// <param name="code" type="string">code</param>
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
        public static bool DeleteOneByUQ_TCountry_Code(string code, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'code' as parameter 'Code' of the stored procedure.
            dh.AddParameter("@Code", code);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TCountry_DeleteByUQ_TCountry_Code");
            wasExecutionSuccessful = executionResult.WasSuccessful;

            //close connection
            dh.Dispose();
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will delete record based on the unique key value
        /// </summary>
        ///    
        /// <param name="name" type="string">name</param>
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
        public static bool DeleteOneByUQ_TCountry_Name(string name, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'name' as parameter 'Name' of the stored procedure.
            dh.AddParameter("@Name", name);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<int> executionResult = dh.ExecuteNonQuery("gsp_TCountry_DeleteByUQ_TCountry_Name");
            wasExecutionSuccessful = executionResult.WasSuccessful;

            //close connection
            dh.Dispose();
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously delete record based on the unique key value
        /// </summary>
        ///    
        /// <param name="code" type="string">code</param>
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
        public static async Task<bool> DeleteOneByUQ_TCountry_CodeAsync(string code, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'code' as parameter 'Code' of the stored procedure.
            dh.AddParameter("@Code", code);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TCountry_DeleteByUQ_TCountry_Code");
            wasExecutionSuccessful = executionResult.WasSuccessful;

            //close connection
            dh.Dispose();
            return wasExecutionSuccessful;

        }

        /// <summary>
        /// This method will asynchronously delete record based on the unique key value
        /// </summary>
        ///    
        /// <param name="name" type="string">name</param>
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
        public static async Task<bool> DeleteOneByUQ_TCountry_NameAsync(string name, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the value of 'name' as parameter 'Name' of the stored procedure.
            dh.AddParameter("@Name", name);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<int> executionResult = await dh.ExecuteNonQueryAsync("gsp_TCountry_DeleteByUQ_TCountry_Name");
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
        public bool UpsertUsingUQ_TCountry_Code(bool getBackValues = false)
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
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_UpsertUsingUQ_TCountry_Code");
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_UpsertUsingUQ_TCountry_Code");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TCountry_UpsertUsingUQ_TCountry_Code", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        public bool UpsertUsingUQ_TCountry_Name(bool getBackValues = false)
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
                    ExecutionResult<DbDataReader> executionResult = dh.ExecuteReader("gsp_TCountry_UpsertUsingUQ_TCountry_Name");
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
                    ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_UpsertUsingUQ_TCountry_Name");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TCountry_UpsertUsingUQ_TCountry_Name", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        public async Task<bool> UpsertUsingUQ_TCountry_CodeAsync(bool getBackValues = false)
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
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_UpsertUsingUQ_TCountry_Code");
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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_UpsertUsingUQ_TCountry_Code");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TCountry_UpsertUsingUQ_TCountry_Code", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        public async Task<bool> UpsertUsingUQ_TCountry_NameAsync(bool getBackValues = false)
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
                    ExecutionResult<DbDataReader> executionResult = await dh.ExecuteReaderAsync("gsp_TCountry_UpsertUsingUQ_TCountry_Name");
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
                    ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_UpsertUsingUQ_TCountry_Name");
                    wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TCountry_UpsertUsingUQ_TCountry_Name", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
        public static bool ExistsByUQ_TCountry_Code(string code, DatabaseHelper? databaseHelper = null)
        {

            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Code", code);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_ExistsByUQ_TCountry_Code");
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
        public static bool ExistsByUQ_TCountry_Name(string name, DatabaseHelper? databaseHelper = null)
        {

            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Name", name);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = dh.ExecuteScalar("gsp_TCountry_ExistsByUQ_TCountry_Name");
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
        public static async Task<bool> ExistsByUQ_TCountry_CodeAsync(string code, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Code", code);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_ExistsByUQ_TCountry_Code");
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
        public static async Task<bool> ExistsByUQ_TCountry_NameAsync(string name, DatabaseHelper? databaseHelper = null)
        {

            DatabaseHelper dh = new(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            //Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Name", name);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            ExecutionResult<object> executionResult = await dh.ExecuteScalarAsync("gsp_TCountry_ExistsByUQ_TCountry_Name");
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

        #endregion

        #region Methods (Private)

        /// <summary>
        /// Populates the fields of a single objects from the columns found in an open reader.
        /// </summary>
        /// <param name="obj" type="TCountry">Object of TCountry to populate</param>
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
        public static void PopulateObjectFromReader(TCountryBase obj, IDataReader rdr)
        {

            obj.Key = rdr.GetGuid(rdr.GetOrdinal(TCountryFields.Key));
            obj.Code = rdr.GetString(rdr.GetOrdinal(TCountryFields.Code));
            obj.Name = rdr.GetString(rdr.GetOrdinal(TCountryFields.Name));
            obj.PhoneCode = rdr.GetString(rdr.GetOrdinal(TCountryFields.PhoneCode));
            obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(TCountryFields.TStamp));
            obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(TCountryFields.DateCreated));
            obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(TCountryFields.CreatedBy));
            if (!rdr.IsDBNull(rdr.GetOrdinal(TCountryFields.LastUpdatedBy)))
            {
                obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(TCountryFields.LastUpdatedBy));
            }

            obj.Source = rdr.GetString(rdr.GetOrdinal(TCountryFields.Source));

        }

        /// <summary>
        /// Populates the fields for multiple objects from the columns found in an open reader.
        /// </summary>
        ///
        /// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of TCountries</returns>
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
        public static TCountries PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
        {
            TCountries list = new();

            while (rdr.Read())
            {
                TCountry obj = new(databaseHelper);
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
        /// <returns>Object of TCountries</returns>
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
        internal static TCountries PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper)
        {

            TCountries list = new();

            if (rdr.Read())
            {
                TCountry obj = new(databaseHelper);
                PopulateObjectFromReader(obj, rdr);
                list.Add(obj);
                while (rdr.Read())
                {
                    obj = new TCountry(databaseHelper);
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
        /// Populates the parameters for the TCountry table stored procedures.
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

            // Pass the value of '_code' as parameter 'Code' of the stored procedure.
            dh.AddParameter("@Code", _code);

            // Pass the value of '_name' as parameter 'Name' of the stored procedure.
            dh.AddParameter("@Name", _name);

            // Pass the value of '_phoneCode' as parameter 'PhoneCode' of the stored procedure.
            dh.AddParameter("@PhoneCode", _phoneCode);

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
