//
// Class	:	TIdentityUserBase.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.14.3)
// Date		:	2025-07-08 15:42:21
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
	public partial class TIdentityUserFields
	{
		public const string Id                        = "Id";
		public const string TStateProvinceKey         = "TStateProvinceKey";
		public const string TCountryKey               = "TCountryKey";
		public const string Username                  = "Username";
		public const string Email                     = "Email";
		public const string EmailConfirmed            = "EmailConfirmed";
		public const string TermsAccepted             = "TermsAccepted";
		public const string FirstName                 = "FirstName";
		public const string LastName                  = "LastName";
		public const string PasswordHash              = "PasswordHash";
		public const string SecurityStamp             = "SecurityStamp";
		public const string PhoneNumber               = "PhoneNumber";
		public const string PhoneNumberConfirmed      = "PhoneNumberConfirmed";
		public const string TwoFactorEnabled          = "TwoFactorEnabled";
		public const string LockoutEnd                = "LockoutEnd";
		public const string LockoutEnabled            = "LockoutEnabled";
		public const string AccessFailedCount         = "AccessFailedCount";
		public const string StreetAddress1            = "StreetAddress1";
		public const string StreetAddress2            = "StreetAddress2";
		public const string City                      = "City";
		public const string ZipPostalCode             = "ZipPostalCode";
		public const string FakeUser                  = "FakeUser";
		public const string DateLastAccessed          = "DateLastAccessed";
		public const string DateJoined                = "DateJoined";
		public const string TStamp                    = "TStamp";
		public const string DateCreated               = "DateCreated";
		public const string CreatedBy                 = "CreatedBy";
		public const string LastUpdatedBy             = "LastUpdatedBy";
		public const string Source                    = "Source";
	}
	
	/// <summary>
	/// Data access class for the "TIdentityUser" table.
	/// </summary>
	[Serializable]
	public class TIdentityUserBase
	{
		
		#region Class Level Variables
		
		private DatabaseHelper? _databaseHelper = null;
    
		private Guid?          	_id                      	= null;
		private Guid           	_tStateProvinceKey       	= Guid.Empty;
		private Guid           	_tCountryKey             	= Guid.Empty;
		private string         	_username                	= string.Empty;
		private string         	_email                   	= string.Empty;
		private bool           	_emailConfirmed          	= false;
		private bool?          	_termsAccepted           	= false;
		private string         	_firstName               	= string.Empty;
		private string         	_lastName                	= string.Empty;
		private string         	_passwordHash            	= string.Empty;
		private string?        	_securityStamp           	= null;
		private string?        	_phoneNumber             	= null;
		private bool           	_phoneNumberConfirmed    	= false;
		private bool           	_twoFactorEnabled        	= false;
		private DateTime?      	_lockoutEnd              	= null;
		private bool           	_lockoutEnabled          	= false;
		private int?           	_accessFailedCount       	= 0;
		private string         	_streetAddress1          	= string.Empty;
		private string?        	_streetAddress2          	= "";
		private string         	_city                    	= string.Empty;
		private string         	_zipPostalCode           	= string.Empty;
		private bool?          	_fakeUser                	= false;
		private DateTime?      	_dateLastAccessed        	= null;
		private DateTime?      	_dateJoined              	= null;
		private DateTime?      	_tStamp                  	= null;
		private DateTime?      	_dateCreated             	= null;
		private string?        	_createdBy               	= null;
		private string?        	_lastUpdatedBy           	= null;
		private string?        	_source                  	= null;

		private TFantasyEntries? _tFantasyEntriesTIdentityUserId = null;
		private TGroups? _tGroupsLeaderTIdentityUserId = null;
		private TGroupToUsers? _tGroupToUsersTIdentityUserId = null;
		private TGroupUserInvites? _tGroupUserInvitesTIdentityUserId = null;
		private TIdentityLogins? _tIdentityLoginsUserId = null;
		private TIdentityUserClaims? _tIdentityUserClaimsUserId = null;
		private TIdentityUserRoles? _tIdentityUserRolesUserId = null;
		private TLeaderboardRecords? _tLeaderboardRecordsTIdentityUserId = null;
		private TMessageBoardItems? _tMessageBoardItemsTIdentityUserId = null;
		private TPaymentRecords? _tPaymentRecordsTIdentityUserId = null;
		private TRandomPickEntries? _tRandomPickEntriesTIdentityUserId = null;
		private TTraditionalEntries? _tTraditionalEntriesTIdentityUserId = null;
		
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
		public TIdentityUserBase(DatabaseHelper? databaseHelper = null) { 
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
		/// This property is mapped to the "TStateProvinceKey" field.  Mandatory.
		/// </summary>
		public Guid TStateProvinceKey
		{
			get 
			{ 
				return _tStateProvinceKey;
			}
			set 
			{
			
				_tStateProvinceKey = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "TCountryKey" field.  Mandatory.
		/// </summary>
		public Guid TCountryKey
		{
			get 
			{ 
				return _tCountryKey;
			}
			set 
			{
			
				_tCountryKey = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "Username" field. Length must be between 0 and 256 characters. Mandatory.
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
				
				if (value is not null && value.Length > 256)
					throw new ArgumentException("Username length must be between 0 and 256 characters.");
				
				if (value is not null)
				{		           
					_username = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "Email" field. Length must be between 0 and 256 characters. Mandatory.
		/// </summary>
		public string Email
		{
			get 
			{ 
				return _email.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 256)
					throw new ArgumentException("Email length must be between 0 and 256 characters.");
				
				if (value is not null)
				{		           
					_email = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "EmailConfirmed" field.  Mandatory.
		/// </summary>
		public bool EmailConfirmed
		{
			get 
			{ 
				return _emailConfirmed;
			}
			set 
			{
			
				_emailConfirmed = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "TermsAccepted" field.  If null, the database will use the default value.
		/// </summary>
		public bool? TermsAccepted
		{
			get 
			{ 
				return _termsAccepted;
			}
			set 
			{
			
				_termsAccepted = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "FirstName" field. Length must be between 0 and 50 characters. Mandatory.
		/// </summary>
		public string FirstName
		{
			get 
			{ 
				return _firstName.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 50)
					throw new ArgumentException("FirstName length must be between 0 and 50 characters.");
				
				if (value is not null)
				{		           
					_firstName = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "LastName" field. Length must be between 0 and 50 characters. Mandatory.
		/// </summary>
		public string LastName
		{
			get 
			{ 
				return _lastName.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 50)
					throw new ArgumentException("LastName length must be between 0 and 50 characters.");
				
				if (value is not null)
				{		           
					_lastName = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "PasswordHash" field. Length must be between 0 and 2147483647 characters. Mandatory.
		/// </summary>
		public string PasswordHash
		{
			get 
			{ 
				return _passwordHash.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 2147483647)
					throw new ArgumentException("PasswordHash length must be between 0 and 2147483647 characters.");
				
				if (value is not null)
				{		           
					_passwordHash = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "SecurityStamp" field. Length must be between 0 and 38 characters. If null, the database will use the default value.
		/// </summary>
		public string? SecurityStamp
		{
			get 
			{ 
				if (_securityStamp is null) return _securityStamp;
				return _securityStamp.Trim(); 
			}
			set 
			{
				if (value is null)
					_securityStamp = value;
				
				
				if (value is not null && value.Length > 38)
					throw new ArgumentException("SecurityStamp length must be between 0 and 38 characters.");
				
				if (value is not null)
				{		           
					_securityStamp = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "PhoneNumber" field. Length must be between 0 and 50 characters. If null, the database will use the default value.
		/// </summary>
		public string? PhoneNumber
		{
			get 
			{ 
				if (_phoneNumber is null) return _phoneNumber;
				return _phoneNumber.Trim(); 
			}
			set 
			{
				if (value is null)
					_phoneNumber = value;
				
				
				if (value is not null && value.Length > 50)
					throw new ArgumentException("PhoneNumber length must be between 0 and 50 characters.");
				
				if (value is not null)
				{		           
					_phoneNumber = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "PhoneNumberConfirmed" field.  Mandatory.
		/// </summary>
		public bool PhoneNumberConfirmed
		{
			get 
			{ 
				return _phoneNumberConfirmed;
			}
			set 
			{
			
				_phoneNumberConfirmed = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "TwoFactorEnabled" field.  Mandatory.
		/// </summary>
		public bool TwoFactorEnabled
		{
			get 
			{ 
				return _twoFactorEnabled;
			}
			set 
			{
			
				_twoFactorEnabled = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "LockoutEnd" field.  If null, the database will use the default value.
		/// </summary>
		public DateTime? LockoutEnd
		{
			get 
			{ 
				return _lockoutEnd;
			}
			set 
			{
			
				_lockoutEnd = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "LockoutEnabled" field.  Mandatory.
		/// </summary>
		public bool LockoutEnabled
		{
			get 
			{ 
				return _lockoutEnabled;
			}
			set 
			{
			
				_lockoutEnabled = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "AccessFailedCount" field.  If null, the database will use the default value.
		/// </summary>
		public int? AccessFailedCount
		{
			get 
			{ 
				return _accessFailedCount;
			}
			set 
			{
			
				_accessFailedCount = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "StreetAddress1" field. Length must be between 0 and 150 characters. Mandatory.
		/// </summary>
		public string StreetAddress1
		{
			get 
			{ 
				return _streetAddress1.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 150)
					throw new ArgumentException("StreetAddress1 length must be between 0 and 150 characters.");
				
				if (value is not null)
				{		           
					_streetAddress1 = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "StreetAddress2" field. Length must be between 0 and 150 characters. If null, the database will use the default value.
		/// </summary>
		public string? StreetAddress2
		{
			get 
			{ 
				if (_streetAddress2 is null) return _streetAddress2;
				return _streetAddress2.Trim(); 
			}
			set 
			{
				if (value is null)
					_streetAddress2 = value;
				
				
				if (value is not null && value.Length > 150)
					throw new ArgumentException("StreetAddress2 length must be between 0 and 150 characters.");
				
				if (value is not null)
				{		           
					_streetAddress2 = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "City" field. Length must be between 0 and 64 characters. Mandatory.
		/// </summary>
		public string City
		{
			get 
			{ 
				return _city.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 64)
					throw new ArgumentException("City length must be between 0 and 64 characters.");
				
				if (value is not null)
				{		           
					_city = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "ZipPostalCode" field. Length must be between 0 and 16 characters. Mandatory.
		/// </summary>
		public string ZipPostalCode
		{
			get 
			{ 
				return _zipPostalCode.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 16)
					throw new ArgumentException("ZipPostalCode length must be between 0 and 16 characters.");
				
				if (value is not null)
				{		           
					_zipPostalCode = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "FakeUser" field.  If null, the database will use the default value.
		/// </summary>
		public bool? FakeUser
		{
			get 
			{ 
				return _fakeUser;
			}
			set 
			{
			
				_fakeUser = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "DateLastAccessed" field.  If null, the database will use the default value.
		/// </summary>
		public DateTime? DateLastAccessed
		{
			get 
			{ 
				return _dateLastAccessed;
			}
			set 
			{
			
				_dateLastAccessed = value; 
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "DateJoined" field.  If null, the database will use the default value.
		/// </summary>
		public DateTime? DateJoined
		{
			get 
			{ 
				return _dateJoined;
			}
			set 
			{
			
				_dateJoined = value; 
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
		public TFantasyEntries? TFantasyEntriesUsingTIdentityUserId
		{
			get 
			{
				if (_tFantasyEntriesTIdentityUserId is null && Id is not null)
				{
					_tFantasyEntriesTIdentityUserId = new TFantasyEntries();
					_tFantasyEntriesTIdentityUserId = TFantasyEntry.SelectAllByForeignKeyTIdentityUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tFantasyEntriesTIdentityUserId; 
			}
			set 
			{
				  _tFantasyEntriesTIdentityUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TGroup'
		/// </summary>
		public TGroups? TGroupsUsingLeaderTIdentityUserId
		{
			get 
			{
				if (_tGroupsLeaderTIdentityUserId is null && Id is not null)
				{
					_tGroupsLeaderTIdentityUserId = new TGroups();
					_tGroupsLeaderTIdentityUserId = TGroup.SelectAllByForeignKeyLeaderTIdentityUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tGroupsLeaderTIdentityUserId; 
			}
			set 
			{
				  _tGroupsLeaderTIdentityUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TGroupToUser'
		/// </summary>
		public TGroupToUsers? TGroupToUsersUsingTIdentityUserId
		{
			get 
			{
				if (_tGroupToUsersTIdentityUserId is null && Id is not null)
				{
					_tGroupToUsersTIdentityUserId = new TGroupToUsers();
					_tGroupToUsersTIdentityUserId = TGroupToUser.SelectAllByForeignKeyTIdentityUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tGroupToUsersTIdentityUserId; 
			}
			set 
			{
				  _tGroupToUsersTIdentityUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TGroupUserInvite'
		/// </summary>
		public TGroupUserInvites? TGroupUserInvitesUsingTIdentityUserId
		{
			get 
			{
				if (_tGroupUserInvitesTIdentityUserId is null && Id is not null)
				{
					_tGroupUserInvitesTIdentityUserId = new TGroupUserInvites();
					_tGroupUserInvitesTIdentityUserId = TGroupUserInvite.SelectAllByForeignKeyTIdentityUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tGroupUserInvitesTIdentityUserId; 
			}
			set 
			{
				  _tGroupUserInvitesTIdentityUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TIdentityLogin'
		/// </summary>
		public TIdentityLogins? TIdentityLoginsUsingUserId
		{
			get 
			{
				if (_tIdentityLoginsUserId is null && Id is not null)
				{
					_tIdentityLoginsUserId = new TIdentityLogins();
					_tIdentityLoginsUserId = TIdentityLogin.SelectAllByForeignKeyUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tIdentityLoginsUserId; 
			}
			set 
			{
				  _tIdentityLoginsUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TIdentityUserClaim'
		/// </summary>
		public TIdentityUserClaims? TIdentityUserClaimsUsingUserId
		{
			get 
			{
				if (_tIdentityUserClaimsUserId is null && Id is not null)
				{
					_tIdentityUserClaimsUserId = new TIdentityUserClaims();
					_tIdentityUserClaimsUserId = TIdentityUserClaim.SelectAllByForeignKeyUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tIdentityUserClaimsUserId; 
			}
			set 
			{
				  _tIdentityUserClaimsUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TIdentityUserRole'
		/// </summary>
		public TIdentityUserRoles? TIdentityUserRolesUsingUserId
		{
			get 
			{
				if (_tIdentityUserRolesUserId is null && Id is not null)
				{
					_tIdentityUserRolesUserId = new TIdentityUserRoles();
					_tIdentityUserRolesUserId = TIdentityUserRole.SelectAllByForeignKeyUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tIdentityUserRolesUserId; 
			}
			set 
			{
				  _tIdentityUserRolesUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TLeaderboardRecord'
		/// </summary>
		public TLeaderboardRecords? TLeaderboardRecordsUsingTIdentityUserId
		{
			get 
			{
				if (_tLeaderboardRecordsTIdentityUserId is null && Id is not null)
				{
					_tLeaderboardRecordsTIdentityUserId = new TLeaderboardRecords();
					_tLeaderboardRecordsTIdentityUserId = TLeaderboardRecord.SelectAllByForeignKeyTIdentityUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tLeaderboardRecordsTIdentityUserId; 
			}
			set 
			{
				  _tLeaderboardRecordsTIdentityUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TMessageBoardItem'
		/// </summary>
		public TMessageBoardItems? TMessageBoardItemsUsingTIdentityUserId
		{
			get 
			{
				if (_tMessageBoardItemsTIdentityUserId is null && Id is not null)
				{
					_tMessageBoardItemsTIdentityUserId = new TMessageBoardItems();
					_tMessageBoardItemsTIdentityUserId = TMessageBoardItem.SelectAllByForeignKeyTIdentityUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tMessageBoardItemsTIdentityUserId; 
			}
			set 
			{
				  _tMessageBoardItemsTIdentityUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TPaymentRecord'
		/// </summary>
		public TPaymentRecords? TPaymentRecordsUsingTIdentityUserId
		{
			get 
			{
				if (_tPaymentRecordsTIdentityUserId is null && Id is not null)
				{
					_tPaymentRecordsTIdentityUserId = new TPaymentRecords();
					_tPaymentRecordsTIdentityUserId = TPaymentRecord.SelectAllByForeignKeyTIdentityUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tPaymentRecordsTIdentityUserId; 
			}
			set 
			{
				  _tPaymentRecordsTIdentityUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TRandomPickEntry'
		/// </summary>
		public TRandomPickEntries? TRandomPickEntriesUsingTIdentityUserId
		{
			get 
			{
				if (_tRandomPickEntriesTIdentityUserId is null && Id is not null)
				{
					_tRandomPickEntriesTIdentityUserId = new TRandomPickEntries();
					_tRandomPickEntriesTIdentityUserId = TRandomPickEntry.SelectAllByForeignKeyTIdentityUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tRandomPickEntriesTIdentityUserId; 
			}
			set 
			{
				  _tRandomPickEntriesTIdentityUserId = value;
			}
		}

		/// <summary>
		/// Provides access to the related table 'TTraditionalEntry'
		/// </summary>
		public TTraditionalEntries? TTraditionalEntriesUsingTIdentityUserId
		{
			get 
			{
				if (_tTraditionalEntriesTIdentityUserId is null && Id is not null)
				{
					_tTraditionalEntriesTIdentityUserId = new TTraditionalEntries();
					_tTraditionalEntriesTIdentityUserId = TTraditionalEntry.SelectAllByForeignKeyTIdentityUserId(new TIdentityUserPrimaryKey(Id), _databaseHelper);
				}                
				return _tTraditionalEntriesTIdentityUserId; 
			}
			set 
			{
				  _tTraditionalEntriesTIdentityUserId = value;
			}
		}		
		//This property is related to the table name that exist in database
		public static string TableName
		{
			get 
			{ 
				  return "TIdentityUser";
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
				     var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_Insert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server
			    {
				      var executionResult = dh.ExecuteReader("gsp_TIdentityUser_Insert");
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
						 
					     dh.ExecuteScalarOnBackupServer("gsp_TIdentityUser_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
				     var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_Insert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server 
			    {
				      var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_Insert");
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
						
					    await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityUser_Insert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_Update");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityUser_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_Update");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length is not 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityUser_Update", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			07-08-2025 3:42:21 PM		Created function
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
				     var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_Upsert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server
			    {
				      var executionResult = dh.ExecuteReader("gsp_TIdentityUser_Upsert");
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
						 
					     dh.ExecuteScalarOnBackupServer("gsp_TIdentityUser_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			07-08-2025 3:42:21 PM		Created function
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
				     var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_Upsert");
					 wasExecutionSuccessful = executionResult.WasSuccessful;
			    }
			    else //Try Primary Server 
			    {
				      var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_Upsert");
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
						
					    await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityUser_Upsert", CommandType.StoredProcedure, ConnectionState.CloseOnExit);			    
              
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
			
			// Pass the value of '_id' as parameter 'Id' of the stored procedure.
			if (_id is not null)
				dh.AddParameter("@Id", _id );
			else
				dh.AddParameter("@Id", DBNull.Value );
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			try
            {
                //Try Primary Server
                var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_Delete");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityUser_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
			
			// Pass the value of '_id' as parameter 'Id' of the stored procedure.
			if (_id is not null)
				dh.AddParameter("@Id", _id);
			else
				dh.AddParameter("@Id", DBNull.Value );
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			try
            {
                //Try Primary Server
                var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityUser_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Delete(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null) 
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
                var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_Delete");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityUser_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null) 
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_Delete");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityUser_Delete", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="field" type="TIdentityUserFields">Field of the class TIdentityUser</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
                var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_DeleteByField");
				wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityUser_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="field" type="TIdentityUserFields">Field of the class TIdentityUser</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
                var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_DeleteByField");
                wasExecutionSuccessful = executionResult.WasSuccessful;

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityUser_DeleteByField", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOne(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectByPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				TIdentityUser obj = new TIdentityUser(databaseHelper);	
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectByPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				TIdentityUser obj = new TIdentityUser(databaseHelper);	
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
		/// <returns>list of objects of class TIdentityUser in the form of object of TIdentityUsers </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUsers SelectAll(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			dh.AddParameter("@whereClause", DBNull.Value);
			dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);	
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TIdentityUser in the form of object of TIdentityUsers </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUsers> SelectAllAsync(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			dh.AddParameter("@whereClause", DBNull.Value);
			dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);	
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TIdentityUser in the form of object of TIdentityUsers </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUsers SelectAll(Func<IWhereStage, IOrderStage> queryBuilderFunc, int? numberOfRecordsToReturn = null, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TIdentityUser in the form of object of TIdentityUsers </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUsers> SelectAllAsync(Func<IWhereStage, IOrderStage> queryBuilderFunc, int? numberOfRecordsToReturn = null, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TIdentityUser</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TIdentityUser in the form of an object of class TIdentityUsers</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUsers SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return SelectByField(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TIdentityUser</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TIdentityUser in the form of an object of class TIdentityUsers</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUsers> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class TIdentityUser</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TIdentityUser in the form of an object of class TIdentityUsers</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUsers SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TIdentityUser</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TIdentityUser in the form of an object of class TIdentityUsers</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUsers> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TIdentityUser in the form of object of TIdentityUsers </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUsers SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class TIdentityUser in the form of object of TIdentityUsers </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUsers> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TIdentityUser</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TIdentityUser in the form of an object of class TIdentityUsers</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUsers SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class TIdentityUser</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TIdentityUser in the form of an object of class TIdentityUsers</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUsers> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
			
			var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_SelectAllCount");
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_SelectAllCount");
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
		/// <param name="field" type="TIdentityUserFields">Field of the class TIdentityUser</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
			
			var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_ExistsByField");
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
		/// <param name="field" type="TIdentityUserFields">Field of the class TIdentityUser</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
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
			

			var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_ExistsByField");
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Exists(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_ExistsByPrimaryKey");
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_ExistsByPrimaryKey");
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
		/// <param name="id" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOne(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOne(pk, databaseHelper);
		}

		/// <summary>
		/// This method will asynchronously return an object representing the record matching the primary key information specified.
		/// </summary>
		///
		/// <param name="id" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will Delete one row from the database using the primary key information
		/// </summary>
		///
		/// <param name="id" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Delete(Guid? id, DatabaseHelper? databaseHelper = null) 
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return Delete(pk, databaseHelper);
		}

		/// <summary>
		/// This method will asynchronously Delete one row from the database using the primary key information
		/// </summary>
		///
		/// <param name="id" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteAsync(Guid? id, DatabaseHelper? databaseHelper = null) 
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await DeleteAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will check if a row exists in the table using the value of the primary key
		/// </summary>
		///
		/// <param name="id" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Exists(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return Exists(pk, databaseHelper);
		}

		/// <summary>
		/// This method will asynchronously check if a row exists in the table using the value of the primary key
		/// </summary>
		///
		/// <param name="id" type="Guid?">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await ExistsAsync(pk, databaseHelper);
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTFantasyEntriesUsingTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTFantasyEntriesUsingTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TFantasyEntriesUsingTIdentityUserId = TFantasyEntry.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTFantasyEntriesUsingTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTFantasyEntriesUsingTIdentityUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TFantasyEntriesUsingTIdentityUserId = TFantasyEntry.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTGroupsUsingLeaderTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTGroupsUsingLeaderTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupsUsingLeaderTIdentityUserId = TGroup.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTGroupsUsingLeaderTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTGroupsUsingLeaderTIdentityUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupsUsingLeaderTIdentityUserId = TGroup.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTGroupToUsersUsingTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTGroupToUsersUsingTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupToUsersUsingTIdentityUserId = TGroupToUser.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTGroupToUsersUsingTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTGroupToUsersUsingTIdentityUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupToUsersUsingTIdentityUserId = TGroupToUser.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTGroupUserInvitesUsingTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTGroupUserInvitesUsingTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupUserInvitesUsingTIdentityUserId = TGroupUserInvite.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTGroupUserInvitesUsingTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTGroupUserInvitesUsingTIdentityUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TGroupUserInvitesUsingTIdentityUserId = TGroupUserInvite.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTIdentityLoginsUsingUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTIdentityLoginsUsingUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TIdentityLoginsUsingUserId = TIdentityLogin.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTIdentityLoginsUsingUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTIdentityLoginsUsingUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TIdentityLoginsUsingUserId = TIdentityLogin.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTIdentityUserClaimsUsingUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTIdentityUserClaimsUsingUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TIdentityUserClaimsUsingUserId = TIdentityUserClaim.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTIdentityUserClaimsUsingUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTIdentityUserClaimsUsingUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TIdentityUserClaimsUsingUserId = TIdentityUserClaim.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTIdentityUserRolesUsingUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTIdentityUserRolesUsingUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TIdentityUserRolesUsingUserId = TIdentityUserRole.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTIdentityUserRolesUsingUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTIdentityUserRolesUsingUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TIdentityUserRolesUsingUserId = TIdentityUserRole.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTLeaderboardRecordsUsingTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTLeaderboardRecordsUsingTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TLeaderboardRecordsUsingTIdentityUserId = TLeaderboardRecord.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTLeaderboardRecordsUsingTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTLeaderboardRecordsUsingTIdentityUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TLeaderboardRecordsUsingTIdentityUserId = TLeaderboardRecord.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTMessageBoardItemsUsingTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTMessageBoardItemsUsingTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TMessageBoardItemsUsingTIdentityUserId = TMessageBoardItem.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTMessageBoardItemsUsingTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTMessageBoardItemsUsingTIdentityUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TMessageBoardItemsUsingTIdentityUserId = TMessageBoardItem.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTPaymentRecordsUsingTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTPaymentRecordsUsingTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TPaymentRecordsUsingTIdentityUserId = TPaymentRecord.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTPaymentRecordsUsingTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTPaymentRecordsUsingTIdentityUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TPaymentRecordsUsingTIdentityUserId = TPaymentRecord.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTRandomPickEntriesUsingTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTRandomPickEntriesUsingTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TRandomPickEntriesUsingTIdentityUserId = TRandomPickEntry.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTRandomPickEntriesUsingTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTRandomPickEntriesUsingTIdentityUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TRandomPickEntriesUsingTIdentityUserId = TRandomPickEntry.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTTraditionalEntriesUsingTIdentityUserId(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectOneWithTTraditionalEntriesUsingTIdentityUserId");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TTraditionalEntriesUsingTIdentityUserId = TTraditionalEntry.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="pk" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTTraditionalEntriesUsingTIdentityUserIdAsync(TIdentityUserPrimaryKey pk, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			TIdentityUser? obj = null;
			
			// Pass the values of all key parameters to the stored procedure.
			System.Collections.Specialized.NameValueCollection nvc = pk.GetKeysAndValues();
			foreach (string nvcKey in nvc.Keys)
			{
				dh.AddParameter("@" + nvcKey,nvc[nvcKey] );			
			}
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectOneWithTTraditionalEntriesUsingTIdentityUserId");			
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj,dr);
				
				dr.NextResult();
				
				//Get the child records.
				obj.TTraditionalEntriesUsingTIdentityUserId = TTraditionalEntry.PopulateObjectsFromReader(dr, databaseHelper);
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
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTFantasyEntriesUsingTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTFantasyEntriesUsingTIdentityUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTFantasyEntriesUsingTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTFantasyEntriesUsingTIdentityUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTGroupsUsingLeaderTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTGroupsUsingLeaderTIdentityUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTGroupsUsingLeaderTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTGroupsUsingLeaderTIdentityUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTGroupToUsersUsingTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTGroupToUsersUsingTIdentityUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTGroupToUsersUsingTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTGroupToUsersUsingTIdentityUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTGroupUserInvitesUsingTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTGroupUserInvitesUsingTIdentityUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTGroupUserInvitesUsingTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTGroupUserInvitesUsingTIdentityUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTIdentityLoginsUsingUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTIdentityLoginsUsingUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTIdentityLoginsUsingUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTIdentityLoginsUsingUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTIdentityUserClaimsUsingUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTIdentityUserClaimsUsingUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTIdentityUserClaimsUsingUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTIdentityUserClaimsUsingUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTIdentityUserRolesUsingUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTIdentityUserRolesUsingUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTIdentityUserRolesUsingUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTIdentityUserRolesUsingUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTLeaderboardRecordsUsingTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTLeaderboardRecordsUsingTIdentityUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTLeaderboardRecordsUsingTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTLeaderboardRecordsUsingTIdentityUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTMessageBoardItemsUsingTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTMessageBoardItemsUsingTIdentityUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTMessageBoardItemsUsingTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTMessageBoardItemsUsingTIdentityUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTPaymentRecordsUsingTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTPaymentRecordsUsingTIdentityUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTPaymentRecordsUsingTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTPaymentRecordsUsingTIdentityUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTRandomPickEntriesUsingTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTRandomPickEntriesUsingTIdentityUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTRandomPickEntriesUsingTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTRandomPickEntriesUsingTIdentityUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneWithTTraditionalEntriesUsingTIdentityUserId(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return SelectOneWithTTraditionalEntriesUsingTIdentityUserId(pk, databaseHelper);
		}
		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified 
		/// along with the details of the child table.
		/// </summary>
		///
		/// <param name="id" type="TIdentityUserPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneWithTTraditionalEntriesUsingTIdentityUserIdAsync(Guid? id, DatabaseHelper? databaseHelper = null)
		{
			var pk = new TIdentityUserPrimaryKey(id);
			return await SelectOneWithTTraditionalEntriesUsingTIdentityUserIdAsync(pk, databaseHelper);
		}
		/// <summary>
		/// This method will select record based on the unique key value
		/// </summary>
		///
		/// <param name="email" type="string">email</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneByUQ_TIdentityUser_Email(string email, DatabaseHelper? databaseHelper = null) 
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'email' as parameter 'Email' of the stored procedure.
			dh.AddParameter("@Email", email);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectByUQ_TIdentityUser_Email");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TIdentityUser obj = new TIdentityUser(databaseHelper);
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
		/// <param name="username" type="string">username</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUser? SelectOneByUQ_TIdentityUser_Username(string username, DatabaseHelper? databaseHelper = null) 
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'username' as parameter 'Username' of the stored procedure.
			dh.AddParameter("@Username", username);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_TIdentityUser_SelectByUQ_TIdentityUser_Username");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TIdentityUser obj = new TIdentityUser(databaseHelper);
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
		/// <param name="email" type="string">email</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneByUQ_TIdentityUser_EmailAsync(string email, DatabaseHelper? databaseHelper = null) 
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'email' as parameter 'Email' of the stored procedure.
			dh.AddParameter("@Email", email);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectByUQ_TIdentityUser_Email");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TIdentityUser obj = new TIdentityUser(databaseHelper);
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
		/// <param name="username" type="string">username</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of class TIdentityUser</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TIdentityUser?> SelectOneByUQ_TIdentityUser_UsernameAsync(string username, DatabaseHelper? databaseHelper = null) 
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'username' as parameter 'Username' of the stored procedure.
			dh.AddParameter("@Username", username);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_SelectByUQ_TIdentityUser_Username");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TIdentityUser obj = new TIdentityUser(databaseHelper);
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
		/// <param name="email" type="string">email</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Boolean flag to indicate success of execution (true).</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteOneByUQ_TIdentityUser_Email(string email, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'email' as parameter 'Email' of the stored procedure.
			dh.AddParameter("@Email", email);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteNonQuery("gsp_TIdentityUser_DeleteByUQ_TIdentityUser_Email");
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			//close connection
			dh.Dispose();
			return wasExecutionSuccessful;
			
		}

		/// <summary>
		/// This method will delete record based on the unique key value
		/// </summary>
		///    
		/// <param name="username" type="string">username</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Boolean flag to indicate success of execution (true).</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool DeleteOneByUQ_TIdentityUser_Username(string username, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'username' as parameter 'Username' of the stored procedure.
			dh.AddParameter("@Username", username);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteNonQuery("gsp_TIdentityUser_DeleteByUQ_TIdentityUser_Username");
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			//close connection
			dh.Dispose();
			return wasExecutionSuccessful;
			
		}

		/// <summary>
		/// This method will asynchronously delete record based on the unique key value
		/// </summary>
		///    
		/// <param name="email" type="string">email</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Boolean flag to indicate success of execution (true).</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteOneByUQ_TIdentityUser_EmailAsync(string email, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'email' as parameter 'Email' of the stored procedure.
			dh.AddParameter("@Email", email);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteNonQueryAsync("gsp_TIdentityUser_DeleteByUQ_TIdentityUser_Email");
			wasExecutionSuccessful = executionResult.WasSuccessful;
			
			//close connection
			dh.Dispose();
			return wasExecutionSuccessful;
			
		}

		/// <summary>
		/// This method will asynchronously delete record based on the unique key value
		/// </summary>
		///    
		/// <param name="username" type="string">username</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Boolean flag to indicate success of execution (true).</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> DeleteOneByUQ_TIdentityUser_UsernameAsync(string username, DatabaseHelper? databaseHelper = null) 
		{
			
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the value of 'username' as parameter 'Username' of the stored procedure.
			dh.AddParameter("@Username", username);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteNonQueryAsync("gsp_TIdentityUser_DeleteByUQ_TIdentityUser_Username");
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
		/// DLGenerator			07-08-2025 3:42:21 PM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public bool UpsertUsingUQ_TIdentityUser_Email(bool getBackValues = false) 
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
                    var executionResult = dh.ExecuteReader("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Email");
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
                   var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Email");
				   wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Email", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			07-08-2025 3:42:21 PM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public bool UpsertUsingUQ_TIdentityUser_Username(bool getBackValues = false) 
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
                    var executionResult = dh.ExecuteReader("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Username");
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
                   var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Username");
				   wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        dh.ExecuteScalarOnBackupServer("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Username", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			07-08-2025 3:42:21 PM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public async Task<bool> UpsertUsingUQ_TIdentityUser_EmailAsync(bool getBackValues = false) 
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
                    var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Email");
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
                    var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Email");
					wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Email", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			07-08-2025 3:42:21 PM		Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public async Task<bool> UpsertUsingUQ_TIdentityUser_UsernameAsync(bool getBackValues = false) 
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
                    var executionResult = await dh.ExecuteReaderAsync("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Username");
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
                    var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Username");
					wasExecutionSuccessful = executionResult.WasSuccessful;
                }

                //Try Backup Server if Primary Server Succeeds (to keep both servers in sync).
                if (dh.ShouldUseBackupServer && wasExecutionSuccessful && dh.BackupConnectionString.Length != 0)
                {
                    try
                    {
                        PopulateDatabaseHelperParameters(dh);

                        await dh.ExecuteScalarOnBackupServerAsync("gsp_TIdentityUser_UpsertUsingUQ_TIdentityUser_Username", CommandType.StoredProcedure, ConnectionState.CloseOnExit);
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool ExistsByUQ_TIdentityUser_Email(string email, DatabaseHelper? databaseHelper = null)
		{
			
			bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			//Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Email",email);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_ExistsByUQ_TIdentityUser_Email");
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool ExistsByUQ_TIdentityUser_Username(string username, DatabaseHelper? databaseHelper = null)
		{
			
			bool wasExecutionSuccessful = false;
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			//Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Username",username);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteScalar("gsp_TIdentityUser_ExistsByUQ_TIdentityUser_Username");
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsByUQ_TIdentityUser_EmailAsync(string email, DatabaseHelper? databaseHelper = null)
		{
			
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			//Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Email",email);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_ExistsByUQ_TIdentityUser_Email");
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
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsByUQ_TIdentityUser_UsernameAsync(string username, DatabaseHelper? databaseHelper = null)
		{
			
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			
			//Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Username",username);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_TIdentityUser_ExistsByUQ_TIdentityUser_Username");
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
		/// <param name="obj" type="TIdentityUser">Object of TIdentityUser to populate</param>
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static void PopulateObjectFromReader(TIdentityUserBase obj,IDataReader rdr) 
		{

			obj.Id = rdr.GetGuid(rdr.GetOrdinal(TIdentityUserFields.Id));
			obj.TStateProvinceKey = rdr.GetGuid(rdr.GetOrdinal(TIdentityUserFields.TStateProvinceKey));
			obj.TCountryKey = rdr.GetGuid(rdr.GetOrdinal(TIdentityUserFields.TCountryKey));
			obj.Username = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.Username));
			obj.Email = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.Email));
			obj.EmailConfirmed = rdr.GetBoolean(rdr.GetOrdinal(TIdentityUserFields.EmailConfirmed));
			obj.TermsAccepted = rdr.GetBoolean(rdr.GetOrdinal(TIdentityUserFields.TermsAccepted));
			obj.FirstName = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.FirstName));
			obj.LastName = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.LastName));
			obj.PasswordHash = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.PasswordHash));
			if (!rdr.IsDBNull(rdr.GetOrdinal(TIdentityUserFields.SecurityStamp)))
			{
				obj.SecurityStamp = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.SecurityStamp));
			}
			
			if (!rdr.IsDBNull(rdr.GetOrdinal(TIdentityUserFields.PhoneNumber)))
			{
				obj.PhoneNumber = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.PhoneNumber));
			}
			
			obj.PhoneNumberConfirmed = rdr.GetBoolean(rdr.GetOrdinal(TIdentityUserFields.PhoneNumberConfirmed));
			obj.TwoFactorEnabled = rdr.GetBoolean(rdr.GetOrdinal(TIdentityUserFields.TwoFactorEnabled));
			if (!rdr.IsDBNull(rdr.GetOrdinal(TIdentityUserFields.LockoutEnd)))
			{
				obj.LockoutEnd = rdr.GetDateTime(rdr.GetOrdinal(TIdentityUserFields.LockoutEnd));
			}
			
			obj.LockoutEnabled = rdr.GetBoolean(rdr.GetOrdinal(TIdentityUserFields.LockoutEnabled));
			obj.AccessFailedCount = rdr.GetInt32(rdr.GetOrdinal(TIdentityUserFields.AccessFailedCount));
			obj.StreetAddress1 = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.StreetAddress1));
			obj.StreetAddress2 = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.StreetAddress2));
			obj.City = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.City));
			obj.ZipPostalCode = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.ZipPostalCode));
			obj.FakeUser = rdr.GetBoolean(rdr.GetOrdinal(TIdentityUserFields.FakeUser));
			obj.DateLastAccessed = rdr.GetDateTime(rdr.GetOrdinal(TIdentityUserFields.DateLastAccessed));
			obj.DateJoined = rdr.GetDateTime(rdr.GetOrdinal(TIdentityUserFields.DateJoined));
			obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(TIdentityUserFields.TStamp));
			obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(TIdentityUserFields.DateCreated));
			obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.CreatedBy));
			if (!rdr.IsDBNull(rdr.GetOrdinal(TIdentityUserFields.LastUpdatedBy)))
			{
				obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.LastUpdatedBy));
			}
			
			obj.Source = rdr.GetString(rdr.GetOrdinal(TIdentityUserFields.Source));

		}

		/// <summary>
		/// Populates the fields for multiple objects from the columns found in an open reader.
		/// </summary>
		///
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of TIdentityUsers</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUsers PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
		{
			TIdentityUsers list = new TIdentityUsers();
			
			while (rdr.Read())
			{
				TIdentityUser obj = new TIdentityUser(databaseHelper);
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
		/// <returns>Object of TIdentityUsers</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		internal static TIdentityUsers PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper) 
		{

			TIdentityUsers list = new TIdentityUsers();
			
            if (rdr.Read())
			{
				TIdentityUser obj = new TIdentityUser(databaseHelper);
				PopulateObjectFromReader(obj, rdr);
				list.Add(obj);
				while (rdr.Read())
				{
					obj = new TIdentityUser(databaseHelper);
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
		/// Populates the parameters for the TIdentityUser table stored procedures.
		/// </summary>
		///
		/// <param name="dh" type="DatabaseHelper">DatabaseHelper to populate parameters on</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			07-08-2025 3:42:21 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		internal void PopulateDatabaseHelperParameters(DatabaseHelper dh)
		{
			// Pass the value of '_id' as parameter 'Id' of the stored procedure.
			if(_id is not null)
			  dh.AddParameter("@Id", _id);
			else
			  dh.AddParameter("@Id", DBNull.Value );

			// Pass the value of '_tStateProvinceKey' as parameter 'TStateProvinceKey' of the stored procedure.
			dh.AddParameter("@TStateProvinceKey", _tStateProvinceKey);

			// Pass the value of '_tCountryKey' as parameter 'TCountryKey' of the stored procedure.
			dh.AddParameter("@TCountryKey", _tCountryKey);

			// Pass the value of '_username' as parameter 'Username' of the stored procedure.
			dh.AddParameter("@Username", _username);

			// Pass the value of '_email' as parameter 'Email' of the stored procedure.
			dh.AddParameter("@Email", _email);

			// Pass the value of '_emailConfirmed' as parameter 'EmailConfirmed' of the stored procedure.
			dh.AddParameter("@EmailConfirmed", _emailConfirmed);

			// Pass the value of '_termsAccepted' as parameter 'TermsAccepted' of the stored procedure.
			if(_termsAccepted is not null)
			  dh.AddParameter("@TermsAccepted", _termsAccepted);
			else
			  dh.AddParameter("@TermsAccepted", DBNull.Value );

			// Pass the value of '_firstName' as parameter 'FirstName' of the stored procedure.
			dh.AddParameter("@FirstName", _firstName);

			// Pass the value of '_lastName' as parameter 'LastName' of the stored procedure.
			dh.AddParameter("@LastName", _lastName);

			// Pass the value of '_passwordHash' as parameter 'PasswordHash' of the stored procedure.
			dh.AddParameter("@PasswordHash", _passwordHash);

			// Pass the value of '_securityStamp' as parameter 'SecurityStamp' of the stored procedure.
			if(_securityStamp is not null)
			  dh.AddParameter("@SecurityStamp", _securityStamp);
			else
			  dh.AddParameter("@SecurityStamp", DBNull.Value );

			// Pass the value of '_phoneNumber' as parameter 'PhoneNumber' of the stored procedure.
			if(_phoneNumber is not null)
			  dh.AddParameter("@PhoneNumber", _phoneNumber);
			else
			  dh.AddParameter("@PhoneNumber", DBNull.Value );

			// Pass the value of '_phoneNumberConfirmed' as parameter 'PhoneNumberConfirmed' of the stored procedure.
			dh.AddParameter("@PhoneNumberConfirmed", _phoneNumberConfirmed);

			// Pass the value of '_twoFactorEnabled' as parameter 'TwoFactorEnabled' of the stored procedure.
			dh.AddParameter("@TwoFactorEnabled", _twoFactorEnabled);

			// Pass the value of '_lockoutEnd' as parameter 'LockoutEnd' of the stored procedure.
			if(_lockoutEnd is not null)
			  dh.AddParameter("@LockoutEnd", _lockoutEnd);
			else
			  dh.AddParameter("@LockoutEnd", DBNull.Value );

			// Pass the value of '_lockoutEnabled' as parameter 'LockoutEnabled' of the stored procedure.
			dh.AddParameter("@LockoutEnabled", _lockoutEnabled);

			// Pass the value of '_accessFailedCount' as parameter 'AccessFailedCount' of the stored procedure.
			if(_accessFailedCount is not null)
			  dh.AddParameter("@AccessFailedCount", _accessFailedCount);
			else
			  dh.AddParameter("@AccessFailedCount", DBNull.Value );

			// Pass the value of '_streetAddress1' as parameter 'StreetAddress1' of the stored procedure.
			dh.AddParameter("@StreetAddress1", _streetAddress1);

			// Pass the value of '_streetAddress2' as parameter 'StreetAddress2' of the stored procedure.
			if(_streetAddress2 is not null)
			  dh.AddParameter("@StreetAddress2", _streetAddress2);
			else
			  dh.AddParameter("@StreetAddress2", DBNull.Value );

			// Pass the value of '_city' as parameter 'City' of the stored procedure.
			dh.AddParameter("@City", _city);

			// Pass the value of '_zipPostalCode' as parameter 'ZipPostalCode' of the stored procedure.
			dh.AddParameter("@ZipPostalCode", _zipPostalCode);

			// Pass the value of '_fakeUser' as parameter 'FakeUser' of the stored procedure.
			if(_fakeUser is not null)
			  dh.AddParameter("@FakeUser", _fakeUser);
			else
			  dh.AddParameter("@FakeUser", DBNull.Value );

			// Pass the value of '_dateLastAccessed' as parameter 'DateLastAccessed' of the stored procedure.
			if(_dateLastAccessed is not null)
			  dh.AddParameter("@DateLastAccessed", _dateLastAccessed);
			else
			  dh.AddParameter("@DateLastAccessed", DBNull.Value );

			// Pass the value of '_dateJoined' as parameter 'DateJoined' of the stored procedure.
			if(_dateJoined is not null)
			  dh.AddParameter("@DateJoined", _dateJoined);
			else
			  dh.AddParameter("@DateJoined", DBNull.Value );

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
