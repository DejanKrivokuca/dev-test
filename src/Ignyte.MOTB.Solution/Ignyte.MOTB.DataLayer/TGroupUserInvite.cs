//
// Class	:	TGroupUserInvite.cs
// Author	:  	Dejan Krivokuca
// Date		:	01-21-2025 11:35:00 AM
//

using System;
namespace Ignyte.MOTB.DataLayer
{
    
    /// <summary>
    /// Data access class for the "TGroupUserInvite" table.
    /// </summary>
    [Serializable]
    public class TGroupUserInvite : TGroupUserInviteBase
    {
    
        #region Class Level Variables

        #endregion
        
        #region Constants
        
        #endregion

        #region Constructors / Destructors 
        
        public TGroupUserInvite() : base()
        {
        }
    
    public TGroupUserInvite(DatabaseHelper? databaseHelper) : base(databaseHelper)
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
        /// <returns>List of object of class TGroupUserInvite in the form of an object of class TGroupUserInvites</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		01-21-2025 08:00:00 PM			    Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupUserInvites SelectByPredict(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            
            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);
            
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
            
            var executionResult = dh.ExecuteReader("usp_TGroupUserInvite_SelectByPredict_WithGrouping");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;	
            TGroupUserInvites list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TGroupUserInvite in the form of an object of class TGroupUserInvites</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		01-21-2025 08:00:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupUserInvites> SelectByPredictAsync(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;
            
            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict",predict);
            
            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);
            
            var executionResult = await dh.ExecuteReaderAsync("usp_TGroupUserInvite_SelectByPredict_WithGrouping");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupUserInvites list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TGroupUserInvite in the form of an object of class TGroupUserInvites</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		01-21-2025 08:00:00 PM			Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TGroupUserInvites SelectByPredictPaged(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
            
            var executionResult = dh.ExecuteReader("usp_TGroupUserInvite_SelectByPredictPaged_WithGrouping");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupUserInvites list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TGroupUserInvite in the form of an object of class TGroupUserInvites</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		01-21-2025 08:00:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TGroupUserInvites> SelectByPredictPagedAsync(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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
            
            var executionResult = await dh.ExecuteReaderAsync("usp_TGroupUserInvite_SelectByPredictPaged_WithGrouping");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TGroupUserInvites list = PopulateObjectsFromReader(dr, dh);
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
        /// Dejan Krivokuca		01-21-2025 08:00:00 PM				Created function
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
            
            var executionResult = dh.ExecuteScalar("usp_TGroupUserInvite_SelectAllCountByPredict_WithGrouping");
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
        /// Dejan Krivokuca		01-21-2025 08:00:00 PM				Created function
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
            
            var executionResult = await dh.ExecuteScalarAsync("usp_TGroupUserInvite_SelectAllCountByPredict_WithGrouping");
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
        /// <param name="field" type="string">Field of the class TGroupUserInvite</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		01-21-2025 08:00:00 PM				Created function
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
            
            var executionResult = dh.ExecuteScalar("usp_TGroupUserInvite_SelectAllCountByField_WithGrouping");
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
        /// <param name="field" type="string">Field of the class TGroupUserInvite</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// 
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Dejan Krivokuca		01-21-2025 08:00:00 PM				Created function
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
            
            var executionResult = await dh.ExecuteScalarAsync("usp_TGroupUserInvite_SelectAllCountByField_WithGrouping");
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

