//
// Class	:	TConference.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.0.9)
// Date		:	2026-02-24 00:00:00
//

using System;
namespace Ignyte.MOTB.DataLayer
{

	/// <summary>
	/// Data access class for the "TConference" table.
	/// </summary>
	[Serializable]
	public class TConference : TConferenceBase
	{

		#region Class Level Variables

		#endregion

		#region Constants

		#endregion

		#region Constructors / Destructors

		public TConference() : base()
		{
		}

    	public TConference(DatabaseHelper? databaseHelper) : base(databaseHelper)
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
		/// <returns>List of object of class TConference in the form of an object of class TConferences</returns>
		///
		public static TConferences SelectByPredict(string predict, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;

			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Predict", predict);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

			var executionResult = dh.ExecuteReader("usp_TConference_SelectByPredict");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TConferences list = PopulateObjectsFromReader(dr, dh);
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
		/// <returns>List of object of class TConference in the form of an object of class TConferences</returns>
		///
		public static async Task<TConferences> SelectByPredictAsync(string predict, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;

			// Pass the specified field and its value to the stored procedure.
			dh.AddParameter("@Predict",predict);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

			var executionResult = await dh.ExecuteReaderAsync("usp_TConference_SelectByPredict");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TConferences list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;

		}

		/// <summary>
		/// This method will return a list of objects representing the specified number of entries from the specified record number in the table
		/// using the value of the field specified
		/// </summary>
		public static TConferences SelectByPredictPaged(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

			var executionResult = dh.ExecuteReader("usp_TConference_SelectByPredictPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TConferences list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;

		}

		/// <summary>
		/// This method will asynchronously return a list of objects representing the specified number of entries
		/// </summary>
		public static async Task<TConferences> SelectByPredictPagedAsync(string predict, int pageNumber, int pageSize, string orderByStatement = "", DatabaseHelper? databaseHelper = null)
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

			var executionResult = await dh.ExecuteReaderAsync("usp_TConference_SelectByPredictPaged");
			var dr = executionResult.Result!;
			wasExecutionSuccessful = executionResult.WasSuccessful;
			TConferences list = PopulateObjectsFromReader(dr, dh);
			dr.Close();
			dh.Dispose();
			return list;

		}

        /// <summary>
        /// This method will return a count all records in the table filtered by predict value.
        /// </summary>
        public static int SelectAllCountByPredict(string predict, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

			var executionResult = dh.ExecuteScalar("usp_TConference_SelectAllCountByPredict");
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
        /// This method will asynchronously return a count all records in the table filtered by predict value.
        /// </summary>
        public static async Task<int> SelectAllCountByPredictAsync(string predict, DatabaseHelper? databaseHelper = null)
		{
			DatabaseHelper dh = new DatabaseHelper(databaseHelper);
            dh.CommandTimeOut = CommandTimeOut;
			bool wasExecutionSuccessful = false;

            // Pass the specified field and its value to the stored procedure.
            dh.AddParameter("@Predict", predict);

			// The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
			dh.AddParameter("@dlgErrorCode", -1, System.Data.ParameterDirection.Output);

			var executionResult = await dh.ExecuteScalarAsync("usp_TConference_SelectAllCountByPredict");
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
