//
// Class	:	TTournament.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.14.3)
// Date		:	13/08/2025 14:14:54
//

using System.Text.Json.Serialization;
using Ignyte.MOTB.DataAccess.TournamentGameScores;
using Ignyte.MOTB.DataAccess.TournamentLeaderboardUsers;
namespace Ignyte.MOTB.DataLayer
{
    /// <summary>
    /// Data access class for the "TTournament" table.
    /// </summary>
    [Serializable]
    public class TTournament : TTournamentBase
    {

        #region Class Level Variables

        #endregion

        #region Constants

        #endregion

        #region Constructors / Destructors 

        public TTournament() : base()
        {
        }

        public TTournament(DatabaseHelper? databaseHelper) : base(databaseHelper)
        {
        }

        #endregion

        #region Properties

        [JsonIgnore]
        public bool IsStarted => DateTime.Now > DateTimeStart && (DateTimeEnd == null || DateTimeEnd > DateTime.Now);

        [JsonIgnore]
        public bool IsFinished => DateTimeEnd != null && DateTime.Now > DateTimeEnd;

        /// <summary>
        /// Gets a value indicating whether entry CRUD operations are currently allowed.
        /// Returns true when the current time is within the entry window (between EntryStartDateTime
        /// and EntryEndDateTime).
        /// </summary>
        [JsonIgnore]
        public bool IsEntryCRUDAllowed =>
                    EntryStartDateTime <= DateTime.Now &&
                    EntryEndDateTime >= DateTime.Now;

        #endregion

        #region Methods (Public)

        /// <summary>
        /// This method will get row(s) from the database using the value of the field specified
        /// </summary>
        ///
        /// <param name="predict" type="string">Predict value used after WHERE in SELECT</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of object of class TTournament in the form of an object of class TTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		10-23-2024 01:05:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TTournaments SelectByPredict(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var executionResult = dh.ExecuteReader("usp_TTournament_SelectByPredict");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTournaments list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TTournament in the form of an object of class TTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		10-23-2024 01:05:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TTournaments> SelectByPredictAsync(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var executionResult = await dh.ExecuteReaderAsync("usp_TTournament_SelectByPredict");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTournaments list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>List of object of class TTournament in the form of an object of class TTournaments</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-23-2024 01:05:00 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TTournaments SelectByPredictPaged(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            var executionResult = dh.ExecuteReader("usp_TTournament_SelectByPredictPaged");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTournaments list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TTournament in the form of an object of class TTournaments</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		10-23-2024 01:05:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TTournaments> SelectByPredictPagedAsync(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            var executionResult = await dh.ExecuteReaderAsync("usp_TTournament_SelectByPredictPaged");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTournaments list = PopulateObjectsFromReader(dr, dh);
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
        /// Dejan Krivokuca		10-23-2024 01:05:00 PM				Created function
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

            var executionResult = dh.ExecuteScalar("usp_TTournament_SelectAllCountByPredict");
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
        /// Dejan Krivokuca		10-23-2024 01:05:00 PM				Created function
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

            var executionResult = await dh.ExecuteScalarAsync("usp_TTournament_SelectAllCountByPredict");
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
        /// <param name="field" type="string">Field of the class TTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-23-2024 01:05:00 PM				Created function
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

            var executionResult = dh.ExecuteScalar("usp_TTournament_SelectAllCountByField");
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
        /// <param name="field" type="string">Field of the class TTournament</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// 
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
		/// Author				Date			                    Description
        /// Dejan Krivokuca		10-23-2024 01:05:00 PM				Created function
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

            var executionResult = await dh.ExecuteScalarAsync("usp_TTournament_SelectAllCountByField");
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

        public static List<TournamentLeaderboardUserDTO> TournamentLeaderbordUserStatistic(Guid tournamentKey, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@tournamentKey", tournamentKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var executionResult = dh.ExecuteReader("usp_TTournament_Leadearboard");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            List<TournamentLeaderboardUserDTO> result = new List<TournamentLeaderboardUserDTO>();
            while (dr.Read())
            {
                TournamentLeaderboardUserDTO obj = new TournamentLeaderboardUserDTO();
                var totalPoints = dr.GetInt32(dr.GetOrdinal("TotalPoints"));
                var username = dr.GetString(dr.GetOrdinal("Username"));
                var tIdentityUserId = dr.GetGuid(dr.GetOrdinal("TIdentityUserId"));
                var tournamentId = dr.GetGuid(dr.GetOrdinal("tournamentKey"));

                obj.TIdentityUserId = tIdentityUserId;
                obj.Username = username;
                obj.TotalPoints = totalPoints;
                obj.TournamentKey = tournamentId;

                result.Add(obj);
            }

            dr.Close();
            dh.Dispose();
            return result;
        }

        public static List<TournamentGameScoreDTO> TournamentGameScoreStatistic(Guid tournamentKey, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@tournamentKey", tournamentKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var executionResult = dh.ExecuteReader("usp_TTournament_GameScores");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            List<TournamentGameScoreDTO> result = new List<TournamentGameScoreDTO>();
            while (dr.Read())
            {
                TournamentGameScoreDTO obj = new TournamentGameScoreDTO();
                var key = dr.GetGuid(dr.GetOrdinal("Key"));
                var team1Name = dr.GetString(dr.GetOrdinal("Team1Name"));
                var team2Name = dr.GetString(dr.GetOrdinal("Team2Name"));
                var team1Score = dr.GetInt32(dr.GetOrdinal("Team1Score"));
                var team2Score = dr.GetInt32(dr.GetOrdinal("Team2Score"));
                var tournamentId = dr.GetGuid(dr.GetOrdinal("tournamentKey"));
                var tournamentName = dr.GetString(dr.GetOrdinal("TournamentName"));
                var dateLastUpdated = dr.GetDateTime(dr.GetOrdinal("DateLastUpdated"));

                obj.Key = key;
                obj.Team1Name = team1Name;
                obj.Team2Name = team2Name;
                obj.Team1Score = team1Score;
                obj.Team2Score = team2Score;
                obj.TournamentKey = tournamentId;
                obj.TournamentName = tournamentName;
                obj.DateLastUpdated = dateLastUpdated;

                result.Add(obj);
            }

            dr.Close();
            dh.Dispose();
            return result;
        }

        #endregion

        #region Methods (Private)

        #endregion

    }

}
