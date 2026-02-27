//
// Class	:	TTeamBase.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.14.3)
// Date		:	2/27/2026 4:36:31 PM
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
	public partial class TTeamFields
	{
		public const string Key                       = "Key";
		public const string Name                      = "Name";
		public const string ShortName                 = "ShortName";
		public const string Icon                      = "Icon";
		public const string DataCollectorId           = "DataCollectorId";
		public const string TStamp                    = "TStamp";
		public const string DateCreated               = "DateCreated";
		public const string CreatedBy                 = "CreatedBy";
		public const string LastUpdatedBy             = "LastUpdatedBy";
		public const string Source                    = "Source";
	}
	
	/// <summary>
	/// Data access class for the "TTeam" table.
	/// </summary>
	[Serializable]
	public class TTeamBase
	{
		
		#region Class Level Variables
		
		private DatabaseHelper? _databaseHelper = null;
    
		private Guid?          	_key                     	= null;
		private string         	_name                    	= string.Empty;
		private string         	_shortName               	= string.Empty;
		private string?        	_icon                    	= null;
		private string?        	_dataCollectorId         	= null;
		private DateTime?      	_tStamp                  	= null;
		private DateTime?      	_dateCreated             	= null;
		private string?        	_createdBy               	= null;
		private string?        	_lastUpdatedBy           	= null;
		private string?        	_source                  	= null;

		private TFantasyDraftedTeams? _tFantasyDraftedTeamsTTeamKey = null;
		private TGames? _tGamesTeam1TTeamKey = null;
		private TGames? _tGamesTeam2TTeamKey = null;
		private TGames? _tGamesWinnerTTeamKey = null;
		private TRandomPickEntries? _tRandomPickEntriesTTeamKey = null;
		private TTournamentToTeams? _tTournamentToTeamsTTeamKey = null;
		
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
		public TTeamBase(DatabaseHelper? databaseHelper = null) { 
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
		/// This property is mapped to the "ShortName" field. Length must be between 0 and 25 characters. Mandatory.
		/// </summary>
		public string ShortName
		{
			get 
			{ 
				return _shortName.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 25)
					throw new ArgumentException("ShortName length must be between 0 and 25 characters.");
				
				if (value is not null)
				{		           
					_shortName = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "Icon" field. Length must be between 0 and 100 characters. If null, the database will use the default value.
		/// </summary>
		public string? Icon
		{
			get 
			{ 
				if (_icon is null) return _icon;
				return _icon.Trim(); 
			}
			set 
			{
				if (value is null)
					_icon = value;
				
				
				if (value is not null && value.Length > 100)
					throw new ArgumentException("Icon length must be between 0 and 100 characters.");
				
				if (value is not null)
				{		           
					_icon = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "DataCollectorId" field. Length must be between 0 and 50 characters. If null, the database will use the default value.
		/// </summary>
		public string? DataCollectorId
		{
			get 
			{ 
				if (_dataCollectorId is null) return _dataCollectorId;
				return _dataCollectorId.Trim(); 
			}
			set 
			{
				if (value is null)
					_dataCollectorId = value;
				
				
				if (value is not null && value.Length > 50)
					throw new ArgumentException("DataCollectorId length must be between 0 and 50 characters.");
				
				if (value is not null)
				{		           
					_dataCollectorId = value.Trim(); 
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
		/// Provides access to the related table 'TFantasyDraftedTeam'
		/// </summary>
		public TFantasyDraftedTeams? TFantasyDraftedTeamsUsingTTeamKey
		{
			get 
			{
				if (_tFantasyDraftedTeamsTTeamKey is null && Key is not null)
				{
					_tFantasyDraftedTeamsTTeamKey = new TFantasyDraftedTeams();
					_tFantasyDraftedTeamsTTeamKey = TFantasyDraftedTeam.SelectAllByForeignKeyTTeamKey(new TTeamPrimaryKey(Key), _databaseHelper);
				}                
				return _tFantasyDraftedTeamsTTeamKey; 
			}
			set 
			{
				  _tFantasyDraftedTeamsTTeamKey = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TGame'
		/// </summary>
		public TGames? TGamesUsingTeam1TTeamKey
		{
			get 
			{
				if (_tGamesTeam1TTeamKey is null && Key is not null)
				{
					_tGamesTeam1TTeamKey = new TGames();
					_tGamesTeam1TTeamKey = TGame.SelectAllByForeignKeyTeam1TTeamKey(new TTeamPrimaryKey(Key), _databaseHelper);
				}                
				return _tGamesTeam1TTeamKey; 
			}
			set 
			{
				  _tGamesTeam1TTeamKey = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TGame'
		/// </summary>
		public TGames? TGamesUsingTeam2TTeamKey
		{
			get 
			{
				if (_tGamesTeam2TTeamKey is null && Key is not null)
				{
					_tGamesTeam2TTeamKey = new TGames();
					_tGamesTeam2TTeamKey = TGame.SelectAllByForeignKeyTeam2TTeamKey(new TTeamPrimaryKey(Key), _databaseHelper);
				}                
				return _tGamesTeam2TTeamKey; 
			}
			set 
			{
				  _tGamesTeam2TTeamKey = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TGame'
		/// </summary>
		public TGames? TGamesUsingWinnerTTeamKey
		{
			get 
			{
				if (_tGamesWinnerTTeamKey is null && Key is not null)
				{
					_tGamesWinnerTTeamKey = new TGames();
					_tGamesWinnerTTeamKey = TGame.SelectAllByForeignKeyWinnerTTeamKey(new TTeamPrimaryKey(Key), _databaseHelper);
				}                
				return _tGamesWinnerTTeamKey; 
			}
			set 
			{
				  _tGamesWinnerTTeamKey = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TRandomPickEntry'
		/// </summary>
		public TRandomPickEntries? TRandomPickEntriesUsingTTeamKey
		{
			get 
			{
				if (_tRandomPickEntriesTTeamKey is null && Key is not null)
				{
					_tRandomPickEntriesTTeamKey = new TRandomPickEntries();
					_tRandomPickEntriesTTeamKey = TRandomPickEntry.SelectAllByForeignKeyTTeamKey(new TTeamPrimaryKey(Key), _databaseHelper);
				}                
				return _tRandomPickEntriesTTeamKey; 
			}
			set 
			{
				  _tRandomPickEntriesTTeamKey = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TTournamentToTeam'
		/// </summary>
		public TTournamentToTeams? TTournamentToTeamsUsingTTeamKey
		{
			get 
			{
				if (_tTournamentToTeamsTTeamKey is null && Key is not null)
				{
					_tTournamentToTeamsTTeamKey = new TTournamentToTeams();
					_tTournamentToTeamsTTeamKey = TTournamentToTeam.SelectAllByForeignKeyTTeamKey(new TTeamPrimaryKey(Key), _databaseHelper);
				}                
				return _tTournamentToTeamsTTeamKey; 
			}
			set 
			{
				  _tTournamentToTeamsTTeamKey = value;
			}
		}		
		//This property is related to the table name that exist in database
		public static string TableName
		{
			get 
			{ 
				  return "TTeam";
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
				     var executionResult = dh.ExecuteScalar("gsp_TTeam_Insert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server
			    {
				      var executionResult = dh.ExecuteReader("gsp_TTeam_Insert");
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
						 
					     dh.ExecuteScalarOnBackupServer("gsp_TTeam_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
				     var executionResult = await dh.ExecuteScalarAsync("gsp_TTeam_Insert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server 
			    {
				      var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_Insert");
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
						
					    await dh.ExecuteScalarOnBackupServerAsync("gsp_TTeam_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TTeam_Update");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TTeam_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TTeam_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TTeam_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			02/27/2026 4:36:31 PM		Created function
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
				     var executionResult = dh.ExecuteScalar("gsp_TTeam_Upsert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server
			    {
				      var executionResult = dh.ExecuteReader("gsp_TTeam_Upsert");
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
						 
					     dh.ExecuteScalarOnBackupServer("gsp_TTeam_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			02/27/2026 4:36:31 PM		Created function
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
				     var executionResult = await dh.ExecuteScalarAsync("gsp_TTeam_Upsert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server 
			    {
				      var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_Upsert");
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
						
					    await dh.ExecuteScalarOnBackupServerAsync("gsp_TTeam_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TTeam_Delete");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TTeam_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TTeam_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TTeam_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Delete(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null) 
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
                var executionResult = dh.ExecuteScalar("gsp_TTeam_Delete");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TTeam_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAsync(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null) 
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TTeam_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TTeam_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="field" type="TTeamFields">Field of the class TTeam</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TTeam_DeleteByField");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TTeam_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="field" type="TTeamFields">Field of the class TTeam</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TTeam_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TTeam_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOne(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectByPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				TTeam obj = new TTeam(databaseHelper);	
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneAsync(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectByPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				TTeam obj = new TTeam(databaseHelper);	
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
		/// <returns>list of objects of class TTeam in the form of object of TTeams </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeams SelectAll(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			dh.AddParameter("@whereClause", DBNull.Value);
			dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);	
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TTeams list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TTeam in the form of object of TTeams </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeams> SelectAllAsync(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			dh.AddParameter("@whereClause", DBNull.Value);
			dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);	
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TTeams list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TTeam in the form of object of TTeams </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeams SelectAll(Func<IWhereStage, IOrderStage> queryBuilderFunc, int? numberOfRecordsToReturn = null, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TTeams list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TTeam in the form of object of TTeams </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeams> SelectAllAsync(Func<IWhereStage, IOrderStage> queryBuilderFunc, int? numberOfRecordsToReturn = null, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TTeams list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TTeam</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TTeam in the form of an object of class TTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeams SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return SelectByField(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TTeam</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TTeam in the form of an object of class TTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeams> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TTeam</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TTeam in the form of an object of class TTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeams SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TTeams list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TTeam</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TTeam in the form of an object of class TTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeams> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TTeams list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TTeam in the form of object of TTeams </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeams SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TTeams list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TTeam in the form of object of TTeams </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeams> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TTeams list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TTeam</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TTeam in the form of an object of class TTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeams SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TTeams list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TTeam</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TTeam in the form of an object of class TTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeams> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TTeams list = PopulateObjectsFromReader(dr, dh);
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
			
			var executionResult = dh.ExecuteScalar("gsp_TTeam_SelectAllCount");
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TTeam_SelectAllCount");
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
		/// <param name="field" type="TTeamFields">Field of the class TTeam</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
			
			var executionResult = dh.ExecuteScalar("gsp_TTeam_ExistsByField");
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
		/// <param name="field" type="TTeamFields">Field of the class TTeam</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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
			

			var executionResult = await dh.ExecuteScalarAsync("gsp_TTeam_ExistsByField");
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Exists(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteScalar("gsp_TTeam_ExistsByPrimaryKey");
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsAsync(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TTeam_ExistsByPrimaryKey");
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
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOne(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return SelectOne(pk, databaseHelper);
		}

		/// <summary>
		/// This method will asynchronously return an object representing the record matching the primary key information specified.
		/// </summary>
		///
		/// <param name="key" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Delete(Guid? key, DatabaseHelper? databaseHelper = null) 
		{
			var pk = new TTeamPrimaryKey(key);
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAsync(Guid? key, DatabaseHelper? databaseHelper = null) 
		{
			var pk = new TTeamPrimaryKey(key);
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Exists(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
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
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return await ExistsAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTFantasyDraftedTeamsUsingTTeamKey(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectOneWithTFantasyDraftedTeamsUsingTTeamKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TFantasyDraftedTeamsUsingTTeamKey = TFantasyDraftedTeam.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTFantasyDraftedTeamsUsingTTeamKeyAsync(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectOneWithTFantasyDraftedTeamsUsingTTeamKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TFantasyDraftedTeamsUsingTTeamKey = TFantasyDraftedTeam.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTGamesUsingTeam1TTeamKey(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectOneWithTGamesUsingTeam1TTeamKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGamesUsingTeam1TTeamKey = TGame.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTGamesUsingTeam1TTeamKeyAsync(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectOneWithTGamesUsingTeam1TTeamKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGamesUsingTeam1TTeamKey = TGame.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTGamesUsingTeam2TTeamKey(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectOneWithTGamesUsingTeam2TTeamKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGamesUsingTeam2TTeamKey = TGame.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTGamesUsingTeam2TTeamKeyAsync(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectOneWithTGamesUsingTeam2TTeamKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGamesUsingTeam2TTeamKey = TGame.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTGamesUsingWinnerTTeamKey(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectOneWithTGamesUsingWinnerTTeamKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGamesUsingWinnerTTeamKey = TGame.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTGamesUsingWinnerTTeamKeyAsync(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectOneWithTGamesUsingWinnerTTeamKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGamesUsingWinnerTTeamKey = TGame.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTRandomPickEntriesUsingTTeamKey(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectOneWithTRandomPickEntriesUsingTTeamKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TRandomPickEntriesUsingTTeamKey = TRandomPickEntry.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTRandomPickEntriesUsingTTeamKeyAsync(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectOneWithTRandomPickEntriesUsingTTeamKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TRandomPickEntriesUsingTTeamKey = TRandomPickEntry.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTTournamentToTeamsUsingTTeamKey(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TTeam_SelectOneWithTTournamentToTeamsUsingTTeamKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TTournamentToTeamsUsingTTeamKey = TTournamentToTeam.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTTournamentToTeamsUsingTTeamKeyAsync(TTeamPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TTeam? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TTeam_SelectOneWithTTournamentToTeamsUsingTTeamKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TTournamentToTeamsUsingTTeamKey = TTournamentToTeam.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTFantasyDraftedTeamsUsingTTeamKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return SelectOneWithTFantasyDraftedTeamsUsingTTeamKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTFantasyDraftedTeamsUsingTTeamKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return await SelectOneWithTFantasyDraftedTeamsUsingTTeamKeyAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTGamesUsingTeam1TTeamKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return SelectOneWithTGamesUsingTeam1TTeamKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTGamesUsingTeam1TTeamKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return await SelectOneWithTGamesUsingTeam1TTeamKeyAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTGamesUsingTeam2TTeamKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return SelectOneWithTGamesUsingTeam2TTeamKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTGamesUsingTeam2TTeamKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return await SelectOneWithTGamesUsingTeam2TTeamKeyAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTGamesUsingWinnerTTeamKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return SelectOneWithTGamesUsingWinnerTTeamKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTGamesUsingWinnerTTeamKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return await SelectOneWithTGamesUsingWinnerTTeamKeyAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTRandomPickEntriesUsingTTeamKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return SelectOneWithTRandomPickEntriesUsingTTeamKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTRandomPickEntriesUsingTTeamKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return await SelectOneWithTRandomPickEntriesUsingTTeamKeyAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeam? SelectOneWithTTournamentToTeamsUsingTTeamKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return SelectOneWithTTournamentToTeamsUsingTTeamKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TTeamPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TTeam</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTeam?> SelectOneWithTTournamentToTeamsUsingTTeamKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TTeamPrimaryKey(key);
			return await SelectOneWithTTournamentToTeamsUsingTTeamKeyAsync(pk, databaseHelper);
		}
		#endregion	
		
		#region Methods (Private)
		
		/// <summary>
		/// Populates the fields of a single objects from the columns found in an open reader.
		/// </summary>
		/// <param name="obj" type="TTeam">Object of TTeam to populate</param>
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static void PopulateObjectFromReader(TTeamBase obj,IDataReader rdr) 
		{

			obj.Key = rdr.GetGuid(rdr.GetOrdinal(TTeamFields.Key));
			obj.Name = rdr.GetString(rdr.GetOrdinal(TTeamFields.Name));
			obj.ShortName = rdr.GetString(rdr.GetOrdinal(TTeamFields.ShortName));
			if (!rdr.IsDBNull(rdr.GetOrdinal(TTeamFields.Icon)))
			{
				obj.Icon = rdr.GetString(rdr.GetOrdinal(TTeamFields.Icon));
			}
			
			if (!rdr.IsDBNull(rdr.GetOrdinal(TTeamFields.DataCollectorId)))
			{
				obj.DataCollectorId = rdr.GetString(rdr.GetOrdinal(TTeamFields.DataCollectorId));
			}
			
			obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(TTeamFields.TStamp));
			obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(TTeamFields.DateCreated));
			obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(TTeamFields.CreatedBy));
			if (!rdr.IsDBNull(rdr.GetOrdinal(TTeamFields.LastUpdatedBy)))
			{
				obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(TTeamFields.LastUpdatedBy));
			}
			
			obj.Source = rdr.GetString(rdr.GetOrdinal(TTeamFields.Source));

		}

		/// <summary>
		/// Populates the fields for multiple objects from the columns found in an open reader.
		/// </summary>
		///
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of TTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTeams PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
		{
			TTeams list = new TTeams();
			
			while (rdr.Read())
			{
				TTeam obj = new TTeam(databaseHelper);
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
		/// <returns>Object of TTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		internal static TTeams PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper) 
		{

			TTeams list = new TTeams();
			
            if (rdr.Read())
			{
				TTeam obj = new TTeam(databaseHelper);
				PopulateObjectFromReader(obj, rdr);
				list.Add(obj);
				while (rdr.Read())
				{
					obj = new TTeam(databaseHelper);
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
		/// Populates the parameters for the TTeam table stored procedures.
		/// </summary>
		///
		/// <param name="dh" type="DatabaseHelper">DatabaseHelper to populate parameters on</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			02/27/2026 4:36:31 PM				Created function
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

			// Pass the value of '_name' as parameter 'Name' of the stored procedure.
			dh.AddParameter("@Name", _name);

			// Pass the value of '_shortName' as parameter 'ShortName' of the stored procedure.
			dh.AddParameter("@ShortName", _shortName);

			// Pass the value of '_icon' as parameter 'Icon' of the stored procedure.
			if(_icon is not null)
			  dh.AddParameter("@Icon", _icon);
			else
			  dh.AddParameter("@Icon", DBNull.Value );

			// Pass the value of '_dataCollectorId' as parameter 'DataCollectorId' of the stored procedure.
			if(_dataCollectorId is not null)
			  dh.AddParameter("@DataCollectorId", _dataCollectorId);
			else
			  dh.AddParameter("@DataCollectorId", DBNull.Value );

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
