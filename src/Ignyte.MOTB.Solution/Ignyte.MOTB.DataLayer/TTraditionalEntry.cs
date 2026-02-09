//
// Class	:	TTraditionalEntry.cs
// Author	:  	Dejan Krivokuca
// Date		:	01-08-2025 10:35:00 AM
//

using System;
namespace Ignyte.MOTB.DataLayer
{
    
    /// <summary>
    /// Data access class for the "TTraditionalEntry" table.
    /// </summary>
    [Serializable]
    public class TTraditionalEntry : TTraditionalEntryBase
    {
    
        #region Class Level Variables

        #endregion
        
        #region Constants
        
        #endregion

        #region Constructors / Destructors 
        
        public TTraditionalEntry() : base()
        {
        }
    
    public TTraditionalEntry(DatabaseHelper? databaseHelper) : base(databaseHelper)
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
        /// <returns>List of object of class TTraditionalEntry in the form of an object of class TTraditionalEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		10-02-2024 7:50:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TTraditionalEntries SelectByPredict(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            
            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);
            
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
            
            var executionResult = dh.ExecuteReader("usp_TTraditionalEntry_SelectByPredict");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;	
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TTraditionalEntry in the form of an object of class TTraditionalEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		10-02-2024 7:50:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TTraditionalEntries> SelectByPredictAsync(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            
            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict",predict);
            
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
            
            var executionResult = await dh.ExecuteReaderAsync("usp_TTraditionalEntry_SelectByPredict");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TTraditionalEntry in the form of an object of class TTraditionalEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		10-02-2024 7:45:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TTraditionalEntries SelectByPredictPaged(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
            
            var executionResult = dh.ExecuteReader("usp_TTraditionalEntry_SelectByPredictPaged");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TTraditionalEntry in the form of an object of class TTraditionalEntries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			09-25-2024 6:54:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TTraditionalEntries> SelectByPredictPagedAsync(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
            
            var executionResult = await dh.ExecuteReaderAsync("usp_TTraditionalEntry_SelectByPredictPaged");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TTraditionalEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// Dejan Krivokuca			10-02-2024 7:20:00 PM				Created function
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
            
            var executionResult = dh.ExecuteScalar("usp_TTraditionalEntry_SelectAllCountByPredict");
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
        /// Dejan Krivokuca		10-02-2024 7:20:00 PM				Created function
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
            
            var executionResult = await dh.ExecuteScalarAsync("usp_TTraditionalEntry_SelectAllCountByPredict");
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
        /// <param name="field" type="string">Field of the class TTraditionalEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca			10-02-2024 6:20:00 PM				Created function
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
            
            var executionResult = dh.ExecuteScalar("usp_TTraditionalEntry_SelectAllCountByField");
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
        /// <param name="field" type="string">Field of the class TTraditionalEntry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// 
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		10-02-2024 6:20:00 PM				Created function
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
            
            var executionResult = await dh.ExecuteScalarAsync("usp_TTraditionalEntry_SelectAllCountByField");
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
        /// This method will return winning teams for selected traditional entry
        /// </summary>
        /// <param name="traditionalEntryKey" type="Guid">Traditional entry key</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// 
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		08-13-2024 09:30:00 AM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        /// 
        public static List<(Guid WinnerTeamKey, string WinnerTeamName)> SelectWinnersForEntry(Guid traditionalEntryKey, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);

            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@TraditionalEntryKey", traditionalEntryKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var list = new List<(Guid WinnerTeamKey, string WinnerTeamName)>();

            var executionResult = dh.ExecuteReader("usp_TTraditionalEntry_GetWinnerTeamsUnique", System.Data.CommandType.StoredProcedure);
            var reader = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            var ordKey = reader.GetOrdinal("WinnerTeamKey");
            var ordName = reader.GetOrdinal("WinnerTeamName");

            wasExecutionSuccessful = executionResult.WasSuccessful;

            while (reader.Read())
            {
                var key = reader.GetGuid(ordKey);
                var name = reader.GetString(ordName);
                list.Add(new ValueTuple<Guid, string>(key, name));
            }

            reader.CloseAsync();
            dh.Dispose();
            return list;
        }


        /// <summary>
        /// This method will return winning teams for selected traditional entry
        /// </summary>
        /// <param name="traditionalEntryKey" type="Guid">Traditional entry key</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// 
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		08-13-2024 09:30:00 AM				Created function
        /// 
        /// </RevisionHistory>
        /// 
        /// </remarks>
        /// 
        public static async Task<List<(Guid WinnerTeamKey, string WinnerTeamName)>> SelectWinnersForEntryAsync(Guid traditionalEntryKey, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);

            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@TraditionalEntryKey", traditionalEntryKey);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var list = new List<(Guid WinnerTeamKey, string WinnerTeamName)>();

            var executionResult = await dh.ExecuteReaderAsync("usp_TTraditionalEntry_GetWinnerTeamsUnique", System.Data.CommandType.StoredProcedure);
            var reader = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            var ordKey = reader.GetOrdinal("WinnerTeamKey");
            var ordName = reader.GetOrdinal("WinnerTeamName");

            wasExecutionSuccessful = executionResult.WasSuccessful;

            while (await reader.ReadAsync())
            {
                var key = reader.GetGuid(ordKey);
                var name = reader.GetString(ordName);
                list.Add(new ValueTuple<Guid, string>(key, name));
            }

            await reader.CloseAsync();
            dh.Dispose();
            return list;
        }

        /// <summary>
        /// This method will return the final pick (winner of highest round game) for the selected traditional entry
        /// </summary>
        /// <param name="traditionalEntryKey" type="Guid">Traditional entry key</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>List of team key and name tuples</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Claude				02-09-2026 09:00:00 AM				Created function
        ///
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static List<(Guid TeamKey, string TeamName)> SelectFinalPickForEntry(Guid traditionalEntryKey, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;

            dh.AddParameter("@TraditionalEntryKey", traditionalEntryKey);
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var list = new List<(Guid TeamKey, string TeamName)>();

            var executionResult = dh.ExecuteReader("usp_TTraditionalEntry_GetFinalPick", System.Data.CommandType.StoredProcedure);
            var reader = executionResult.Result!;
            var ordKey = reader.GetOrdinal("TeamKey");
            var ordName = reader.GetOrdinal("TeamName");

            while (reader.Read())
            {
                var key = reader.GetGuid(ordKey);
                var name = reader.GetString(ordName);
                list.Add(new ValueTuple<Guid, string>(key, name));
            }

            reader.Close();
            dh.Dispose();
            return list;
        }

        #endregion

        #region Methods (Private)

        #endregion

    }
    
}

