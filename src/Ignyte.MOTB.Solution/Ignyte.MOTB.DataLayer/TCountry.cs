//
// Class	:	TCountry.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.12.0)
// Date		:	12/11/2024 16:07:37
//

using System;
namespace Ignyte.MOTB.DataLayer
{
	
	/// <summary>
	/// Data access class for the "TCountry" table.
	/// </summary>
	[Serializable]
	public class TCountry : TCountryBase
	{
	
		#region Class Level Variables

		#endregion
		
		#region Constants
		
		#endregion

		#region Constructors / Destructors 
		
		public TCountry() : base()
		{
		}
    
    public TCountry(DatabaseHelper? databaseHelper) : base(databaseHelper)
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
        /// <returns>List of object of class TCountry in the form of an object of class TCountries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Igor Jecmenic		12-11-2024 5:00:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static TCountries SelectByPredict(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var executionResult = dh.ExecuteReader("usp_TCountry_SelectByPredict");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TCountry in the form of an object of class TCountries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Igor Jecmenic		12-11-2024 5:00:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TCountries> SelectByPredictAsync(string predict, DatabaseHelper? databaseHelper = null)
        {
            DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
            bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);

            // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
            dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

            var executionResult = await dh.ExecuteReaderAsync("usp_TCountry_SelectByPredict");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>List of object of class TCountry in the form of an object of class TCountries</returns>
		///
		/// <remarks>
		///
		/// <RevisionHistory>
		/// Author				Date			                    Description
		/// Igor Jecmenic		12-11-2024 5:00:00 PM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public static TCountries SelectByPredictPaged(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            var executionResult = dh.ExecuteReader("usp_TCountry_SelectByPredictPaged");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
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
        /// <returns>List of object of class TCountry in the form of an object of class TCountries</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			12-11-2024 5:00:00 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static async Task<TCountries> SelectByPredictPagedAsync(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

            var executionResult = await dh.ExecuteReaderAsync("usp_TCountry_SelectByPredictPaged");
            var dr = executionResult.Result!;
            wasExecutionSuccessful = executionResult.WasSuccessful;
            TCountries list = PopulateObjectsFromReader(dr, dh);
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
        /// Author				    Date			                    Description
        /// Igor Jecmenic			12-11-2024 5:00:00 PM				Created function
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

            var executionResult = dh.ExecuteScalar("usp_TCountry_SelectAllCountByPredict");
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
        /// Igor Jecmenic		12-11-2024 5:00:00 PM				Created function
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

            var executionResult = await dh.ExecuteScalarAsync("usp_TCountry_SelectAllCountByPredict");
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
        /// <param name="field" type="string">Field of the class TCountry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Igor Jecmenic		12-11-2024 5:00:00 PM				Created function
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

            var executionResult = dh.ExecuteScalar("usp_TCountry_SelectAllCountByField");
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
        /// <param name="field" type="string">Field of the class TCountry</param>
        /// <param name="fieldValue" type="object">Value for the field specified.</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        /// 
        /// <returns>count records</returns>
        /// 
        /// <remarks>
        /// 
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// Igor Jecmenic		12-11-2024 5:00:00 PM				Created function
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

            var executionResult = await dh.ExecuteScalarAsync("usp_TCountry_SelectAllCountByField");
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
