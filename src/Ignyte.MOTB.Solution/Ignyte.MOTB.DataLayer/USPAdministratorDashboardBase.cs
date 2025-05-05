//
// Class	:	USPAdministratorDashboardBase.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.14.3)
// Date		:	2025-04-25 17:28:07
//

using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Xml.Serialization;
using System.Collections;
using System.Data.Common;
using System.IO;
using System.Xml;
using System.Threading.Tasks;

namespace Ignyte.MOTB.DataLayer
{

    /// <summary>
    /// Class for the properties of the object
    /// </summary>
    public partial class USPAdministratorDashboardFields
    {

        public const string ActiveUsers = "ActiveUsers";
        public const string OnlineUsers = "OnlineUsers";
        public const string PublicGroupCount = "PublicGroupCount";
        public const string PrivateGroupCount = "PrivateGroupCount";
        public const string GroupsPayingFor = "GroupsPayingFor";
        public const string TotalPrices = "TotalPrices";
        public const string MonthlyRevenue = "MonthlyRevenue";
        public const string YearlyRevenue = "YearlyRevenue";
        public const string TotalRevenue = "TotalRevenue";

    }

    /// <summary>
    /// Data access class for the "usp_Administrator_Dashboard" stored procedure.
    /// </summary>
    [Serializable]
    public class USPAdministratorDashboardBase
    {
        
        #region Class Level Variables
        
        private DatabaseHelper? _databaseHelper = null;

        private int? _activeUsers = 0;
        private int? _onlineUsers = 0;
        private int? _publicGroupCount = 0;
        private int? _privateGroupCount = 0;
        private int? _groupsPayingFor = 0;

        private decimal? _totalPrices = 0;
        private decimal? _monthlyRevenue = 0;
        private decimal? _yearlyRevenue = 0;
        private decimal? _totalRevenue = 0;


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
        public USPAdministratorDashboardBase(DatabaseHelper databaseHelper = null) {
                _databaseHelper = databaseHelper;
          }
        #endregion


        #region Properties
        
        public int? ActiveUsers
        {
            get => _activeUsers;
            set => _activeUsers = value;
        }
        public int? OnlineUsers
        {
            get => _onlineUsers;
            set => _onlineUsers = value;
        }
        public int? PublicGroupCount
        {
            get => _publicGroupCount;
            set => _publicGroupCount = value;
        }
        public int? PrivateGroupCount
        {
            get => _privateGroupCount;
            set => _privateGroupCount = value;
        }
        public int? GroupsPayingFor
        {
            get => _groupsPayingFor;
            set => _groupsPayingFor = value;
        }
        public decimal? TotalPrices
        {
            get => _totalPrices;
            set => _totalPrices = value;
        }
        public decimal? MonthlyRevenue
        {
            get => _monthlyRevenue;
            set => _monthlyRevenue = value;
        }
        public decimal? YearlyRevenue
        {
            get => _yearlyRevenue;
            set => _yearlyRevenue = value;
        }

        public decimal? TotalRevenue
        {
            get => _totalRevenue;
            set => _totalRevenue = value;
        }

        #endregion

        /// <summary>
        /// Populates the fields of a single objects from the columns found in an open reader.
        /// </summary>
        /// <param name="obj" type="usp_Administrator_DashboardResult">Object of usp_Administrator_DashboardResult to populate</param>
        /// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			04-25-2025 5:28:07 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static void PopulateObjectFromReader(USPAdministratorDashboardBase obj,IDataReader rdr) 
        {
            obj.ActiveUsers = rdr[USPAdministratorDashboardFields.ActiveUsers] != DBNull.Value ? Convert.ToInt32(rdr[USPAdministratorDashboardFields.ActiveUsers]) : null;
            obj.OnlineUsers = rdr[USPAdministratorDashboardFields.OnlineUsers] != DBNull.Value ? Convert.ToInt32(rdr[USPAdministratorDashboardFields.OnlineUsers]) : null;
            obj.PublicGroupCount = rdr[USPAdministratorDashboardFields.PublicGroupCount] != DBNull.Value ? Convert.ToInt32(rdr[USPAdministratorDashboardFields.PublicGroupCount]) : null;
            obj.PrivateGroupCount = rdr[USPAdministratorDashboardFields.PrivateGroupCount] != DBNull.Value ? Convert.ToInt32(rdr[USPAdministratorDashboardFields.PrivateGroupCount]) : null;
            obj.GroupsPayingFor = rdr[USPAdministratorDashboardFields.GroupsPayingFor] != DBNull.Value ? Convert.ToInt32(rdr[USPAdministratorDashboardFields.GroupsPayingFor]) : null;
            obj.TotalPrices = rdr[USPAdministratorDashboardFields.TotalPrices] != DBNull.Value ? Convert.ToDecimal(rdr[USPAdministratorDashboardFields.TotalPrices]) : null;
            obj.MonthlyRevenue = rdr[USPAdministratorDashboardFields.MonthlyRevenue] != DBNull.Value ? Convert.ToDecimal(rdr[USPAdministratorDashboardFields.MonthlyRevenue]) : null;
            obj.YearlyRevenue = rdr[USPAdministratorDashboardFields.YearlyRevenue] != DBNull.Value ? Convert.ToDecimal(rdr[USPAdministratorDashboardFields.YearlyRevenue]) : null;
            obj.TotalRevenue = rdr[USPAdministratorDashboardFields.TotalRevenue] != DBNull.Value ? Convert.ToDecimal(rdr[USPAdministratorDashboardFields.TotalRevenue]) : null;
        }

        /// <summary>
        /// Populates the fields for multiple objects from the columns found in an open reader.
        /// </summary>
        ///
        /// <param name="rdr" type="IDataReader">An object that implements the IDataReader interface</param>
        /// <param name="databaseHelper" type="DatabaseHelper">if needed DatabaseHelper object to use</param>
        ///
        /// <returns>Object of usp_Administrator_Dashboard</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			04-25-2025 5:28:07 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static USPAdministratorDashboards PopulateObjectsFromReader(IDataReader rdr, DatabaseHelper databaseHelper)
        {
            USPAdministratorDashboards list = new USPAdministratorDashboards();
            
            while (rdr.Read())
            {
                USPAdministratorDashboard obj = new USPAdministratorDashboard(databaseHelper);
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
        /// <returns>Object of usp_Administrator_Dashboard</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			04-25-2025 5:28:07 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public static USPAdministratorDashboards PopulateObjectsFromReaderWithCheckingReader(IDataReader rdr, DatabaseHelper databaseHelper) 
        {
            USPAdministratorDashboards list = new USPAdministratorDashboards();
            
            if (rdr.Read())
            {
                USPAdministratorDashboard obj = new USPAdministratorDashboard(databaseHelper);
                PopulateObjectFromReader(obj, rdr);
                list.Add(obj);
                while (rdr.Read())
                {
                    obj = new USPAdministratorDashboard(databaseHelper);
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
    }
}
