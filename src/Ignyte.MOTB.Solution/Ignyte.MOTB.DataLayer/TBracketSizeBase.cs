//
// Class	:	TBracketSizeBase.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.10.3)
// Date		:	2024-10-23 09:55:20
//

using System;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.DataLayer
{

	/// <summary>
	/// Class for the properties of the object
	/// </summary>
	public partial class TBracketSizeFields
	{
		public const string Key                       = "Key";
		public const string Size                      = "Size";
		public const string TStamp                    = "TStamp";
		public const string DateCreated               = "DateCreated";
		public const string CreatedBy                 = "CreatedBy";
		public const string LastUpdatedBy             = "LastUpdatedBy";
		public const string Source                    = "Source";
	}
	
	/// <summary>
	/// Data access class for the "TBracketSize" table.
	/// </summary>
	[Serializable]
	public class TBracketSizeBase
	{
		
		#region Class Level Variables
		
		private DatabaseHelper? _databaseHelper = null;
    
		private Guid?          	_key                     	= null;
		private int            	_size                    	= 0;
		private DateTime?      	_tStamp                  	= null;
		private DateTime?      	_dateCreated             	= null;
		private string?        	_createdBy               	= null;
		private string?        	_lastUpdatedBy           	= null;
		private string?        	_source                  	= null;
		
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
		public TBracketSizeBase(DatabaseHelper? databaseHelper = null) { 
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
		/// This property is mapped to the "Size" field.  Mandatory.
		/// </summary>
		public int Size
		{
			get 
			{ 
				return _size;
			}
			set 
			{
			
				_size = value; 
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
      		
		//This property is related to the table name that exist in database
		public static string TableName
		{
			get 
			{ 
				  return "TBracketSize";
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
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public virtual bool Insert(bool getBackValues = false)
		{
			
			bool wasExecutionSuccessful = false;      
			DbDataReader? dr = null;
			DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			PopulateDatabaseHelperParameters(dh);
			
			try
			{
			    if (!getBackValues && !dh.ShouldUseBackupServer)
			    {
				     var executionResult = dh.ExecuteScalar("gsp_TBracketSize_Insert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server
			    {
				      var executionResult = dh.ExecuteReader("gsp_TBracketSize_Insert");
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
						 
					     dh.ExecuteScalarOnBackupServer("gsp_TBracketSize_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
				    }
				    catch(Exception ex)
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
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public virtual async Task<bool> InsertAsync(bool getBackValues = false) 
		{
			
			bool wasExecutionSuccessful = false;      
			DbDataReader? dr = null;
			DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			PopulateDatabaseHelperParameters(dh);
			
			try
			{
			    if (!getBackValues && !dh.ShouldUseBackupServer)
			    {
				     var executionResult = await dh.ExecuteScalarAsync("gsp_TBracketSize_Insert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server 
			    {
				      var executionResult = await dh.ExecuteReaderAsync("gsp_TBracketSize_Insert");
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
						
					    await dh.ExecuteScalarOnBackupServerAsync("gsp_TBracketSize_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
				    }
				    catch(Exception ex)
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
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public virtual bool Update() 
		{
			
            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			PopulateDatabaseHelperParameters(dh);
			try
            {
                //Try Primary Server
                var executionResult = dh.ExecuteScalar("gsp_TBracketSize_Update");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TBracketSize_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public virtual async Task<bool> UpdateAsync() 
		{
			
            bool wasExecutionSuccessful = false;
			DbDataReader? dr = null;
            DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			PopulateDatabaseHelperParameters(dh);
			try
            {
                //Try Primary Server
                var executionResult = await dh.ExecuteScalarAsync("gsp_TBracketSize_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TBracketSize_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			10-23-2024 9:55:20 AM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public virtual bool Upsert(bool getBackValues = false) 
		{
			bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
			DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			
			PopulateDatabaseHelperParameters(dh);
			
			try
			{
			    if (!getBackValues && !dh.ShouldUseBackupServer)
			    {
				     var executionResult = dh.ExecuteScalar("gsp_TBracketSize_Upsert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server
			    {
				      var executionResult = dh.ExecuteReader("gsp_TBracketSize_Upsert");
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
						 
					     dh.ExecuteScalarOnBackupServer("gsp_TBracketSize_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
				    }
				    catch(Exception ex)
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
		/// DLGenerator			10-23-2024 9:55:20 AM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public virtual async Task<bool> UpsertAsync(bool getBackValues = false) 
		{
			bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
			DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			
			PopulateDatabaseHelperParameters(dh);
						
			try
			{
			    if (!getBackValues && !dh.ShouldUseBackupServer)
			    {
				     var executionResult = await dh.ExecuteScalarAsync("gsp_TBracketSize_Upsert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server 
			    {
				      var executionResult = await dh.ExecuteReaderAsync("gsp_TBracketSize_Upsert");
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
						
					    await dh.ExecuteScalarOnBackupServerAsync("gsp_TBracketSize_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
				    }
				    catch(Exception ex)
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
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public virtual bool Delete() 
		{
			      
            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			// Pass the value of '_key' as parameter 'Key' of the stored procedure.
			if (_key is not null)
				dh.AddParameter("@Key", _key );
			else
				dh.AddParameter("@Key", DBNull.Value );
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			try
            {
                //Try Primary Server
                var executionResult = dh.ExecuteScalar("gsp_TBracketSize_Delete");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TBracketSize_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public virtual async Task<bool> DeleteAsync() 
		{
			      
            bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			// Pass the value of '_key' as parameter 'Key' of the stored procedure.
			if (_key is not null)
				dh.AddParameter("@Key", _key);
			else
				dh.AddParameter("@Key", DBNull.Value );
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			try
            {
                //Try Primary Server
                var executionResult = await dh.ExecuteScalarAsync("gsp_TBracketSize_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TBracketSize_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TBracketSizePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Delete(TBracketSizePrimaryKey pk, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey, nvc[nvcKey] );
			}
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
   			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
   
			try
            {
                //Try Primary Server
                var executionResult = dh.ExecuteScalar("gsp_TBracketSize_Delete");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TBracketSize_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TBracketSizePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAsync(TBracketSizePrimaryKey pk, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey, nvc[nvcKey] );
			}
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
   			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
   
			try
            {
                //Try Primary Server
                var executionResult = await dh.ExecuteScalarAsync("gsp_TBracketSize_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TBracketSize_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="field" type="TBracketSizeFields">Field of the class TBracketSize</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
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
                var executionResult = dh.ExecuteScalar("gsp_TBracketSize_DeleteByField");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TBracketSize_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="field" type="TBracketSizeFields">Field of the class TBracketSize</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TBracketSize_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TBracketSize_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TBracketSizePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TBracketSize</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TBracketSize? SelectOne(TBracketSizePrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey, nvc[nvcKey] );
			}
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TBracketSize_SelectbyPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				TBracketSize obj = new TBracketSize(databaseHelper);	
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
		/// <param name="pk" type="TBracketSizePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TBracketSize</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TBracketSize?> SelectOneAsync(TBracketSizePrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey, nvc[nvcKey] );
			}
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TBracketSize_SelectbyPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				TBracketSize obj = new TBracketSize(databaseHelper);	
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
		/// <returns>list of objects of class TBracketSize in the form of object of TBracketSizes </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TBracketSizes SelectAll(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TBracketSize_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TBracketSizes list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TBracketSize in the form of object of TBracketSizes </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TBracketSizes> SelectAllAsync(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TBracketSize_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TBracketSizes list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// Deprecated. Use SelectByField(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TBracketSize</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TBracketSize in the form of an object of class TBracketSizes</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TBracketSizes SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return SelectByField(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TBracketSize</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TBracketSize in the form of an object of class TBracketSizes</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TBracketSizes> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TBracketSize</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TBracketSize in the form of an object of class TBracketSizes</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TBracketSizes SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Field", field);
			dh.AddParameter("@Value", fieldValue);
			if (fieldValue2 is not null)
			    dh.AddParameter("@Value2", fieldValue2);
			else
			  dh.AddParameter("@Value2", DBNull.Value);
			dh.AddParameter("@Operation", OperationCollection.Operation[(int)typeOperation] );
			
			// Optional OrderBy field and direction parameters
			if (!string.IsNullOrEmpty(orderByField))
			{{
			    dh.AddParameter("@OrderByField", orderByField);
			    dh.AddParameter("@OrderByDirection", orderByDirection);
			}}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TBracketSize_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TBracketSizes list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TBracketSize</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TBracketSize in the form of an object of class TBracketSizes</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TBracketSizes> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Field",field);
			dh.AddParameter("@Value", fieldValue);
			if (fieldValue2 is not null)
			    dh.AddParameter("@Value2", fieldValue2);
			else
			  dh.AddParameter("@Value2", DBNull.Value);
			dh.AddParameter("@Operation", OperationCollection.Operation[(int)typeOperation] );
			
			// Optional OrderBy field and direction parameters
			if (!string.IsNullOrEmpty(orderByField))
			{{
			    dh.AddParameter("@OrderByField", orderByField);
			    dh.AddParameter("@OrderByDirection", orderByDirection);
			}}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TBracketSize_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TBracketSizes list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TBracketSize in the form of object of TBracketSizes </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TBracketSizes SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TBracketSize_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TBracketSizes list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TBracketSize in the form of object of TBracketSizes </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TBracketSizes> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
            dh.AddParameter("@OrderByStatement", orderByStatement);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TBracketSize_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TBracketSizes list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// This method will return a list of objects representing the specified number of entries from the specified record number in the table 
		/// using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TBracketSize</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TBracketSize in the form of an object of class TBracketSizes</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TBracketSizes SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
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
			
			var executionResult = dh.ExecuteReader("gsp_TBracketSize_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TBracketSizes list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// This method will asynchronously return a list of objects representing the specified number of entries from the specified record number in the table 
		/// using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TBracketSize</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TBracketSize in the form of an object of class TBracketSizes</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TBracketSizes> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TBracketSize_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TBracketSizes list = PopulateObjectsFromReader(dr, dh);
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
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCount(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);			
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteScalar("gsp_TBracketSize_SelectAllCount");
			var obj = executionResult.Result;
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
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountAsync(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);			
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TBracketSize_SelectAllCount");
			var obj = executionResult.Result;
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
		/// <param name="field" type="TBracketSizeFields">Field of the class TBracketSize</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool ExistsByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			
			bool wasExecutionSuccessful = false;
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			
			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Field", field);
			dh.AddParameter("@Value", fieldValue);
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteScalar("gsp_TBracketSize_ExistsByField");
			var obj = executionResult.Result;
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
		/// <param name="field" type="TBracketSizeFields">Field of the class TBracketSize</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			
			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Field", field);
			dh.AddParameter("@Value", fieldValue);
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			

			var executionResult = await dh.ExecuteScalarAsync("gsp_TBracketSize_ExistsByField");
			var obj = executionResult.Result;
            var wasExecutionSuccessful = executionResult.WasSuccessful;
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
		/// <param name="pk" type="TBracketSizePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Exists(TBracketSizePrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			
			bool wasExecutionSuccessful = false;
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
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
			
			var executionResult = dh.ExecuteScalar("gsp_TBracketSize_ExistsByPrimaryKey");
			var obj = executionResult.Result;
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
		/// <param name="pk" type="TBracketSizePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsAsync(TBracketSizePrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TBracketSize_ExistsByPrimaryKey");
			var obj = executionResult.Result;
            var wasExecutionSuccessful = executionResult.WasSuccessful;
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
		/// <param name="obj" type="TBracketSize">Object of TBracketSize to populate</param>
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static void PopulateObjectFromReader(TBracketSizeBase obj,IDataReader rdr) 
		{

			obj.Key = rdr.GetGuid(rdr.GetOrdinal(TBracketSizeFields.Key));
			obj.Size = rdr.GetInt32(rdr.GetOrdinal(TBracketSizeFields.Size));
			obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(TBracketSizeFields.TStamp));
			obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(TBracketSizeFields.DateCreated));
			obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(TBracketSizeFields.CreatedBy));
			if (!rdr.IsDBNull(rdr.GetOrdinal(TBracketSizeFields.LastUpdatedBy)))
			{
				obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(TBracketSizeFields.LastUpdatedBy));
			}
			
			obj.Source = rdr.GetString(rdr.GetOrdinal(TBracketSizeFields.Source));

		}

		/// <summary>
		/// Populates the fields for multiple objects from the columns found in an open reader.
		/// </summary>
		///
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of TBracketSizes</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TBracketSizes PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
		{
			TBracketSizes list = new TBracketSizes();
			
			while (rdr.Read())
			{
				TBracketSize obj = new TBracketSize(databaseHelper);
				PopulateObjectFromReader(obj,rdr);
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
		/// <returns>Object of TBracketSizes</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		internal static TBracketSizes PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper) 
		{

			TBracketSizes list = new TBracketSizes();
			
            if (rdr.Read())
			{
				TBracketSize obj = new TBracketSize(databaseHelper);
				PopulateObjectFromReader(obj, rdr);
				list.Add(obj);
				while (rdr.Read())
				{
					obj = new TBracketSize(databaseHelper);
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
		/// Populates the parameters for the TBracketSize table stored procedures.
		/// </summary>
		///
		/// <param name="dh" type="DatabaseHelper">DatabaseHelper to populate parameters on</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			10-23-2024 9:55:20 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		internal void PopulateDatabaseHelperParameters(DatabaseHelper dh)
		{
			// Pass the value of '_key' as parameter 'Key' of the stored procedure.
			if(_key is not null)
			  dh.AddParameter("@Key", _key);
			else
			  dh.AddParameter("@Key", DBNull.Value );

			// Pass the value of '_size' as parameter 'Size' of the stored procedure.
			dh.AddParameter("@Size", _size);

			// Pass the value of '_tStamp' as parameter 'TStamp' of the stored procedure.
			if(_tStamp is not null)
			  dh.AddParameter("@TStamp", _tStamp);
			else
			  dh.AddParameter("@TStamp", DBNull.Value );

			// Pass the value of '_dateCreated' as parameter 'DateCreated' of the stored procedure.
			if(_dateCreated is not null)
			  dh.AddParameter("@DateCreated", _dateCreated);
			else
			  dh.AddParameter("@DateCreated", DBNull.Value );

			// Pass the value of '_createdBy' as parameter 'CreatedBy' of the stored procedure.
			if(_createdBy is not null)
			  dh.AddParameter("@CreatedBy", _createdBy);
			else
			  dh.AddParameter("@CreatedBy", DBNull.Value );

			// Pass the value of '_lastUpdatedBy' as parameter 'LastUpdatedBy' of the stored procedure.
			if(_lastUpdatedBy is not null)
			  dh.AddParameter("@LastUpdatedBy", _lastUpdatedBy);
			else
			  dh.AddParameter("@LastUpdatedBy", DBNull.Value );

			// Pass the value of '_source' as parameter 'Source' of the stored procedure.
			if(_source is not null)
			  dh.AddParameter("@Source", _source);
			else
			  dh.AddParameter("@Source", DBNull.Value );

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			

		}

	
	#endregion

	}
}
