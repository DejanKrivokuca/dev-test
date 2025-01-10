//
// Class	:	VEntryBase.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.12.0)
// Date		:	2025-01-09 18:35:25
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
	public partial class VEntryFields
	{
		public const string Key                       = "Key";
		public const string TIdentityUserId           = "TIdentityUserId";
		public const string Name                      = "Name";
		public const string Type                      = "Type";
		public const string TOfficialTournamentToGameTypeKey = "TOfficialTournamentToGameTypeKey";
		public const string TGroupToTournamentKey     = "TGroupToTournamentKey";
		public const string TBracketKey               = "TBracketKey";
		public const string TTeamKey                  = "TTeamKey";
		public const string DateTimeEntered           = "DateTimeEntered";
		public const string DateTimeUpdated           = "DateTimeUpdated";
		public const string TStamp                    = "TStamp";
		public const string DateCreated               = "DateCreated";
		public const string CreatedBy                 = "CreatedBy";
		public const string LastUpdatedBy             = "LastUpdatedBy";
		public const string Source                    = "Source";
	}
	
	/// <summary>
	/// Data access class for the "VEntry" table.
	/// </summary>
	[Serializable]
	public class VEntryBase
	{
		
		#region Class Level Variables
		
		private DatabaseHelper? _databaseHelper = null;
    
		private Guid           	_key                     	= Guid.Empty;
		private Guid           	_tIdentityUserId         	= Guid.Empty;
		private string?        	_name                    	= null;
		private string         	_type                    	= string.Empty;
		private Guid?          	_tOfficialTournamentToGameTypeKey	= null;
		private Guid?          	_tGroupToTournamentKey   	= null;
		private Guid?          	_tBracketKey             	= null;
		private Guid?          	_tTeamKey                	= null;
		private DateTime       	_dateTimeEntered         	= DateTime.Now;
		private DateTime?      	_dateTimeUpdated         	= null;
		private DateTime       	_tStamp                  	= DateTime.Now;
		private DateTime       	_dateCreated             	= DateTime.Now;
		private string         	_createdBy               	= string.Empty;
		private string?        	_lastUpdatedBy           	= null;
		private string         	_source                  	= string.Empty;
		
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
		public VEntryBase(DatabaseHelper? databaseHelper = null) { 
                _databaseHelper = databaseHelper;
          }
					
		#endregion
		
		#region Properties

		
		/// <summary>
		/// Returns the identifier of the persistent object. Mandatory.
		/// </summary>
		public Guid Key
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
		/// This property is mapped to the "TIdentityUserId" field.  Mandatory.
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
		/// This property is mapped to the "Name" field. Length must be between 0 and 50 characters. If null, the database will use the default value.
		/// </summary>
		public string? Name
		{
			get 
			{ 
				if (_name is null) return _name;
				return _name.Trim(); 
			}
			set 
			{
				if (value is null)
					_name = value;
				
				
				if (value is not null && value.Length > 50)
					throw new ArgumentException("Name length must be between 0 and 50 characters.");
				
				if (value is not null)
				{		           
					_name = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "Type" field. Length must be between 0 and 16 characters. Mandatory.
		/// </summary>
		public string Type
		{
			get 
			{ 
				return _type.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
				if (value is not null && value.Length > 16)
					throw new ArgumentException("Type length must be between 0 and 16 characters.");
				
				if (value is not null)
				{		           
					_type = value.Trim(); 
				}
			}
		}
      

		
		/// <summary>
		/// This property is mapped to the "TOfficialTournamentToGameTypeKey" field.  If null, the database will use the default value.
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
		/// This property is mapped to the "TGroupToTournamentKey" field.  If null, the database will use the default value.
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
		/// This property is mapped to the "TBracketKey" field.  If null, the database will use the default value.
		/// </summary>
		public Guid? TBracketKey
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
		/// This property is mapped to the "TTeamKey" field.  If null, the database will use the default value.
		/// </summary>
		public Guid? TTeamKey
		{
			get 
			{ 
				return _tTeamKey;
			}
			set 
			{
			
				_tTeamKey = value; 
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
		/// This property is mapped to the "DateTimeUpdated" field.  If null, the database will use the default value.
		/// </summary>
		public DateTime? DateTimeUpdated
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
		/// This property is mapped to the "TStamp" field.  Mandatory.
		/// </summary>
		public DateTime TStamp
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
		/// This property is mapped to the "DateCreated" field.  Mandatory.
		/// </summary>
		public DateTime DateCreated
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
		/// This property is mapped to the "CreatedBy" field. Length must be between 0 and 50 characters. Mandatory.
		/// </summary>
		public string CreatedBy
		{
			get 
			{ 
				return _createdBy.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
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
		/// This property is mapped to the "Source" field. Length must be between 0 and 50 characters. Mandatory.
		/// </summary>
		public string Source
		{
			get 
			{ 
				return _source.Trim();
			}
			set 
			{
				
				if (value is null)
					throw new ArgumentNullException("value", "Value is null.");
				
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
				  return "VEntry";
			}
		}
      

		#endregion
		
		#region Methods (Public)

		/// <summary>
		/// This method will return an object representing the record matching the primary key information specified.
		/// </summary>
		///
		/// <param name="pk" type="VEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class VEntry</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static VEntry? SelectOne(VEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_VEntry_SelectByPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				VEntry obj = new VEntry(databaseHelper);	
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
		/// <param name="pk" type="VEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>object of class VEntry</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<VEntry?> SelectOneAsync(VEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_VEntry_SelectByPrimaryKey");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			if (dr.Read())
			{
				VEntry obj = new VEntry(databaseHelper);	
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
		/// <returns>list of objects of class VEntry in the form of object of VEntries </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static VEntries SelectAll(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			dh.AddParameter("@whereClause", DBNull.Value);
			dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);	
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("gsp_VEntry_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			VEntries list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class VEntry in the form of object of VEntries </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<VEntries> SelectAllAsync(DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			dh.AddParameter("@whereClause", DBNull.Value);
			dh.AddParameter("@numberOfRecordsToReturn", DBNull.Value);	
						// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_VEntry_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			VEntries list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class VEntry in the form of object of VEntries </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static VEntries SelectAll(Func<IWhereStage, IOrderStage> queryBuilderFunc, int? numberOfRecordsToReturn = null, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_VEntry_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			VEntries list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class VEntry in the form of object of VEntries </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<VEntries> SelectAllAsync(Func<IWhereStage, IOrderStage> queryBuilderFunc, int? numberOfRecordsToReturn = null, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_VEntry_SelectAll");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			VEntries list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class VEntry</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class VEntry in the form of an object of class VEntries</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static VEntries SelectByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return SelectByField(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// Deprecated. Use SelectByFieldAsync(string field, object fieldValue, object fieldValue2, TypeOperation typeOperation) instead. This method will asynchronously get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class VEntry</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class VEntry in the form of an object of class VEntries</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<VEntries> SelectByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			return await SelectByFieldAsync(field, fieldValue, null, TypeOperation.Equal, null, null, databaseHelper);
			
		}

		/// <summary>
		/// This method will get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="field" type="string">Field of the class VEntry</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class VEntry in the form of an object of class VEntries</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static VEntries SelectByField(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_VEntry_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			VEntries list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class VEntry</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class VEntry in the form of an object of class VEntries</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<VEntries> SelectByFieldAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, string? orderByField = null, string orderByDirection = "ASC", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_VEntry_SelectByField");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			VEntries list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class VEntry in the form of object of VEntries </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static VEntries SelectAllPaged(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_VEntry_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			VEntries list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>list of objects of class VEntry in the form of object of VEntries </returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<VEntries> SelectAllPagedAsync(int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_VEntry_SelectAllPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			VEntries list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class VEntry</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class VEntry in the form of an object of class VEntries</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static VEntries SelectByFieldPaged(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteReader("gsp_VEntry_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			VEntries list = PopulateObjectsFromReader(dr, dh);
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
		/// <param name="field" type="string">Field of the class VEntry</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="fieldValue2" type="object">Value for the field specified.</param>
		/// <param name="typeOperation" type="TypeOperation">Operator that is used if fieldValue2=null or fieldValue2="".</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class VEntry in the form of an object of class VEntries</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<VEntries> SelectByFieldPagedAsync(string field, object fieldValue, object? fieldValue2, TypeOperation typeOperation, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteReaderAsync("gsp_VEntry_SelectByFieldPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			VEntries list = PopulateObjectsFromReader(dr, dh);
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
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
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
			
			var executionResult = dh.ExecuteScalar("gsp_VEntry_SelectAllCount");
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
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_VEntry_SelectAllCount");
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
		/// <param name="field" type="VEntryFields">Field of the class VEntry</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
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
			
			var executionResult = dh.ExecuteScalar("gsp_VEntry_ExistsByField");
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
		/// <param name="field" type="VEntryFields">Field of the class VEntry</param>
		/// <param name="fieldValue" type="object">Value for the field specified.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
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
			

			var executionResult = await dh.ExecuteScalarAsync("gsp_VEntry_ExistsByField");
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
		/// <param name="pk" type="VEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static bool Exists(VEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = dh.ExecuteScalar("gsp_VEntry_ExistsByPrimaryKey");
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
		/// <param name="pk" type="VEntryPrimaryKey">Primary Key information based on which data is to be fetched.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>True if succeeded</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<bool> ExistsAsync(VEntryPrimaryKey pk, DatabaseHelper? databaseHelper = null)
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
			
			var executionResult = await dh.ExecuteScalarAsync("gsp_VEntry_ExistsByPrimaryKey");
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
		/// <param name="obj" type="VEntry">Object of VEntry to populate</param>
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static void PopulateObjectFromReader(VEntryBase obj,IDataReader rdr) 
		{

			obj.Key = rdr.GetGuid(rdr.GetOrdinal(VEntryFields.Key));
			obj.TIdentityUserId = rdr.GetGuid(rdr.GetOrdinal(VEntryFields.TIdentityUserId));
			if (!rdr.IsDBNull(rdr.GetOrdinal(VEntryFields.Name)))
			{
				obj.Name = rdr.GetString(rdr.GetOrdinal(VEntryFields.Name));
			}
			
			obj.Type = rdr.GetString(rdr.GetOrdinal(VEntryFields.Type));
			if (!rdr.IsDBNull(rdr.GetOrdinal(VEntryFields.TOfficialTournamentToGameTypeKey)))
			{
				obj.TOfficialTournamentToGameTypeKey = rdr.GetGuid(rdr.GetOrdinal(VEntryFields.TOfficialTournamentToGameTypeKey));
			}
			
			if (!rdr.IsDBNull(rdr.GetOrdinal(VEntryFields.TGroupToTournamentKey)))
			{
				obj.TGroupToTournamentKey = rdr.GetGuid(rdr.GetOrdinal(VEntryFields.TGroupToTournamentKey));
			}
			
			if (!rdr.IsDBNull(rdr.GetOrdinal(VEntryFields.TBracketKey)))
			{
				obj.TBracketKey = rdr.GetGuid(rdr.GetOrdinal(VEntryFields.TBracketKey));
			}
			
			if (!rdr.IsDBNull(rdr.GetOrdinal(VEntryFields.TTeamKey)))
			{
				obj.TTeamKey = rdr.GetGuid(rdr.GetOrdinal(VEntryFields.TTeamKey));
			}
			
			obj.DateTimeEntered = rdr.GetDateTime(rdr.GetOrdinal(VEntryFields.DateTimeEntered));
			if (!rdr.IsDBNull(rdr.GetOrdinal(VEntryFields.DateTimeUpdated)))
			{
				obj.DateTimeUpdated = rdr.GetDateTime(rdr.GetOrdinal(VEntryFields.DateTimeUpdated));
			}
			
			obj.TStamp = rdr.GetDateTime(rdr.GetOrdinal(VEntryFields.TStamp));
			obj.DateCreated = rdr.GetDateTime(rdr.GetOrdinal(VEntryFields.DateCreated));
			obj.CreatedBy = rdr.GetString(rdr.GetOrdinal(VEntryFields.CreatedBy));
			if (!rdr.IsDBNull(rdr.GetOrdinal(VEntryFields.LastUpdatedBy)))
			{
				obj.LastUpdatedBy = rdr.GetString(rdr.GetOrdinal(VEntryFields.LastUpdatedBy));
			}
			
			obj.Source = rdr.GetString(rdr.GetOrdinal(VEntryFields.Source));

		}

		/// <summary>
		/// Populates the fields for multiple objects from the columns found in an open reader.
		/// </summary>
		///
		/// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>Object of VEntries</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static VEntries PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper? databaseHelper)
		{
			VEntries list = new VEntries();
			
			while (rdr.Read())
			{
				VEntry obj = new VEntry(databaseHelper);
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
		/// <returns>Object of VEntries</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// DLGenerator			01-09-2025 6:35:25 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		internal static VEntries PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper) 
		{

			VEntries list = new VEntries();
			
            if (rdr.Read())
			{
				VEntry obj = new VEntry(databaseHelper);
				PopulateObjectFromReader(obj, rdr);
				list.Add(obj);
				while (rdr.Read())
				{
					obj = new VEntry(databaseHelper);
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

	
	#endregion

	}
}
