//
// Class	:	VEntry.cs
// Author	:  	DEjan Krivokuca
// Date		:	01-09-2025 06:40:00 PM
//

using System;
namespace Ignyte.MOTB.DataLayer
{
    
    /// <summary>
    /// Data access class for the "VEntry" table.
    /// </summary>
    [Serializable]
    public class VEntry : VEntryBase
    {
    
        #region Class Level Variables

        #endregion
        
        #region Constants
        
        #endregion

        #region Constructors / Destructors 
        
        public VEntry() : base()
        {
        }
    
    public VEntry(DatabaseHelper? databaseHelper) : base(databaseHelper)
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
        /// <returns>List of object of class VEntry in the form of an object of class VEntries</returns>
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
        public static VEntries SelectByPredict(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            
            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);
            
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
            
            var executionResult = dh.ExecuteReader("usp_VEntry_SelectByPredict");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;	
            VEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class VEntry in the form of an object of class VEntries</returns>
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
        public static async Task<VEntries> SelectByPredictAsync(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            
            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict",predict);
            
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
            
            var executionResult = await dh.ExecuteReaderAsync("usp_VEntry_SelectByPredict");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            VEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class VEntry in the form of an object of class VEntries</returns>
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
        public static VEntries SelectByPredictPaged(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
            
            var executionResult = dh.ExecuteReader("usp_VEntry_SelectByPredictPaged");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            VEntries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class VEntry in the form of an object of class VEntries</returns>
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
        public static async Task<VEntries> SelectByPredictPagedAsync(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
            
            var executionResult = await dh.ExecuteReaderAsync("usp_VEntry_SelectByPredictPaged");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            VEntries list = PopulateObjectsFromReader(dr, dh);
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
            
            var executionResult = dh.ExecuteScalar("usp_VEntry_SelectAllCountByPredict");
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
            
            var executionResult = await dh.ExecuteScalarAsync("usp_VEntry_SelectAllCountByPredict");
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
        /// <param name="field" type="string">Field of the class VEntry</param>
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
            
            var executionResult = dh.ExecuteScalar("usp_VEntry_SelectAllCountByField");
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
        /// <param name="field" type="string">Field of the class VEntry</param>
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
            
            var executionResult = await dh.ExecuteScalarAsync("usp_VEntry_SelectAllCountByField");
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
        #endregion
        
        #region Methods (Private)

        #endregion

    }
    
}

