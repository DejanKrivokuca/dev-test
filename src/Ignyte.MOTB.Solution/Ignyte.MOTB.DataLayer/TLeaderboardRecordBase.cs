//
// Class	:	TLeaderboardRecordBase.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.14.3)
// Date		:	2/6/2026 12:23:21 PM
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
	public partial class TLeaderboardRecordFields
	{
		public const string Key                       = "Key";
		public const string TOfficialTournamentToGameTypeKey = "TOfficialTournamentToGameTypeKey";
		public const string TTraditionalEntryKey      = "TTraditionalEntryKey";
		public const string TFantasyEntryKey          = "TFantasyEntryKey";
		public const string TRandomPickEntryKey       = "TRandomPickEntryKey";
		public const string TIdentityUserId           = "TIdentityUserId";
		public const string EntryName                 = "EntryName";
		public const string TournamentName            = "TournamentName";
		public const string Username                  = "Username";
		public const string Points                    = "Points";
		public const string Position                  = "Position";
		public const string DateLastUpdated           = "DateLastUpdated";
		public const string TStamp                    = "TStamp";
		public const string DateCreated               = "DateCreated";
		public const string CreatedBy                 = "CreatedBy";
		public const string LastUpdatedBy             = "LastUpdatedBy";
		public const string Source                    = "Source";
		public const string PossiblePoints            = "PossiblePoints";
	}
	
	/// <summary>
	/// Data access class for the "TLeaderboardRecord" table.
	/// </summary>
	[Serializable]
	public class TLeaderboardRecordBase
	{
		
		#region Class Level Variables
		
		private DatabaseHelper? _databaseHelper = null;
    
		private Guid?          	_key                     	= null;
		private Guid           	_tOfficialTournamentToGameTypeKey	= Guid.Empty;
		private Guid?          	_tTraditionalEntryKey    	= null;
		private Guid?          	_tFantasyEntryKey        	= null;
		private Guid?          	_tRandomPickEntryKey     	= null;
		private Guid           	_tIdentityUserId         	= Guid.Empty;
		private string         	_entryName               	= string.Empty;
		private string         	_tournamentName          	= string.Empty;
		private string         	_username                	= string.Empty;
		private int            	_points                  	= 0;
		private int            	_position                	= 0;
		private DateTime       	_dateLastUpdated         	= DateTime.Now;
		private DateTime?      	_tStamp                  	= null;
		private DateTime?      	_dateCreated             	= null;
		private string?        	_createdBy               	= null;
		private string?        	_lastUpdatedBy           	= null;
		private string?        	_source                  	= null;
		private int?           	_possiblePoints          	= 0;

		private TLeaderboardRecordPerRounds? _tLeaderboardRecordPerRoundsTLeaderboardRecordKey = null;
		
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
		public TLeaderboardRecordBase(DatabaseHelper? databaseHelper = null) { 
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
		public Guid TOfficialTournamentToGameTypeKey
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
		public Guid? TTraditionalEntryKey
		{
			get 
			{ 
				return _tTraditionalEntryKey;
			}
			set 
			{
			
				_tTraditionalEntryKey = value; 
			}
		}
      

		
		/// <summary>
		/// The foreign key connected with another persistent object. If null, the database will use the default value.
		/// </summary>
		public Guid? TFantasyEntryKey
		{
			get 
			{ 
				return _tFantasyEntryKey;
			}
			set 
			{
			
				_tFantasyEntryKey = value; 
			}
		}
      

		
		/// <summary>
		/// The foreign key connected with another persistent object. If null, the database will use the default value.
		/// </summary>
		public Guid? TRandomPickEntryKey
		{
			get 
			{ 
				return _tRandomPickEntryKey;
			}
			set 
			{
			
				_tRandomPickEntryKey = value; 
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
		/// This property is mapped to the "EntryName" field. Length must be between 0 and 50 characters. Mandatory.
		/// </summary>
		public string EntryName
		{
			get 
			{ 
				return _entryName.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 50)
					throw new ArgumentException("EntryName length must be between 0 and 50 characters.");
				
				if (value is not null)
				{		           
					_entryName = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "TournamentName" field. Length must be between 0 and 125 characters. Mandatory.
		/// </summary>
		public string TournamentName
		{
			get 
			{ 
				return _tournamentName.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 125)
					throw new ArgumentException("TournamentName length must be between 0 and 125 characters.");
				
				if (value is not null)
				{		           
					_tournamentName = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "Username" field. Length must be between 0 and 25 characters. Mandatory.
		/// </summary>
		public string Username
		{
			get 
			{ 
				return _username.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 25)
					throw new ArgumentException("Username length must be between 0 and 25 characters.");
				
				if (value is not null)
				{		           
					_username = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "Points" field.  Mandatory.
		/// </summary>
		public int Points
		{
			get 
			{ 
				return _points;
			}
			set 
			{
			
				_points = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "Position" field.  Mandatory.
		/// </summary>
		public int Position
		{
			get 
			{ 
				return _position;
			}
			set 
			{
			
				_position = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "DateLastUpdated" field.  Mandatory.
		/// </summary>
		public DateTime DateLastUpdated
		{
			get 
			{ 
				return _dateLastUpdated;
			}
			set 
			{
			
				_dateLastUpdated = value; 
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
		/// This property is mapped to the "PossiblePoints" field.  If null, the database will use the default value.
		/// </summary>
		public int? PossiblePoints
		{
			get 
			{ 
				return _possiblePoints;
			}
			set 
			{
			
				_possiblePoints = value; 
			}
		}
      

		/// <summary>
		/// Provides access to the related table 'TLeaderboardRecordPerRound'
		/// </summary>
		public TLeaderboardRecordPerRounds? TLeaderboardRecordPerRoundsUsingTLeaderboardRecordKey
		{
			get 
			{
				if (_tLeaderboardRecordPerRoundsTLeaderboardRecordKey is null && Key is not null)
				{
					_tLeaderboardRecordPerRoundsTLeaderboardRecordKey = new TLeaderboardRecordPerRounds();
					_tLeaderboardRecordPerRoundsTLeaderboardRecordKey = TLeaderboardRecordPerRound.SelectAllByForeignKeyTLeaderboardRecordKey(new TLeaderboardRecordPrimaryKey(Key), _databaseHelper);
				}                
				return _tLeaderboardRecordPerRoundsTLeaderboardRecordKey; 
			}
			set 
			{
				  _tLeaderboardRecordPerRoundsTLeaderboardRecordKey = value;
			}
		}		
		//This property is related to the table name that exist in database
		public static string TableName
		{
			get 
			{ 
				  return "TLeaderboardRecord";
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
				     var executionResult = dh.ExecuteScalar("gsp_TLeaderboardRecord_Insert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server
			    {
				      var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_Insert");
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
						 
					     dh.ExecuteScalarOnBackupServer("gsp_TLeaderboardRecord_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
				     var executionResult = await dh.ExecuteScalarAsync("gsp_TLeaderboardRecord_Insert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server 
			    {
				      var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_Insert");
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
						
					    await dh.ExecuteScalarOnBackupServerAsync("gsp_TLeaderboardRecord_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TLeaderboardRecord_Update");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TLeaderboardRecord_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TLeaderboardRecord_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TLeaderboardRecord_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			02/06/2026 12:23:21 PM		Created function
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
				     var executionResult = dh.ExecuteScalar("gsp_TLeaderboardRecord_Upsert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server
			    {
				      var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_Upsert");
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
						 
					     dh.ExecuteScalarOnBackupServer("gsp_TLeaderboardRecord_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			02/06/2026 12:23:21 PM		Created function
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
				     var executionResult = await dh.ExecuteScalarAsync("gsp_TLeaderboardRecord_Upsert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server 
			    {
				      var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_Upsert");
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
						
					    await dh.ExecuteScalarOnBackupServerAsync("gsp_TLeaderboardRecord_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TLeaderboardRecord_Delete");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TLeaderboardRecord_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TLeaderboardRecord_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TLeaderboardRecord_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TLeaderboardRecordPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Delete(TLeaderboardRecordPrimaryKey pk, DatabaseHelper? databaseHelper = null) 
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
                var executionResult = dh.ExecuteScalar("gsp_TLeaderboardRecord_Delete");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TLeaderboardRecord_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TLeaderboardRecordPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAsync(TLeaderboardRecordPrimaryKey pk, DatabaseHelper? databaseHelper = null) 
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TLeaderboardRecord_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TLeaderboardRecord_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="field" type="TLeaderboardRecordFields">Field of the class TLeaderboardRecord</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TLeaderboardRecord_DeleteByField");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TLeaderboardRecord_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="field" type="TLeaderboardRecordFields">Field of the class TLeaderboardRecord</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TLeaderboardRecord_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TLeaderboardRecord_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TLeaderboardRecordPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecord</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecord? SelectOne(TLeaderboardRecordPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectByPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				TLeaderboardRecord obj = new TLeaderboardRecord(databaseHelper);	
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
		/// <param name="pk" type="TLeaderboardRecordPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecord</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecord?> SelectOneAsync(TLeaderboardRecordPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectByPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				TLeaderboardRecord obj = new TLeaderboardRecord(databaseHelper);	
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
		/// <returns>list of objects of class TLeaderboardRecord in the form of object of TLeaderboardRecords </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAll(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			dh.AddParameter("@whereClause", DBNull.Value);
			dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);	
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TLeaderboardRecords list = PopulateObjectsFromReader(dr, dh);
			foreach (var entity in list)
            {
				entity._databaseHelper = null;
            }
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
		/// <returns>list of objects of class TLeaderboardRecord in the form of object of TLeaderboardRecords </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllAsync(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			dh.AddParameter("@whereClause", DBNull.Value);
			dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);	
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TLeaderboardRecords list = PopulateObjectsFromReader(dr, dh);
			foreach (var entity in list)
            {
				entity._databaseHelper = null;
            }
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// This method will return a filtered list of objects representing all records in the table.
		/// </summary>
		///
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		/// <param name="queryBuilderFunc" type="Func<IWhereStage, IOrderStage>">A function that accepts an `IWhereStage` to build a query using the fluent API.</param>
		/// <param name="numberOfRecordsToReturn" type="int?">Specify the count for the records to be return, default all records.</param>
		///
		/// <returns>list of objects of class TLeaderboardRecord in the form of object of TLeaderboardRecords </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAll(Func<IWhereStage, IOrderStage> queryBuilderFunc, int? numberOfRecordsToReturn = null, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			var builder = new QueryBuilder();
            queryBuilderFunc(builder);
            string query = builder.Build().ToString();
			
			// Pass the specified field and its value to the stored procedure.
			if (!string.IsNullOrEmpty(query))
			    dh.AddParameter("@whereClause", query);
			else
			    dh.AddParameter("@whereClause", DBNull.Value);
			
			if (numberOfRecordsToReturn is not null)
			    dh.AddParameter("@numberOfRecordsToReturn", numberOfRecordsToReturn);
			else
			    dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TLeaderboardRecords list = PopulateObjectsFromReader(dr, dh);
			foreach (var entity in list)
            {
				entity._databaseHelper = null;
            }
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// This method will asynchronously return a filtered list of objects representing all records in the table.
		/// </summary>
		///
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		/// <param name="queryBuilderFunc" type="Func<IWhereStage, IOrderStage>">A function that accepts an `IWhereStage` to build a query using the fluent API.</param>
		/// <param name="numberOfRecordsToReturn" type="int?">Specify the count for the records to be return, default all records.</param>
		///
		/// <returns>list of objects of class TLeaderboardRecord in the form of object of TLeaderboardRecords </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllAsync(Func<IWhereStage, IOrderStage> queryBuilderFunc, int? numberOfRecordsToReturn = null, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			var builder = new QueryBuilder();
            queryBuilderFunc(builder);
            string query = builder.Build().ToString();
			
			// Pass the specified field and its value to the stored procedure.
			if (!string.IsNullOrEmpty(query))
			    dh.AddParameter("@whereClause", query);
			else
			    dh.AddParameter("@whereClause", DBNull.Value);
			
			if (numberOfRecordsToReturn is not null)
			    dh.AddParameter("@numberOfRecordsToReturn", numberOfRecordsToReturn);
			else
			    dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TLeaderboardRecords list = PopulateObjectsFromReader(dr, dh);
			foreach (var entity in list)
            {
				entity._databaseHelper = null;
            }	
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// Deprecated. Use SelectByField(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TLeaderboardRecord</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TLeaderboardRecord in the form of an object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return SelectByField(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TLeaderboardRecord</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TLeaderboardRecord in the form of an object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TLeaderboardRecord</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TLeaderboardRecord in the form of an object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TLeaderboardRecords list = PopulateObjectsFromReader(dr, dh);
			foreach (var entity in list)
            {
				entity._databaseHelper = null;
            }
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TLeaderboardRecord</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TLeaderboardRecord in the form of an object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TLeaderboardRecords list = PopulateObjectsFromReader(dr, dh);
			foreach (var entity in list)
            {
				entity._databaseHelper = null;
            }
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
		/// <returns>list of objects of class TLeaderboardRecord in the form of object of TLeaderboardRecords </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TLeaderboardRecords list = PopulateObjectsFromReader(dr, dh);
			foreach (var entity in list)
            {
				entity._databaseHelper = null;
            }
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
		/// <returns>list of objects of class TLeaderboardRecord in the form of object of TLeaderboardRecords </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TLeaderboardRecords list = PopulateObjectsFromReader(dr, dh);
			foreach (var entity in list)
            {
				entity._databaseHelper = null;
            }
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// This method will return a list of objects representing the specified number of entries from the specified record number in the table 
		/// using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TLeaderboardRecord</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TLeaderboardRecord in the form of an object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TLeaderboardRecords list = PopulateObjectsFromReader(dr, dh);
			foreach (var entity in list)
            {
				entity._databaseHelper = null;
            }
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// This method will asynchronously return a list of objects representing the specified number of entries from the specified record number in the table 
		/// using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TLeaderboardRecord</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TLeaderboardRecord in the form of an object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TLeaderboardRecords list = PopulateObjectsFromReader(dr, dh);
			foreach (var entity in list)
            {
				entity._databaseHelper = null;
            }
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
			
			var executionResult = dh.ExecuteScalar("gsp_TLeaderboardRecord_SelectAllCount");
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TLeaderboardRecord_SelectAllCount");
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
		/// <param name="field" type="TLeaderboardRecordFields">Field of the class TLeaderboardRecord</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
			
			var executionResult = dh.ExecuteScalar("gsp_TLeaderboardRecord_ExistsByField");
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
		/// <param name="field" type="TLeaderboardRecordFields">Field of the class TLeaderboardRecord</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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
			

			var executionResult = await dh.ExecuteScalarAsync("gsp_TLeaderboardRecord_ExistsByField");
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
		/// <param name="pk" type="TLeaderboardRecordPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Exists(TLeaderboardRecordPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteScalar("gsp_TLeaderboardRecord_ExistsByPrimaryKey");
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
		/// <param name="pk" type="TLeaderboardRecordPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsAsync(TLeaderboardRecordPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TLeaderboardRecord_ExistsByPrimaryKey");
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
		/// This method will return an object representing the record matching the primary key information specified.
		/// </summary>
		///
		/// <param name="key" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecord</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecord? SelectOne(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TLeaderboardRecordPrimaryKey(key);
			return SelectOne(pk, databaseHelper);
		}

		/// <summary>
		/// This method will asynchronously return an object representing the record matching the primary key information specified.
		/// </summary>
		///
		/// <param name="key" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecord</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecord?> SelectOneAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TLeaderboardRecordPrimaryKey(key);
			return await SelectOneAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will Delete one row from the database using the primary key information
		/// </summary>
		///
		/// <param name="key" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Delete(Guid? key, DatabaseHelper? databaseHelper = null) 
		{
			var pk = new TLeaderboardRecordPrimaryKey(key);
			return Delete(pk, databaseHelper);
		}

		/// <summary>
		/// This method will asynchronously Delete one row from the database using the primary key information
		/// </summary>
		///
		/// <param name="key" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAsync(Guid? key, DatabaseHelper? databaseHelper = null) 
		{
			var pk = new TLeaderboardRecordPrimaryKey(key);
			return await DeleteAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will check if a row exists in the table using the value of the primary key
		/// </summary>
		///
		/// <param name="key" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Exists(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TLeaderboardRecordPrimaryKey(key);
			return Exists(pk, databaseHelper);
		}

		/// <summary>
		/// This method will asynchronously check if a row exists in the table using the value of the primary key
		/// </summary>
		///
		/// <param name="key" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TLeaderboardRecordPrimaryKey(key);
			return await ExistsAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TLeaderboardRecordPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecord</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecord? SelectOneWithTLeaderboardRecordPerRoundsUsingTLeaderboardRecordKey(TLeaderboardRecordPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecord? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectOneWithTLeaderboardRecordPerRoundsUsingTLeaderboardRecordKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TLeaderboardRecord(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TLeaderboardRecordPerRoundsUsingTLeaderboardRecordKey = TLeaderboardRecordPerRound.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TLeaderboardRecordPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecord</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecord?> SelectOneWithTLeaderboardRecordPerRoundsUsingTLeaderboardRecordKeyAsync(TLeaderboardRecordPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecord? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectOneWithTLeaderboardRecordPerRoundsUsingTLeaderboardRecordKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TLeaderboardRecord(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TLeaderboardRecordPerRoundsUsingTLeaderboardRecordKey = TLeaderboardRecordPerRound.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="key" type="TLeaderboardRecordPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecord</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecord? SelectOneWithTLeaderboardRecordPerRoundsUsingTLeaderboardRecordKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TLeaderboardRecordPrimaryKey(key);
			return SelectOneWithTLeaderboardRecordPerRoundsUsingTLeaderboardRecordKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TLeaderboardRecordPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecord</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecord?> SelectOneWithTLeaderboardRecordPerRoundsUsingTLeaderboardRecordKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TLeaderboardRecordPrimaryKey(key);
			return await SelectOneWithTLeaderboardRecordPerRoundsUsingTLeaderboardRecordKeyAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTFantasyEntryKey(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllByForeignKeyTFantasyEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTFantasyEntryKeyAsync(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllByForeignKeyTFantasyEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTFantasyEntryKey(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllCountByForeignKeyTFantasyEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			int count = 0;
			using (DataTable dt = new DataTable())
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
		/// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTFantasyEntryKeyAsync(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllCountByForeignKeyTFantasyEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			int count = 0;
			using (DataTable dt = new DataTable())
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
		/// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTFantasyEntryKeyPaged(TFantasyEntryPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			dh.AddParameter("@PageSize",pageSize);
			dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement );
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllByForeignKeyTFantasyEntryKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTFantasyEntryKeyPagedAsync(TFantasyEntryPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			dh.AddParameter("@PageSize",pageSize);
			dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement );
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllByForeignKeyTFantasyEntryKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTFantasyEntryKey(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			try
            {
                //Try Primary Server
                var executionResult = dh.ExecuteNonQuery("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTFantasyEntryKey");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTFantasyEntryKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTFantasyEntryKeyAsync(TFantasyEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = await dh.ExecuteNonQueryAsync("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTFantasyEntryKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTFantasyEntryKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllByForeignKeyTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllByForeignKeyTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllCountByForeignKeyTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			int count = 0;
			using (DataTable dt = new DataTable())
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
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllCountByForeignKeyTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			int count = 0;
			using (DataTable dt = new DataTable())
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
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTIdentityUserIdPaged(TIdentityUserPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			dh.AddParameter("@PageSize",pageSize);
			dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement );
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllByForeignKeyTIdentityUserIdPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTIdentityUserIdPagedAsync(TIdentityUserPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			dh.AddParameter("@PageSize",pageSize);
			dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement );
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllByForeignKeyTIdentityUserIdPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			try
            {
                //Try Primary Server
                var executionResult = dh.ExecuteNonQuery("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTIdentityUserId");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTIdentityUserId", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = await dh.ExecuteNonQueryAsync("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTIdentityUserId");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTIdentityUserId", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTOfficialTournamentToGameTypeKey(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllByForeignKeyTOfficialTournamentToGameTypeKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyAsync(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllByForeignKeyTOfficialTournamentToGameTypeKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			int count = 0;
			using (DataTable dt = new DataTable())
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
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKeyAsync(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			int count = 0;
			using (DataTable dt = new DataTable())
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
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged(TOfficialTournamentToGameTypePrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			dh.AddParameter("@PageSize",pageSize);
			dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement );
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPagedAsync(TOfficialTournamentToGameTypePrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			dh.AddParameter("@PageSize",pageSize);
			dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement );
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			try
            {
                //Try Primary Server
                var executionResult = dh.ExecuteNonQuery("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTOfficialTournamentToGameTypeKeyAsync(TOfficialTournamentToGameTypePrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = await dh.ExecuteNonQueryAsync("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTRandomPickEntryKey(TRandomPickEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllByForeignKeyTRandomPickEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTRandomPickEntryKeyAsync(TRandomPickEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllByForeignKeyTRandomPickEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTRandomPickEntryKey(TRandomPickEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllCountByForeignKeyTRandomPickEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			int count = 0;
			using (DataTable dt = new DataTable())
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
		/// <param name="pk" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTRandomPickEntryKeyAsync(TRandomPickEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllCountByForeignKeyTRandomPickEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			int count = 0;
			using (DataTable dt = new DataTable())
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
		/// <param name="pk" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTRandomPickEntryKeyPaged(TRandomPickEntryPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			dh.AddParameter("@PageSize",pageSize);
			dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement );
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllByForeignKeyTRandomPickEntryKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTRandomPickEntryKeyPagedAsync(TRandomPickEntryPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			dh.AddParameter("@PageSize",pageSize);
			dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement );
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllByForeignKeyTRandomPickEntryKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTRandomPickEntryKey(TRandomPickEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			try
            {
                //Try Primary Server
                var executionResult = dh.ExecuteNonQuery("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTRandomPickEntryKey");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTRandomPickEntryKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTRandomPickEntryKeyAsync(TRandomPickEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = await dh.ExecuteNonQueryAsync("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTRandomPickEntryKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTRandomPickEntryKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTTraditionalEntryKey(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllByForeignKeyTTraditionalEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTTraditionalEntryKeyAsync(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllByForeignKeyTTraditionalEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTTraditionalEntryKey(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllCountByForeignKeyTTraditionalEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			int count = 0;
			using (DataTable dt = new DataTable())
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
		/// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTTraditionalEntryKeyAsync(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllCountByForeignKeyTTraditionalEntryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			int count = 0;
			using (DataTable dt = new DataTable())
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
		/// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTTraditionalEntryKeyPaged(TTraditionalEntryPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			dh.AddParameter("@PageSize",pageSize);
			dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement );
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TLeaderboardRecord_SelectAllByForeignKeyTTraditionalEntryKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTTraditionalEntryKeyPagedAsync(TTraditionalEntryPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TLeaderboardRecords? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			dh.AddParameter("@PageSize",pageSize);
			dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement );
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TLeaderboardRecord_SelectAllByForeignKeyTTraditionalEntryKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			obj = new TLeaderboardRecords();
			obj = TLeaderboardRecord.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTTraditionalEntryKey(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			try
            {
                //Try Primary Server
                var executionResult = dh.ExecuteNonQuery("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTTraditionalEntryKey");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTTraditionalEntryKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTTraditionalEntryKeyAsync(TTraditionalEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = await dh.ExecuteNonQueryAsync("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTTraditionalEntryKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TLeaderboardRecord_DeleteAllByForeignKeyTTraditionalEntryKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="key" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTFantasyEntryKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TFantasyEntryPrimaryKey(key);
			return SelectAllByForeignKeyTFantasyEntryKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTFantasyEntryKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TFantasyEntryPrimaryKey(key);
			return await SelectAllByForeignKeyTFantasyEntryKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTFantasyEntryKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TFantasyEntryPrimaryKey(key);
			return SelectAllCountByForeignKeyTFantasyEntryKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTFantasyEntryKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TFantasyEntryPrimaryKey(key);
			return await SelectAllCountByForeignKeyTFantasyEntryKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTFantasyEntryKeyPaged(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TFantasyEntryPrimaryKey(key);
			return SelectAllByForeignKeyTFantasyEntryKeyPaged(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTFantasyEntryKeyPagedAsync(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TFantasyEntryPrimaryKey(key);
			return await SelectAllByForeignKeyTFantasyEntryKeyPagedAsync(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTFantasyEntryKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TFantasyEntryPrimaryKey(key);
			return DeleteAllByForeignKeyTFantasyEntryKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TFantasyEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTFantasyEntryKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TFantasyEntryPrimaryKey(key);
			return await DeleteAllByForeignKeyTFantasyEntryKeyAsync(pk, databaseHelper);
		}



		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectAllByForeignKeyTIdentityUserId(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectAllByForeignKeyTIdentityUserIdAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectAllCountByForeignKeyTIdentityUserId(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectAllCountByForeignKeyTIdentityUserIdAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTIdentityUserIdPaged(Guid? id, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectAllByForeignKeyTIdentityUserIdPaged(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTIdentityUserIdPagedAsync(Guid? id, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectAllByForeignKeyTIdentityUserIdPagedAsync(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return DeleteAllByForeignKeyTIdentityUserId(pk, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await DeleteAllByForeignKeyTIdentityUserIdAsync(pk, databaseHelper);
		}



		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTOfficialTournamentToGameTypeKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TOfficialTournamentToGameTypePrimaryKey(key);
			return SelectAllByForeignKeyTOfficialTournamentToGameTypeKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TOfficialTournamentToGameTypePrimaryKey(key);
			return await SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TOfficialTournamentToGameTypePrimaryKey(key);
			return SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TOfficialTournamentToGameTypePrimaryKey(key);
			return await SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TOfficialTournamentToGameTypePrimaryKey(key);
			return SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPagedAsync(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TOfficialTournamentToGameTypePrimaryKey(key);
			return await SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPagedAsync(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TOfficialTournamentToGameTypePrimaryKey(key);
			return DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TOfficialTournamentToGameTypePrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTOfficialTournamentToGameTypeKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TOfficialTournamentToGameTypePrimaryKey(key);
			return await DeleteAllByForeignKeyTOfficialTournamentToGameTypeKeyAsync(pk, databaseHelper);
		}



		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTRandomPickEntryKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TRandomPickEntryPrimaryKey(key);
			return SelectAllByForeignKeyTRandomPickEntryKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTRandomPickEntryKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TRandomPickEntryPrimaryKey(key);
			return await SelectAllByForeignKeyTRandomPickEntryKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTRandomPickEntryKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TRandomPickEntryPrimaryKey(key);
			return SelectAllCountByForeignKeyTRandomPickEntryKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTRandomPickEntryKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TRandomPickEntryPrimaryKey(key);
			return await SelectAllCountByForeignKeyTRandomPickEntryKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTRandomPickEntryKeyPaged(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TRandomPickEntryPrimaryKey(key);
			return SelectAllByForeignKeyTRandomPickEntryKeyPaged(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTRandomPickEntryKeyPagedAsync(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TRandomPickEntryPrimaryKey(key);
			return await SelectAllByForeignKeyTRandomPickEntryKeyPagedAsync(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTRandomPickEntryKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TRandomPickEntryPrimaryKey(key);
			return DeleteAllByForeignKeyTRandomPickEntryKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TRandomPickEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTRandomPickEntryKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TRandomPickEntryPrimaryKey(key);
			return await DeleteAllByForeignKeyTRandomPickEntryKeyAsync(pk, databaseHelper);
		}



		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTTraditionalEntryKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTraditionalEntryPrimaryKey(key);
			return SelectAllByForeignKeyTTraditionalEntryKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTTraditionalEntryKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTraditionalEntryPrimaryKey(key);
			return await SelectAllByForeignKeyTTraditionalEntryKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTTraditionalEntryKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTraditionalEntryPrimaryKey(key);
			return SelectAllCountByForeignKeyTTraditionalEntryKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TLeaderboardRecords></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTTraditionalEntryKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTraditionalEntryPrimaryKey(key);
			return await SelectAllCountByForeignKeyTTraditionalEntryKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords SelectAllByForeignKeyTTraditionalEntryKeyPaged(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTraditionalEntryPrimaryKey(key);
			return SelectAllByForeignKeyTTraditionalEntryKeyPaged(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TLeaderboardRecords> SelectAllByForeignKeyTTraditionalEntryKeyPagedAsync(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTraditionalEntryPrimaryKey(key);
			return await SelectAllByForeignKeyTTraditionalEntryKeyPagedAsync(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTTraditionalEntryKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTraditionalEntryPrimaryKey(key);
			return DeleteAllByForeignKeyTTraditionalEntryKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTraditionalEntryPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTTraditionalEntryKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTraditionalEntryPrimaryKey(key);
			return await DeleteAllByForeignKeyTTraditionalEntryKeyAsync(pk, databaseHelper);
		}

		#endregion	
		
		#region Methods (Private)
		
		/// <summary>
		/// Populates the fields of a single objects from the columns found in an open reader.
		/// </summary>
		/// <param name="obj" type="TLeaderboardRecord">Object of TLeaderboardRecord to populate</param>
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static void PopulateObjectFromReader(TLeaderboardRecordBase obj,IDataReader rdr) 
		{

			obj.Key = rdr.GetGuid(rdr.GetOrdinal(TLeaderboardRecordFields.Key));
			obj.TOfficialTournamentToGameTypeKey = rdr.GetGuid(rdr.GetOrdinal(TLeaderboardRecordFields.TOfficialTournamentToGameTypeKey));
			if (!rdr.IsDBNull(rdr.GetOrdinal(TLeaderboardRecordFields.TTraditionalEntryKey)))
			{
				obj.TTraditionalEntryKey = rdr.GetGuid(rdr.GetOrdinal(TLeaderboardRecordFields.TTraditionalEntryKey));
			}
			
			if (!rdr.IsDBNull(rdr.GetOrdinal(TLeaderboardRecordFields.TFantasyEntryKey)))
			{
				obj.TFantasyEntryKey = rdr.GetGuid(rdr.GetOrdinal(TLeaderboardRecordFields.TFantasyEntryKey));
			}
			
			if (!rdr.IsDBNull(rdr.GetOrdinal(TLeaderboardRecordFields.TRandomPickEntryKey)))
			{
				obj.TRandomPickEntryKey = rdr.GetGuid(rdr.GetOrdinal(TLeaderboardRecordFields.TRandomPickEntryKey));
			}
			
			obj.TIdentityUserId = rdr.GetGuid(rdr.GetOrdinal(TLeaderboardRecordFields.TIdentityUserId));
			obj.EntryName = rdr.GetString(rdr.GetOrdinal(TLeaderboardRecordFields.EntryName));
			obj.TournamentName = rdr.GetString(rdr.GetOrdinal(TLeaderboardRecordFields.TournamentName));
			obj.Username = rdr.GetString(rdr.GetOrdinal(TLeaderboardRecordFields.Username));
			obj.Points = rdr.GetInt32(rdr.GetOrdinal(TLeaderboardRecordFields.Points));
			obj.Position = rdr.GetInt32(rdr.GetOrdinal(TLeaderboardRecordFields.Position));
			obj.DateLastUpdated = rdr.GetDateTime(rdr.GetOrdinal(TLeaderboardRecordFields.DateLastUpdated));
			obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(TLeaderboardRecordFields.TStamp));
			obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(TLeaderboardRecordFields.DateCreated));
			obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(TLeaderboardRecordFields.CreatedBy));
			if (!rdr.IsDBNull(rdr.GetOrdinal(TLeaderboardRecordFields.LastUpdatedBy)))
			{
				obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(TLeaderboardRecordFields.LastUpdatedBy));
			}
			
			obj.Source = rdr.GetString(rdr.GetOrdinal(TLeaderboardRecordFields.Source));
			obj.PossiblePoints = rdr.GetInt32(rdr.GetOrdinal(TLeaderboardRecordFields.PossiblePoints));

		}

		/// <summary>
		/// Populates the fields for multiple objects from the columns found in an open reader.
		/// </summary>
		///
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TLeaderboardRecords PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
		{
			TLeaderboardRecords list = new TLeaderboardRecords();
			
			while (rdr.Read())
			{
				TLeaderboardRecord obj = new TLeaderboardRecord(databaseHelper);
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
		/// <returns>Object of TLeaderboardRecords</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		internal static TLeaderboardRecords PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper) 
		{

			TLeaderboardRecords list = new TLeaderboardRecords();
			
            if (rdr.Read())
			{
				TLeaderboardRecord obj = new TLeaderboardRecord(databaseHelper);
				PopulateObjectFromReader(obj, rdr);
				list.Add(obj);
				while (rdr.Read())
				{
					obj = new TLeaderboardRecord(databaseHelper);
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
		/// Populates the parameters for the TLeaderboardRecord table stored procedures.
		/// </summary>
		///
		/// <param name="dh" type="DatabaseHelper">DatabaseHelper to populate parameters on</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/06/2026 12:23:21 PM				Created function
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

			// Pass the value of '_tOfficialTournamentToGameTypeKey' as parameter 'TOfficialTournamentToGameTypeKey' of the stored procedure.
			dh.AddParameter("@TOfficialTournamentToGameTypeKey", _tOfficialTournamentToGameTypeKey);

			// Pass the value of '_tTraditionalEntryKey' as parameter 'TTraditionalEntryKey' of the stored procedure.
			if(_tTraditionalEntryKey is not null)
			  dh.AddParameter("@TTraditionalEntryKey", _tTraditionalEntryKey);
			else
			  dh.AddParameter("@TTraditionalEntryKey", DBNull.Value );

			// Pass the value of '_tFantasyEntryKey' as parameter 'TFantasyEntryKey' of the stored procedure.
			if(_tFantasyEntryKey is not null)
			  dh.AddParameter("@TFantasyEntryKey", _tFantasyEntryKey);
			else
			  dh.AddParameter("@TFantasyEntryKey", DBNull.Value );

			// Pass the value of '_tRandomPickEntryKey' as parameter 'TRandomPickEntryKey' of the stored procedure.
			if(_tRandomPickEntryKey is not null)
			  dh.AddParameter("@TRandomPickEntryKey", _tRandomPickEntryKey);
			else
			  dh.AddParameter("@TRandomPickEntryKey", DBNull.Value );

			// Pass the value of '_tIdentityUserId' as parameter 'TIdentityUserId' of the stored procedure.
			dh.AddParameter("@TIdentityUserId", _tIdentityUserId);

			// Pass the value of '_entryName' as parameter 'EntryName' of the stored procedure.
			dh.AddParameter("@EntryName", _entryName);

			// Pass the value of '_tournamentName' as parameter 'TournamentName' of the stored procedure.
			dh.AddParameter("@TournamentName", _tournamentName);

			// Pass the value of '_username' as parameter 'Username' of the stored procedure.
			dh.AddParameter("@Username", _username);

			// Pass the value of '_points' as parameter 'Points' of the stored procedure.
			dh.AddParameter("@Points", _points);

			// Pass the value of '_position' as parameter 'Position' of the stored procedure.
			dh.AddParameter("@Position", _position);

			// Pass the value of '_dateLastUpdated' as parameter 'DateLastUpdated' of the stored procedure.
			dh.AddParameter("@DateLastUpdated", _dateLastUpdated);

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

			// Pass the value of '_possiblePoints' as parameter 'PossiblePoints' of the stored procedure.
			if(_possiblePoints is not null)
			  dh.AddParameter("@PossiblePoints", _possiblePoints);
			else
			  dh.AddParameter("@PossiblePoints", DBNull.Value );

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			

		}

	
	#endregion

	}
}
