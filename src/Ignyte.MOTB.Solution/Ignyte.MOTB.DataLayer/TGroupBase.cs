//
// Class	:	TGroupBase.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.14.3)
// Date		:	2025-09-19 12:12:53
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
	public partial class TGroupFields
	{
		public const string Key                       = "Key";
		public const string LeaderTIdentityUserId     = "LeaderTIdentityUserId";
		public const string SubscrptionTStripePlanKey = "SubscrptionTStripePlanKey";
		public const string TMessageBoardKey          = "TMessageBoardKey";
		public const string Name                      = "Name";
		public const string ShortName                 = "ShortName";
		public const string IsPublic                  = "IsPublic";
		public const string TournamentCredits         = "TournamentCredits";
		public const string IsSubscriptionActive      = "IsSubscriptionActive";
		public const string IsExtendedSubscriptionActive = "IsExtendedSubscriptionActive";
		public const string IsSubscriptionExpireNotificationActive = "IsSubscriptionExpireNotificationActive";
		public const string IsOfficial                = "IsOfficial";
		public const string IsSystem                  = "IsSystem";
		public const string IsActive                  = "IsActive";
		public const string DateTimeLastViewed        = "DateTimeLastViewed";
		public const string TStamp                    = "TStamp";
		public const string DateCreated               = "DateCreated";
		public const string CreatedBy                 = "CreatedBy";
		public const string LastUpdatedBy             = "LastUpdatedBy";
		public const string Source                    = "Source";
	}
	
	/// <summary>
	/// Data access class for the "TGroup" table.
	/// </summary>
	[Serializable]
	public class TGroupBase
	{
		
		#region Class Level Variables
		
		private DatabaseHelper? _databaseHelper = null;
    
		private Guid?          	_key                     	= null;
		private Guid           	_leaderTIdentityUserId   	= Guid.Empty;
		private Guid?          	_subscrptionTStripePlanKey	= null;
		private Guid           	_tMessageBoardKey        	= Guid.Empty;
		private string         	_name                    	= string.Empty;
		private string         	_shortName               	= string.Empty;
		private bool?          	_isPublic                	= true;
		private int?           	_tournamentCredits       	= 0;
		private bool?          	_isSubscriptionActive    	= false;
		private bool?          	_isExtendedSubscriptionActive	= false;
		private bool?          	_isSubscriptionExpireNotificationActive	= false;
		private bool?          	_isOfficial              	= false;
		private bool?          	_isSystem                	= false;
		private bool?          	_isActive                	= true;
		private DateTime?      	_dateTimeLastViewed      	= null;
		private DateTime?      	_tStamp                  	= null;
		private DateTime?      	_dateCreated             	= null;
		private string?        	_createdBy               	= null;
		private string?        	_lastUpdatedBy           	= null;
		private string?        	_source                  	= null;

		private TGroupToTournaments? _tGroupToTournamentsTGroupKey = null;
		private TGroupToUsers? _tGroupToUsersTGroupKey = null;
		private TGroupUserInvites? _tGroupUserInvitesTGroupKey = null;
		private TPaymentRecords? _tPaymentRecordsTGroupKey = null;
		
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
		public TGroupBase(DatabaseHelper? databaseHelper = null) { 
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
		public Guid LeaderTIdentityUserId
		{
			get 
			{ 
				return _leaderTIdentityUserId;
			}
			set 
			{
			
				_leaderTIdentityUserId = value; 
			}
		}
      

		
		/// <summary>
		/// The foreign key connected with another persistent object. If null, the database will use the default value.
		/// </summary>
		public Guid? SubscrptionTStripePlanKey
		{
			get 
			{ 
				return _subscrptionTStripePlanKey;
			}
			set 
			{
			
				_subscrptionTStripePlanKey = value; 
			}
		}
      

		
		/// <summary>
		/// The foreign key connected with another persistent object. Mandatory.
		/// </summary>
		public Guid TMessageBoardKey
		{
			get 
			{ 
				return _tMessageBoardKey;
			}
			set 
			{
			
				_tMessageBoardKey = value; 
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
		/// This property is mapped to the "ShortName" field. Length must be between 0 and 20 characters. Mandatory.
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
				
				if (value is not null && value.Length > 20)
					throw new ArgumentException("ShortName length must be between 0 and 20 characters.");
				
				if (value is not null)
				{		           
					_shortName = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "IsPublic" field.  If null, the database will use the default value.
		/// </summary>
		public bool? IsPublic
		{
			get 
			{ 
				return _isPublic;
			}
			set 
			{
			
				_isPublic = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "TournamentCredits" field.  If null, the database will use the default value.
		/// </summary>
		public int? TournamentCredits
		{
			get 
			{ 
				return _tournamentCredits;
			}
			set 
			{
			
				_tournamentCredits = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "IsSubscriptionActive" field.  If null, the database will use the default value.
		/// </summary>
		public bool? IsSubscriptionActive
		{
			get 
			{ 
				return _isSubscriptionActive;
			}
			set 
			{
			
				_isSubscriptionActive = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "IsExtendedSubscriptionActive" field.  If null, the database will use the default value.
		/// </summary>
		public bool? IsExtendedSubscriptionActive
		{
			get 
			{ 
				return _isExtendedSubscriptionActive;
			}
			set 
			{
			
				_isExtendedSubscriptionActive = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "IsSubscriptionExpireNotificationActive" field.  If null, the database will use the default value.
		/// </summary>
		public bool? IsSubscriptionExpireNotificationActive
		{
			get 
			{ 
				return _isSubscriptionExpireNotificationActive;
			}
			set 
			{
			
				_isSubscriptionExpireNotificationActive = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "IsOfficial" field.  If null, the database will use the default value.
		/// </summary>
		public bool? IsOfficial
		{
			get 
			{ 
				return _isOfficial;
			}
			set 
			{
			
				_isOfficial = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "IsSystem" field.  If null, the database will use the default value.
		/// </summary>
		public bool? IsSystem
		{
			get 
			{ 
				return _isSystem;
			}
			set 
			{
			
				_isSystem = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "IsActive" field.  If null, the database will use the default value.
		/// </summary>
		public bool? IsActive
		{
			get 
			{ 
				return _isActive;
			}
			set 
			{
			
				_isActive = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "DateTimeLastViewed" field.  If null, the database will use the default value.
		/// </summary>
		public DateTime? DateTimeLastViewed
		{
			get 
			{ 
				return _dateTimeLastViewed;
			}
			set 
			{
			
				_dateTimeLastViewed = value; 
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
		/// Provides access to the related table 'TGroupToTournament'
		/// </summary>
		public TGroupToTournaments? TGroupToTournamentsUsingTGroupKey
		{
			get 
			{
				if (_tGroupToTournamentsTGroupKey is null && Key is not null)
				{
					_tGroupToTournamentsTGroupKey = new TGroupToTournaments();
					_tGroupToTournamentsTGroupKey = TGroupToTournament.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(Key), _databaseHelper);
				}                
				return _tGroupToTournamentsTGroupKey; 
			}
			set 
			{
				  _tGroupToTournamentsTGroupKey = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TGroupToUser'
		/// </summary>
		public TGroupToUsers? TGroupToUsersUsingTGroupKey
		{
			get 
			{
				if (_tGroupToUsersTGroupKey is null && Key is not null)
				{
					_tGroupToUsersTGroupKey = new TGroupToUsers();
					_tGroupToUsersTGroupKey = TGroupToUser.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(Key), _databaseHelper);
				}                
				return _tGroupToUsersTGroupKey; 
			}
			set 
			{
				  _tGroupToUsersTGroupKey = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TGroupUserInvite'
		/// </summary>
		public TGroupUserInvites? TGroupUserInvitesUsingTGroupKey
		{
			get 
			{
				if (_tGroupUserInvitesTGroupKey is null && Key is not null)
				{
					_tGroupUserInvitesTGroupKey = new TGroupUserInvites();
					_tGroupUserInvitesTGroupKey = TGroupUserInvite.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(Key), _databaseHelper);
				}                
				return _tGroupUserInvitesTGroupKey; 
			}
			set 
			{
				  _tGroupUserInvitesTGroupKey = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TPaymentRecord'
		/// </summary>
		public TPaymentRecords? TPaymentRecordsUsingTGroupKey
		{
			get 
			{
				if (_tPaymentRecordsTGroupKey is null && Key is not null)
				{
					_tPaymentRecordsTGroupKey = new TPaymentRecords();
					_tPaymentRecordsTGroupKey = TPaymentRecord.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(Key), _databaseHelper);
				}                
				return _tPaymentRecordsTGroupKey; 
			}
			set 
			{
				  _tPaymentRecordsTGroupKey = value;
			}
		}		
		//This property is related to the table name that exist in database
		public static string TableName
		{
			get 
			{ 
				  return "TGroup";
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
				     var executionResult = dh.ExecuteScalar("gsp_TGroup_Insert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server
			    {
				      var executionResult = dh.ExecuteReader("gsp_TGroup_Insert");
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
						 
					     dh.ExecuteScalarOnBackupServer("gsp_TGroup_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
				     var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_Insert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server 
			    {
				      var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_Insert");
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
						
					    await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroup_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TGroup_Update");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TGroup_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroup_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM		Created function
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
				     var executionResult = dh.ExecuteScalar("gsp_TGroup_Upsert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server
			    {
				      var executionResult = dh.ExecuteReader("gsp_TGroup_Upsert");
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
						 
					     dh.ExecuteScalarOnBackupServer("gsp_TGroup_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			09-19-2025 12:12:53 PM		Created function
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
				     var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_Upsert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server 
			    {
				      var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_Upsert");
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
						
					    await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroup_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TGroup_Delete");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TGroup_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroup_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Delete(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null) 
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
                var executionResult = dh.ExecuteScalar("gsp_TGroup_Delete");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TGroup_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAsync(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null) 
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroup_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="field" type="TGroupFields">Field of the class TGroup</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TGroup_DeleteByField");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TGroup_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="field" type="TGroupFields">Field of the class TGroup</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroup_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOne(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectByPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				TGroup obj = new TGroup(databaseHelper);	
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneAsync(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectByPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				TGroup obj = new TGroup(databaseHelper);	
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
		/// <returns>list of objects of class TGroup in the form of object of TGroups </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAll(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			dh.AddParameter("@whereClause", DBNull.Value);
			dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);	
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TGroups list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TGroup in the form of object of TGroups </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllAsync(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			dh.AddParameter("@whereClause", DBNull.Value);
			dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);	
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TGroups list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TGroup in the form of object of TGroups </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAll(Func<IWhereStage, IOrderStage> queryBuilderFunc, int? numberOfRecordsToReturn = null, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TGroups list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TGroup in the form of object of TGroups </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllAsync(Func<IWhereStage, IOrderStage> queryBuilderFunc, int? numberOfRecordsToReturn = null, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TGroups list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TGroup</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TGroup in the form of an object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return SelectByField(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TGroup</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TGroup in the form of an object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TGroup</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TGroup in the form of an object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TGroups list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TGroup</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TGroup in the form of an object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TGroups list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TGroup in the form of object of TGroups </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TGroups list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TGroup in the form of object of TGroups </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TGroups list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TGroup</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TGroup in the form of an object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TGroups list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TGroup</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TGroup in the form of an object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TGroups list = PopulateObjectsFromReader(dr, dh);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
			
			var executionResult = dh.ExecuteScalar("gsp_TGroup_SelectAllCount");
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_SelectAllCount");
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
		/// <param name="field" type="TGroupFields">Field of the class TGroup</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
			
			var executionResult = dh.ExecuteScalar("gsp_TGroup_ExistsByField");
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
		/// <param name="field" type="TGroupFields">Field of the class TGroup</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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
			

			var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_ExistsByField");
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Exists(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteScalar("gsp_TGroup_ExistsByPrimaryKey");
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsAsync(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_ExistsByPrimaryKey");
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
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOne(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
			return SelectOne(pk, databaseHelper);
		}

		/// <summary>
		/// This method will asynchronously return an object representing the record matching the primary key information specified.
		/// </summary>
		///
		/// <param name="key" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Delete(Guid? key, DatabaseHelper? databaseHelper = null) 
		{
			var pk = new TGroupPrimaryKey(key);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAsync(Guid? key, DatabaseHelper? databaseHelper = null) 
		{
			var pk = new TGroupPrimaryKey(key);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Exists(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
			return await ExistsAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneWithTGroupToTournamentsUsingTGroupKey(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroup? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectOneWithTGroupToTournamentsUsingTGroupKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TGroup(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupToTournamentsUsingTGroupKey = TGroupToTournament.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneWithTGroupToTournamentsUsingTGroupKeyAsync(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroup? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectOneWithTGroupToTournamentsUsingTGroupKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TGroup(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupToTournamentsUsingTGroupKey = TGroupToTournament.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneWithTGroupToUsersUsingTGroupKey(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroup? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectOneWithTGroupToUsersUsingTGroupKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TGroup(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupToUsersUsingTGroupKey = TGroupToUser.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneWithTGroupToUsersUsingTGroupKeyAsync(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroup? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectOneWithTGroupToUsersUsingTGroupKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TGroup(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupToUsersUsingTGroupKey = TGroupToUser.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneWithTGroupUserInvitesUsingTGroupKey(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroup? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectOneWithTGroupUserInvitesUsingTGroupKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TGroup(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupUserInvitesUsingTGroupKey = TGroupUserInvite.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneWithTGroupUserInvitesUsingTGroupKeyAsync(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroup? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectOneWithTGroupUserInvitesUsingTGroupKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TGroup(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupUserInvitesUsingTGroupKey = TGroupUserInvite.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneWithTPaymentRecordsUsingTGroupKey(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroup? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectOneWithTPaymentRecordsUsingTGroupKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TGroup(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TPaymentRecordsUsingTGroupKey = TPaymentRecord.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneWithTPaymentRecordsUsingTGroupKeyAsync(TGroupPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroup? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectOneWithTPaymentRecordsUsingTGroupKey");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TGroup(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TPaymentRecordsUsingTGroupKey = TPaymentRecord.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="key" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneWithTGroupToTournamentsUsingTGroupKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
			return SelectOneWithTGroupToTournamentsUsingTGroupKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneWithTGroupToTournamentsUsingTGroupKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
			return await SelectOneWithTGroupToTournamentsUsingTGroupKeyAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneWithTGroupToUsersUsingTGroupKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
			return SelectOneWithTGroupToUsersUsingTGroupKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneWithTGroupToUsersUsingTGroupKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
			return await SelectOneWithTGroupToUsersUsingTGroupKeyAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneWithTGroupUserInvitesUsingTGroupKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
			return SelectOneWithTGroupUserInvitesUsingTGroupKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneWithTGroupUserInvitesUsingTGroupKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
			return await SelectOneWithTGroupUserInvitesUsingTGroupKeyAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneWithTPaymentRecordsUsingTGroupKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
			return SelectOneWithTPaymentRecordsUsingTGroupKey(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TGroupPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneWithTPaymentRecordsUsingTGroupKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TGroupPrimaryKey(key);
			return await SelectOneWithTPaymentRecordsUsingTGroupKeyAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will select record based on the unique key value
		/// </summary>
		///
		/// <param name="isSystem" type="bool?">isSystem</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneByUQ_TGroup_IsSystem_One(bool? isSystem, DatabaseHelper? databaseHelper = null) 
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'isSystem' as parameter 'IsSystem' of the stored procedure.
			dh.AddParameter("@IsSystem", isSystem);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectByUQ_TGroup_IsSystem_One");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TGroup obj = new TGroup(databaseHelper);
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
		/// <returns>Object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneByUQ_TGroup_Name(string name, DatabaseHelper? databaseHelper = null) 
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'name' as parameter 'Name' of the stored procedure.
			dh.AddParameter("@Name", name);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectByUQ_TGroup_Name");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TGroup obj = new TGroup(databaseHelper);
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
		/// <param name="shortName" type="string">shortName</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroup? SelectOneByUQ_TGroup_ShortName(string shortName, DatabaseHelper? databaseHelper = null) 
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'shortName' as parameter 'ShortName' of the stored procedure.
			dh.AddParameter("@ShortName", shortName);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectByUQ_TGroup_ShortName");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TGroup obj = new TGroup(databaseHelper);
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
		/// <param name="isSystem" type="bool?">isSystem</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneByUQ_TGroup_IsSystem_OneAsync(bool? isSystem, DatabaseHelper? databaseHelper = null) 
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'isSystem' as parameter 'IsSystem' of the stored procedure.
			dh.AddParameter("@IsSystem", isSystem);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectByUQ_TGroup_IsSystem_One");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TGroup obj = new TGroup(databaseHelper);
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
		/// <returns>Object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneByUQ_TGroup_NameAsync(string name, DatabaseHelper? databaseHelper = null) 
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'name' as parameter 'Name' of the stored procedure.
			dh.AddParameter("@Name", name);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectByUQ_TGroup_Name");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TGroup obj = new TGroup(databaseHelper);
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
		/// <param name="shortName" type="string">shortName</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of class TGroup</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroup?> SelectOneByUQ_TGroup_ShortNameAsync(string shortName, DatabaseHelper? databaseHelper = null) 
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'shortName' as parameter 'ShortName' of the stored procedure.
			dh.AddParameter("@ShortName", shortName);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectByUQ_TGroup_ShortName");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TGroup obj = new TGroup(databaseHelper);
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
		/// <param name="isSystem" type="bool?">isSystem</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Boolean flag to indicate success of execution (true).</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteOneByUQ_TGroup_IsSystem_One(bool? isSystem, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'isSystem' as parameter 'IsSystem' of the stored procedure.
			dh.AddParameter("@IsSystem", isSystem);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteNonQuery("gsp_TGroup_DeleteByUQ_TGroup_IsSystem_One");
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteOneByUQ_TGroup_Name(string name, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'name' as parameter 'Name' of the stored procedure.
			dh.AddParameter("@Name", name);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteNonQuery("gsp_TGroup_DeleteByUQ_TGroup_Name");
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			//close connection
			dh.Dispose();
			return wasExecutionSuccessful;
			
		}

		/// <summary>
		/// This method will delete record based on the unique key value
		/// </summary>
		///    
		/// <param name="shortName" type="string">shortName</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Boolean flag to indicate success of execution (true).</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteOneByUQ_TGroup_ShortName(string shortName, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'shortName' as parameter 'ShortName' of the stored procedure.
			dh.AddParameter("@ShortName", shortName);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteNonQuery("gsp_TGroup_DeleteByUQ_TGroup_ShortName");
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			//close connection
			dh.Dispose();
			return wasExecutionSuccessful;
			
		}

		/// <summary>
		/// This method will asynchronously delete record based on the unique key value
		/// </summary>
		///    
		/// <param name="isSystem" type="bool?">isSystem</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Boolean flag to indicate success of execution (true).</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteOneByUQ_TGroup_IsSystem_OneAsync(bool? isSystem, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'isSystem' as parameter 'IsSystem' of the stored procedure.
			dh.AddParameter("@IsSystem", isSystem);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroup_DeleteByUQ_TGroup_IsSystem_One");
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteOneByUQ_TGroup_NameAsync(string name, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'name' as parameter 'Name' of the stored procedure.
			dh.AddParameter("@Name", name);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroup_DeleteByUQ_TGroup_Name");
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			//close connection
			dh.Dispose();
			return wasExecutionSuccessful;
			
		}

		/// <summary>
		/// This method will asynchronously delete record based on the unique key value
		/// </summary>
		///    
		/// <param name="shortName" type="string">shortName</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Boolean flag to indicate success of execution (true).</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteOneByUQ_TGroup_ShortNameAsync(string shortName, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'shortName' as parameter 'ShortName' of the stored procedure.
			dh.AddParameter("@ShortName", shortName);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroup_DeleteByUQ_TGroup_ShortName");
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
		/// DLGenerator			09-19-2025 12:12:53 PM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public bool UpsertUsingUQ_TGroup_IsSystem_One(bool getBackValues = false) 
		{
			bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			

			PopulateDatabaseHelperParameters(dh);
						
			try
            {
                //Try Primary Server 
                if (getBackValues || dh.ShouldUseBackupServer)
                {
                    var executionResult = dh.ExecuteReader("gsp_TGroup_UpsertUsingUQ_TGroup_IsSystem_One");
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
                   var executionResult = dh.ExecuteScalar("gsp_TGroup_UpsertUsingUQ_TGroup_IsSystem_One");
				   wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TGroup_UpsertUsingUQ_TGroup_IsSystem_One", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public bool UpsertUsingUQ_TGroup_Name(bool getBackValues = false) 
		{
			bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			

			PopulateDatabaseHelperParameters(dh);
						
			try
            {
                //Try Primary Server 
                if (getBackValues || dh.ShouldUseBackupServer)
                {
                    var executionResult = dh.ExecuteReader("gsp_TGroup_UpsertUsingUQ_TGroup_Name");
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
                   var executionResult = dh.ExecuteScalar("gsp_TGroup_UpsertUsingUQ_TGroup_Name");
				   wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TGroup_UpsertUsingUQ_TGroup_Name", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public bool UpsertUsingUQ_TGroup_ShortName(bool getBackValues = false) 
		{
			bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			

			PopulateDatabaseHelperParameters(dh);
						
			try
            {
                //Try Primary Server 
                if (getBackValues || dh.ShouldUseBackupServer)
                {
                    var executionResult = dh.ExecuteReader("gsp_TGroup_UpsertUsingUQ_TGroup_ShortName");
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
                   var executionResult = dh.ExecuteScalar("gsp_TGroup_UpsertUsingUQ_TGroup_ShortName");
				   wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TGroup_UpsertUsingUQ_TGroup_ShortName", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public async Task<bool> UpsertUsingUQ_TGroup_IsSystem_OneAsync(bool getBackValues = false) 
		{
			bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			

			PopulateDatabaseHelperParameters(dh);
			try
            {
                //Try Primary Server 
                if (getBackValues || dh.ShouldUseBackupServer)
                {
                    var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_UpsertUsingUQ_TGroup_IsSystem_One");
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
                    var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_UpsertUsingUQ_TGroup_IsSystem_One");
					wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroup_UpsertUsingUQ_TGroup_IsSystem_One", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public async Task<bool> UpsertUsingUQ_TGroup_NameAsync(bool getBackValues = false) 
		{
			bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			

			PopulateDatabaseHelperParameters(dh);
			try
            {
                //Try Primary Server 
                if (getBackValues || dh.ShouldUseBackupServer)
                {
                    var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_UpsertUsingUQ_TGroup_Name");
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
                    var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_UpsertUsingUQ_TGroup_Name");
					wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroup_UpsertUsingUQ_TGroup_Name", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public async Task<bool> UpsertUsingUQ_TGroup_ShortNameAsync(bool getBackValues = false) 
		{
			bool wasExecutionSuccessful = false;
            DbDataReader? dr = null;
            DatabaseHelper dh = new DatabaseHelper(_databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			

			PopulateDatabaseHelperParameters(dh);
			try
            {
                //Try Primary Server 
                if (getBackValues || dh.ShouldUseBackupServer)
                {
                    var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_UpsertUsingUQ_TGroup_ShortName");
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
                    var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_UpsertUsingUQ_TGroup_ShortName");
					wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TGroup_UpsertUsingUQ_TGroup_ShortName", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool ExistsByUQ_TGroup_IsSystem_One(bool? isSystem, DatabaseHelper? databaseHelper = null)
		{
			
			bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			//Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@IsSystem",isSystem);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteScalar("gsp_TGroup_ExistsByUQ_TGroup_IsSystem_One");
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool ExistsByUQ_TGroup_Name(string name, DatabaseHelper? databaseHelper = null)
		{
			
			bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			//Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Name",name);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteScalar("gsp_TGroup_ExistsByUQ_TGroup_Name");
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool ExistsByUQ_TGroup_ShortName(string shortName, DatabaseHelper? databaseHelper = null)
		{
			
			bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			//Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@ShortName",shortName);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteScalar("gsp_TGroup_ExistsByUQ_TGroup_ShortName");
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

		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsByUQ_TGroup_IsSystem_OneAsync(bool? isSystem, DatabaseHelper? databaseHelper = null)
		{
			
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			//Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@IsSystem",isSystem);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_ExistsByUQ_TGroup_IsSystem_One");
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsByUQ_TGroup_NameAsync(string name, DatabaseHelper? databaseHelper = null)
		{
			
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			//Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Name",name);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_ExistsByUQ_TGroup_Name");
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsByUQ_TGroup_ShortNameAsync(string shortName, DatabaseHelper? databaseHelper = null)
		{
			
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			//Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@ShortName",shortName);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TGroup_ExistsByUQ_TGroup_ShortName");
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
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeyLeaderTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAllByForeignKeyLeaderTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeyLeaderTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAllByForeignKeyLeaderTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyLeaderTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAllCountByForeignKeyLeaderTIdentityUserId");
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
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyLeaderTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAllCountByForeignKeyLeaderTIdentityUserId");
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
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeyLeaderTIdentityUserIdPaged(TIdentityUserPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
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
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAllByForeignKeyLeaderTIdentityUserIdPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeyLeaderTIdentityUserIdPagedAsync(TIdentityUserPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAllByForeignKeyLeaderTIdentityUserIdPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyLeaderTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = dh.ExecuteNonQuery("gsp_TGroup_DeleteAllByForeignKeyLeaderTIdentityUserId");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TGroup_DeleteAllByForeignKeyLeaderTIdentityUserId", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyLeaderTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroup_DeleteAllByForeignKeyLeaderTIdentityUserId");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TGroup_DeleteAllByForeignKeyLeaderTIdentityUserId", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeyTMessageBoardKey(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAllByForeignKeyTMessageBoardKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeyTMessageBoardKeyAsync(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAllByForeignKeyTMessageBoardKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTMessageBoardKey(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAllCountByForeignKeyTMessageBoardKey");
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
		/// <param name="pk" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTMessageBoardKeyAsync(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAllCountByForeignKeyTMessageBoardKey");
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
		/// <param name="pk" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeyTMessageBoardKeyPaged(TMessageBoardPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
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
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAllByForeignKeyTMessageBoardKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeyTMessageBoardKeyPagedAsync(TMessageBoardPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAllByForeignKeyTMessageBoardKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTMessageBoardKey(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = dh.ExecuteNonQuery("gsp_TGroup_DeleteAllByForeignKeyTMessageBoardKey");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TGroup_DeleteAllByForeignKeyTMessageBoardKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTMessageBoardKeyAsync(TMessageBoardPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroup_DeleteAllByForeignKeyTMessageBoardKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TGroup_DeleteAllByForeignKeyTMessageBoardKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeySubscrptionTStripePlanKey(TStripePlanPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAllByForeignKeySubscrptionTStripePlanKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeySubscrptionTStripePlanKeyAsync(TStripePlanPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAllByForeignKeySubscrptionTStripePlanKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeySubscrptionTStripePlanKey(TStripePlanPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAllCountByForeignKeySubscrptionTStripePlanKey");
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
		/// <param name="pk" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeySubscrptionTStripePlanKeyAsync(TStripePlanPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAllCountByForeignKeySubscrptionTStripePlanKey");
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
		/// <param name="pk" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeySubscrptionTStripePlanKeyPaged(TStripePlanPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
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
			
			var executionResult = dh.ExecuteReader("gsp_TGroup_SelectAllByForeignKeySubscrptionTStripePlanKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeySubscrptionTStripePlanKeyPagedAsync(TStripePlanPrimaryKey pk, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TGroups? obj = null;
			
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TGroup_SelectAllByForeignKeySubscrptionTStripePlanKeyPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			obj = new TGroups();
			obj = TGroup.PopulateObjectsFromReaderWithCheckingReader(dr, databaseHelper);
			
			dr.Close();  
			dh.Dispose();
			return obj;
			
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeySubscrptionTStripePlanKey(TStripePlanPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = dh.ExecuteNonQuery("gsp_TGroup_DeleteAllByForeignKeySubscrptionTStripePlanKey");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        dh.ExecuteNonQuery("gsp_TGroup_DeleteAllByForeignKeySubscrptionTStripePlanKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeySubscrptionTStripePlanKeyAsync(TStripePlanPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
                var executionResult = await dh.ExecuteNonQueryAsync("gsp_TGroup_DeleteAllByForeignKeySubscrptionTStripePlanKey");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync)
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        bool backupExecutionState = false;

                        await dh.ExecuteNonQueryAsync("gsp_TGroup_DeleteAllByForeignKeySubscrptionTStripePlanKey", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeyLeaderTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectAllByForeignKeyLeaderTIdentityUserId(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeyLeaderTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectAllByForeignKeyLeaderTIdentityUserIdAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyLeaderTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectAllCountByForeignKeyLeaderTIdentityUserId(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyLeaderTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectAllCountByForeignKeyLeaderTIdentityUserIdAsync(pk, databaseHelper);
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
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeyLeaderTIdentityUserIdPaged(Guid? id, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectAllByForeignKeyLeaderTIdentityUserIdPaged(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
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
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeyLeaderTIdentityUserIdPagedAsync(Guid? id, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectAllByForeignKeyLeaderTIdentityUserIdPagedAsync(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyLeaderTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return DeleteAllByForeignKeyLeaderTIdentityUserId(pk, databaseHelper);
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
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyLeaderTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await DeleteAllByForeignKeyLeaderTIdentityUserIdAsync(pk, databaseHelper);
		}



		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeyTMessageBoardKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TMessageBoardPrimaryKey(key);
			return SelectAllByForeignKeyTMessageBoardKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeyTMessageBoardKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TMessageBoardPrimaryKey(key);
			return await SelectAllByForeignKeyTMessageBoardKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeyTMessageBoardKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TMessageBoardPrimaryKey(key);
			return SelectAllCountByForeignKeyTMessageBoardKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeyTMessageBoardKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TMessageBoardPrimaryKey(key);
			return await SelectAllCountByForeignKeyTMessageBoardKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeyTMessageBoardKeyPaged(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TMessageBoardPrimaryKey(key);
			return SelectAllByForeignKeyTMessageBoardKeyPaged(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeyTMessageBoardKeyPagedAsync(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TMessageBoardPrimaryKey(key);
			return await SelectAllByForeignKeyTMessageBoardKeyPagedAsync(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeyTMessageBoardKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TMessageBoardPrimaryKey(key);
			return DeleteAllByForeignKeyTMessageBoardKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TMessageBoardPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeyTMessageBoardKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TMessageBoardPrimaryKey(key);
			return await DeleteAllByForeignKeyTMessageBoardKeyAsync(pk, databaseHelper);
		}



		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeySubscrptionTStripePlanKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TStripePlanPrimaryKey(key);
			return SelectAllByForeignKeySubscrptionTStripePlanKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeySubscrptionTStripePlanKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TStripePlanPrimaryKey(key);
			return await SelectAllByForeignKeySubscrptionTStripePlanKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static int SelectAllCountByForeignKeySubscrptionTStripePlanKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TStripePlanPrimaryKey(key);
			return SelectAllCountByForeignKeySubscrptionTStripePlanKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will count row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class Task<TGroups></returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<int> SelectAllCountByForeignKeySubscrptionTStripePlanKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TStripePlanPrimaryKey(key);
			return await SelectAllCountByForeignKeySubscrptionTStripePlanKeyAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups SelectAllByForeignKeySubscrptionTStripePlanKeyPaged(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TStripePlanPrimaryKey(key);
			return SelectAllByForeignKeySubscrptionTStripePlanKeyPaged(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="orderByStatement" type="string">The field value to number</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TGroups> SelectAllByForeignKeySubscrptionTStripePlanKeyPagedAsync(Guid? key, int pageNumber, int pageSize, string orderByStatement, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TStripePlanPrimaryKey(key);
			return await SelectAllByForeignKeySubscrptionTStripePlanKeyPagedAsync(pk, pageNumber, pageSize, orderByStatement, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteAllByForeignKeySubscrptionTStripePlanKey(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TStripePlanPrimaryKey(key);
			return DeleteAllByForeignKeySubscrptionTStripePlanKey(pk, databaseHelper);
		}

		/// <summary>
		/// This method will delete row(s) asynchronously from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="key" type="TStripePlanPrimaryKey">Primary Key information based on which data is to be deleted.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of boolean type as an indicator for operation success .</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAllByForeignKeySubscrptionTStripePlanKeyAsync(Guid? key, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TStripePlanPrimaryKey(key);
			return await DeleteAllByForeignKeySubscrptionTStripePlanKeyAsync(pk, databaseHelper);
		}

		#endregion	
		
		#region Methods (Private)
		
		/// <summary>
		/// Populates the fields of a single objects from the columns found in an open reader.
		/// </summary>
		/// <param name="obj" type="TGroup">Object of TGroup to populate</param>
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static void PopulateObjectFromReader(TGroupBase obj,IDataReader rdr) 
		{

			obj.Key = rdr.GetGuid(rdr.GetOrdinal(TGroupFields.Key));
			obj.LeaderTIdentityUserId = rdr.GetGuid(rdr.GetOrdinal(TGroupFields.LeaderTIdentityUserId));
			if (!rdr.IsDBNull(rdr.GetOrdinal(TGroupFields.SubscrptionTStripePlanKey)))
			{
				obj.SubscrptionTStripePlanKey = rdr.GetGuid(rdr.GetOrdinal(TGroupFields.SubscrptionTStripePlanKey));
			}
			
			obj.TMessageBoardKey = rdr.GetGuid(rdr.GetOrdinal(TGroupFields.TMessageBoardKey));
			obj.Name = rdr.GetString(rdr.GetOrdinal(TGroupFields.Name));
			obj.ShortName = rdr.GetString(rdr.GetOrdinal(TGroupFields.ShortName));
			obj.IsPublic = rdr.GetBoolean(rdr.GetOrdinal(TGroupFields.IsPublic));
			obj.TournamentCredits = rdr.GetInt32(rdr.GetOrdinal(TGroupFields.TournamentCredits));
			obj.IsSubscriptionActive = rdr.GetBoolean(rdr.GetOrdinal(TGroupFields.IsSubscriptionActive));
			obj.IsExtendedSubscriptionActive = rdr.GetBoolean(rdr.GetOrdinal(TGroupFields.IsExtendedSubscriptionActive));
			obj.IsSubscriptionExpireNotificationActive = rdr.GetBoolean(rdr.GetOrdinal(TGroupFields.IsSubscriptionExpireNotificationActive));
			obj.IsOfficial = rdr.GetBoolean(rdr.GetOrdinal(TGroupFields.IsOfficial));
			obj.IsSystem = rdr.GetBoolean(rdr.GetOrdinal(TGroupFields.IsSystem));
			obj.IsActive = rdr.GetBoolean(rdr.GetOrdinal(TGroupFields.IsActive));
			obj.DateTimeLastViewed = rdr.GetDateTime(rdr.GetOrdinal(TGroupFields.DateTimeLastViewed));
			obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(TGroupFields.TStamp));
			obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(TGroupFields.DateCreated));
			obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(TGroupFields.CreatedBy));
			if (!rdr.IsDBNull(rdr.GetOrdinal(TGroupFields.LastUpdatedBy)))
			{
				obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(TGroupFields.LastUpdatedBy));
			}
			
			obj.Source = rdr.GetString(rdr.GetOrdinal(TGroupFields.Source));

		}

		/// <summary>
		/// Populates the fields for multiple objects from the columns found in an open reader.
		/// </summary>
		///
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TGroups PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
		{
			TGroups list = new TGroups();
			
			while (rdr.Read())
			{
				TGroup obj = new TGroup(databaseHelper);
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
		/// <returns>Object of TGroups</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		internal static TGroups PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper) 
		{

			TGroups list = new TGroups();
			
            if (rdr.Read())
			{
				TGroup obj = new TGroup(databaseHelper);
				PopulateObjectFromReader(obj, rdr);
				list.Add(obj);
				while (rdr.Read())
				{
					obj = new TGroup(databaseHelper);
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
		/// Populates the parameters for the TGroup table stored procedures.
		/// </summary>
		///
		/// <param name="dh" type="DatabaseHelper">DatabaseHelper to populate parameters on</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			09-19-2025 12:12:53 PM				Created function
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

			// Pass the value of '_leaderTIdentityUserId' as parameter 'LeaderTIdentityUserId' of the stored procedure.
			dh.AddParameter("@LeaderTIdentityUserId", _leaderTIdentityUserId);

			// Pass the value of '_subscrptionTStripePlanKey' as parameter 'SubscrptionTStripePlanKey' of the stored procedure.
			if(_subscrptionTStripePlanKey is not null)
			  dh.AddParameter("@SubscrptionTStripePlanKey", _subscrptionTStripePlanKey);
			else
			  dh.AddParameter("@SubscrptionTStripePlanKey", DBNull.Value );

			// Pass the value of '_tMessageBoardKey' as parameter 'TMessageBoardKey' of the stored procedure.
			dh.AddParameter("@TMessageBoardKey", _tMessageBoardKey);

			// Pass the value of '_name' as parameter 'Name' of the stored procedure.
			dh.AddParameter("@Name", _name);

			// Pass the value of '_shortName' as parameter 'ShortName' of the stored procedure.
			dh.AddParameter("@ShortName", _shortName);

			// Pass the value of '_isPublic' as parameter 'IsPublic' of the stored procedure.
			if(_isPublic is not null)
			  dh.AddParameter("@IsPublic", _isPublic);
			else
			  dh.AddParameter("@IsPublic", DBNull.Value );

			// Pass the value of '_tournamentCredits' as parameter 'TournamentCredits' of the stored procedure.
			if(_tournamentCredits is not null)
			  dh.AddParameter("@TournamentCredits", _tournamentCredits);
			else
			  dh.AddParameter("@TournamentCredits", DBNull.Value );

			// Pass the value of '_isSubscriptionActive' as parameter 'IsSubscriptionActive' of the stored procedure.
			if(_isSubscriptionActive is not null)
			  dh.AddParameter("@IsSubscriptionActive", _isSubscriptionActive);
			else
			  dh.AddParameter("@IsSubscriptionActive", DBNull.Value );

			// Pass the value of '_isExtendedSubscriptionActive' as parameter 'IsExtendedSubscriptionActive' of the stored procedure.
			if(_isExtendedSubscriptionActive is not null)
			  dh.AddParameter("@IsExtendedSubscriptionActive", _isExtendedSubscriptionActive);
			else
			  dh.AddParameter("@IsExtendedSubscriptionActive", DBNull.Value );

			// Pass the value of '_isSubscriptionExpireNotificationActive' as parameter 'IsSubscriptionExpireNotificationActive' of the stored procedure.
			if(_isSubscriptionExpireNotificationActive is not null)
			  dh.AddParameter("@IsSubscriptionExpireNotificationActive", _isSubscriptionExpireNotificationActive);
			else
			  dh.AddParameter("@IsSubscriptionExpireNotificationActive", DBNull.Value );

			// Pass the value of '_isOfficial' as parameter 'IsOfficial' of the stored procedure.
			if(_isOfficial is not null)
			  dh.AddParameter("@IsOfficial", _isOfficial);
			else
			  dh.AddParameter("@IsOfficial", DBNull.Value );

			// Pass the value of '_isSystem' as parameter 'IsSystem' of the stored procedure.
			if(_isSystem is not null)
			  dh.AddParameter("@IsSystem", _isSystem);
			else
			  dh.AddParameter("@IsSystem", DBNull.Value );

			// Pass the value of '_isActive' as parameter 'IsActive' of the stored procedure.
			if(_isActive is not null)
			  dh.AddParameter("@IsActive", _isActive);
			else
			  dh.AddParameter("@IsActive", DBNull.Value );

			// Pass the value of '_dateTimeLastViewed' as parameter 'DateTimeLastViewed' of the stored procedure.
			if(_dateTimeLastViewed is not null)
			  dh.AddParameter("@DateTimeLastViewed", _dateTimeLastViewed);
			else
			  dh.AddParameter("@DateTimeLastViewed", DBNull.Value );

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
