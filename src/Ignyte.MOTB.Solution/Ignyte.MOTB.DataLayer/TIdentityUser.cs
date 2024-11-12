//
// Class	:	TIdentityUser.cs
// Author	:  	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
// Date		:	8/12/2024 2:32:25 PM
//

namespace Ignyte.MOTB.DataLayer
{

    /// <summary>
    /// Data access class for the "TIdentityUser" table.
    /// </summary>
    [Serializable]
    public class TIdentityUser : TIdentityUserBase
    {

        #region Class Level Variables

        #endregion

        #region Constants

        #endregion

        #region Constructors / Destructors 

        public TIdentityUser() : base()
        {
        }

        public TIdentityUser(DatabaseHelper? databaseHelper) : base(databaseHelper)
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
        /// <returns>List of object of class TIdentityUser in the form of an object of class TIdentityUsers</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Matvei Riabikov		10-21-2024 10:30:00 AM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TIdentityUsers SelectByPredict(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var executionResult = dh.ExecuteReader("usp_TIdentityUser_SelectByPredict");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TIdentityUser in the form of an object of class TIdentityUsers</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Matvei Riabikov		10-21-2024 10:30:00 AM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TIdentityUsers> SelectByPredictAsync(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var executionResult = await dh.ExecuteReaderAsync("usp_TIdentityUser_SelectByPredict");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>List of object of class TIdentityUser in the form of an object of class TIdentityUsers</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// Matvei Riabikov		10-21-2024 10:30:00 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TIdentityUsers SelectByPredictPaged(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            var executionResult = dh.ExecuteReader("usp_TIdentityUser_SelectByPredictPaged");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TIdentityUser in the form of an object of class TIdentityUsers</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Matvei Riabikov		10-21-2024 10:30:00 AM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TIdentityUsers> SelectByPredictPagedAsync(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            var executionResult = await dh.ExecuteReaderAsync("usp_TIdentityUser_SelectByPredictPaged");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TIdentityUsers list = PopulateObjectsFromReader(dr, dh);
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
        /// Matvei Riabikov		10-21-2024 10:30:00 AM				Created function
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

            var executionResult = dh.ExecuteScalar("usp_TIdentityUser_SelectAllCountByPredict");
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
        /// Matvei Riabikov		10-21-2024 10:30:00 AM				Created function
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

            var executionResult = await dh.ExecuteScalarAsync("usp_TIdentityUser_SelectAllCountByPredict");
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
        /// <param name="field" type="string">Field of the class TIdentityUser</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Matvei Riabikov		10-21-2024 10:30:00 AM				Created function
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

            var executionResult = dh.ExecuteScalar("usp_TIdentityUser_SelectAllCountByField");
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
        /// <param name="field" type="string">Field of the class TIdentityUser</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// 
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Matvei Riabikov		10-21-2024 10:30:00 AM				Created function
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

            var executionResult = await dh.ExecuteScalarAsync("usp_TIdentityUser_SelectAllCountByField");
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
