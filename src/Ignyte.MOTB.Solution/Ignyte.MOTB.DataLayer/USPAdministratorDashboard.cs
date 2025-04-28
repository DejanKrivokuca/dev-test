//
// Class	:	StoredProcedure.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.14.3)
// Date		:	2025-04-25 17:28:07
//

using System.Data;
using System.Data.Common;

namespace Ignyte.MOTB.DataLayer;

/// <summary>
/// Stored Procedure class
/// </summary>
public class USPAdministratorDashboard : USPAdministratorDashboardBase
{
    #region Class Level Variables


    #endregion

    #region Constants

    #endregion

    #region Constructors/Destructors

    public USPAdministratorDashboard(DatabaseHelper? databaseHelper) : base(databaseHelper)
    {
    }

    #endregion

    #region Properties

    #endregion

    #region Methods (Public)


    /// <summary>
    /// This method will execute the usp_Administrator_Dashboard stored procedure
    /// </summary>
    /// <param name="databaseHelper"></param>
    /// <returns>DataReader</returns>
    /// 
    /// <remarks>
    /// 
    /// <RevisionHistory>
    /// Author				Date			                    Description
    /// DLGenerator			2025-04-25 17:28:07				Created function
    /// 
    /// </RevisionHistory>
    /// 
    /// </remarks>
    /// 
    public static USPAdministratorDashboards GetAdministratorDashboardData(DatabaseHelper? databaseHelper = null)
    {
        DbDataReader? dr = null;
        var dh = new DatabaseHelper(databaseHelper);
        dh.CommandTimeOut = CommandTimeOut;

        var wasExecutionSuccessful = false;

        // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
        dh.AddParameter("@dlgErrorCode", -1, ParameterDirection.Output);

        var executionResult = dh.ExecuteReader("usp_Administrator_Dashboard");
        dr = executionResult.Result!;
        wasExecutionSuccessful = executionResult.WasSuccessful;
        var results = PopulateObjectsFromReader(dr, dh);
        dr.Close();
        dh.Dispose();
        //dh.Dispose();
        return results;
    }

    /// <summary>
    /// This method will asynchronously execute the usp_Administrator_Dashboard stored procedure
    /// </summary>
    /// <param name="databaseHelper"></param>
    /// <returns>DataReader</returns>
    /// 
    /// <remarks>
    /// 
    /// <RevisionHistory>
    /// Author				Date			                    Description
    /// DLGenerator			2025-04-25 17:28:07				Created function
    /// 
    /// </RevisionHistory>
    /// 
    /// </remarks>
    /// 
    public static async Task<USPAdministratorDashboards> GetAdministratorDashboardDataAsync( DatabaseHelper? databaseHelper = null)
    {
        DbDataReader? dr = null;
        var dh = new DatabaseHelper(databaseHelper);

        // The parameter '@dlgErrorCode' will contain the status after execution of the stored procedure.
        dh.AddParameter("@dlgErrorCode", -1, ParameterDirection.Output);

        var wasExecutionSuccessful = false;
        var executionResult = await dh.ExecuteReaderAsync("usp_Administrator_Dashboard");
        dr = executionResult.Result!;
        wasExecutionSuccessful = executionResult.WasSuccessful;
        var results = PopulateObjectsFromReader(dr, dh);
        dr.Close();
        dh.Dispose();
        //dh.Dispose();
        return results;
    }

    #endregion

    #region Methods (Private)

    #endregion
}