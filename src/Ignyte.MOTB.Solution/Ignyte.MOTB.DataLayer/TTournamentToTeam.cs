//
// Class	:	TTournamentToTeam.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.0.9)
// Date		:	2024-09-25 18:54:27
//

using System;
namespace Ignyte.MOTB.DataLayer
{
	
	/// <summary>
	/// Data access class for the "TTournamentToTeam" table.
	/// </summary>
	[Serializable]
	public class TTournamentToTeam : TTournamentToTeamBase
	{
	
		#region Class Level Variables

		#endregion
		
		#region Constants
		
		#endregion

		#region Constructors / Destructors 
		
		public TTournamentToTeam() : base()
		{
		}
    
    public TTournamentToTeam(DatabaseHelper? databaseHelper) : base(databaseHelper)
		{
		}

		#endregion

		#region Properties

		#endregion

		#region Methods (Public)

				/// <summary>
		/// This method will get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="predict" type="string">Predict value used after WHERE in SELECT</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TTournamentToTeam in the form of an object of class TTournamentToTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-21-2024 02:15:00 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTournamentToTeams SelectByPredict(string predict, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Predict", predict);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("usp_TTournamentToTeam_SelectByPredict");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;	
			TTournamentToTeams list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// This method will asynchronously get row(s) from the database using the value of the field specified
		/// </summary>
		///
		/// <param name="predict" type="string">Predict value used after WHERE in SELECT</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TTournamentToTeam in the form of an object of class TTournamentToTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-21-2024 02:15:00 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTournamentToTeams> SelectByPredictAsync(string predict, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Predict",predict);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("usp_TTournamentToTeam_SelectByPredict");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TTournamentToTeams list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;
			
		}

        /// <summary>
		/// This method will return a list of objects representing the specified number of entries from the specified record number in the table 
		/// using the value of the field specified
		/// </summary>
		///
		/// <param name="predict" type="string">Predict value used after WHERE in SELECT</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TTournamentToTeam in the form of an object of class TTournamentToTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-21-2024 02:15:00 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTournamentToTeams SelectByPredictPaged(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Predict", predict);
			dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteReader("usp_TTournamentToTeam_SelectByPredictPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TTournamentToTeams list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;
			
		}

		/// <summary>
		/// This method will asynchronously return a list of objects representing the specified number of entries from the specified record number in the table 
		/// using the value of the field specified
		/// </summary>
		///
		/// <param name="predict" type="string">Predict value used after WHERE in SELECT</param>
		/// <param name="orderByStatement" type="string">The field value to number.</param>
		/// <param name="pageSize" type="int">Number of records returned.</param>
		/// <param name="pageNumber" type="int">The page number returned.</param>
		/// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
		///
		/// <returns>List of object of class TTournamentToTeam in the form of an object of class TTournamentToTeams</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-21-2024 02:15:00 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static async Task<TTournamentToTeams> SelectByPredictPagedAsync(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Predict", predict);
			dh.AddParameter("@PageSize", pageSize);
            dh.AddParameter("@PageNumber", pageNumber);
			dh.AddParameter("@OrderByStatement", orderByStatement);
			
			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteReaderAsync("usp_TTournamentToTeam_SelectByPredictPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TTournamentToTeams list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;
			
		}

        /// <summary>
        /// This method will return a count all records in the table filtered by field value.
        /// </summary>
        /// <param name="predict" type="string">Predict value used after WHERE in SELECT</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-21-2024 02:15:00 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        /// 
        public static int SelectAllCountByPredict(string predict, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);			
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteScalar("usp_TTournamentToTeam_SelectAllCountByPredict");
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
        /// This method will asynchronously return a count all records in the table filtered by field value.
        /// </summary>
        /// <param name="predict" type="string">Predict value used after WHERE in SELECT</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// 
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-21-2024 02:15:00 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        /// 
        public static async Task<int> SelectAllCountByPredictAsync(string predict, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);			
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteScalarAsync("usp_TTournamentToTeam_SelectAllCountByPredict");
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
        /// This method will return a count all records in the table filtered by field value.
        /// </summary>
        /// <param name="field" type="string">Field of the class TTournamentToTeam</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-21-2024 02:15:00 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        /// 
        public static int SelectAllCountByField(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);			
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Field", field);
            dh.AddParameter("@Value", fieldValue);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = dh.ExecuteScalar("usp_TTournamentToTeam_SelectAllCountByField");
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
        /// This method will asynchronously return a count all records in the table filtered by field value.
        /// </summary>
        /// <param name="field" type="string">Field of the class TTournamentToTeam</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// 
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-21-2024 02:15:00 PM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        /// 
        public static async Task<int> SelectAllCountByFieldAsync(string field, object fieldValue, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);			
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;
			
            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Field", field);
            dh.AddParameter("@Value", fieldValue);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
			
			var executionResult = await dh.ExecuteScalarAsync("usp_TTournamentToTeam_SelectAllCountByField");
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
		/// Fetch tournament teams that are actually used in the master bracket's games.
		/// </summary>
		public static async Task<List<(Guid Key, Guid TTournamentKey, Guid TTeamKey, string TeamName, string TeamShortName, string? TeamIcon, int Seed, string Conference, string OverallRecord, string ConferenceRecord, int FantasyValue)>> SelectByMasterBracketAsync(Guid tournamentKey, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
			dh.CommandTimeOut = CommandTimeOut;

			dh.AddParameter("@TournamentKey", tournamentKey);
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

			var resultList = new List<(Guid Key, Guid TTournamentKey, Guid TTeamKey, string TeamName, string TeamShortName, string? TeamIcon, int Seed, string Conference, string OverallRecord, string ConferenceRecord, int FantasyValue)>();

			try
			{
				var executionResult = await dh.ExecuteReaderAsync(
					"usp_TTournamentToTeam_SelectByMasterBracket");
				var reader = executionResult.Result!;

				var ordKey = reader.GetOrdinal("Key");
				var ordTournamentKey = reader.GetOrdinal("TTournamentKey");
				var ordTeamKey = reader.GetOrdinal("TTeamKey");
				var ordTeamName = reader.GetOrdinal("TeamName");
				var ordTeamShortName = reader.GetOrdinal("TeamShortName");
				var ordTeamIcon = reader.GetOrdinal("TeamIcon");
				var ordSeed = reader.GetOrdinal("Seed");
				var ordConference = reader.GetOrdinal("Conference");
				var ordOverallRecord = reader.GetOrdinal("OverallRecord");
				var ordConferenceRecord = reader.GetOrdinal("ConferenceRecord");
				var ordFantasyValue = reader.GetOrdinal("FantasyValue");

				while (await reader.ReadAsync())
				{
					resultList.Add((
						reader.GetGuid(ordKey),
						reader.GetGuid(ordTournamentKey),
						reader.GetGuid(ordTeamKey),
						reader.GetString(ordTeamName),
						reader.GetString(ordTeamShortName),
						reader.IsDBNull(ordTeamIcon) ? null : reader.GetString(ordTeamIcon),
						reader.GetInt32(ordSeed),
						reader.IsDBNull(ordConference) ? "" : reader.GetString(ordConference),
						reader.IsDBNull(ordOverallRecord) ? "" : reader.GetString(ordOverallRecord),
						reader.IsDBNull(ordConferenceRecord) ? "" : reader.GetString(ordConferenceRecord),
						reader.GetInt32(ordFantasyValue)
					));
				}

				await reader.CloseAsync();
			}
			catch { throw; }
			finally { dh.Dispose(); }

			return resultList;
		}

		#endregion

		#region Methods (Private)

		#endregion

	}

}

