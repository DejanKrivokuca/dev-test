using Csla;

using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.AdministratorDashboards
{
    [Serializable]
    public partial class ReadOnlyAdministratorDashboardInfo : ReadOnlyBase<AdministratorDashboards.ReadOnlyAdministratorDashboardInfo>
    {
        public static readonly PropertyInfo<int> ActiveUsersProperty = RegisterProperty<int>(c => c.ActiveUsers, friendlyName: "Active users");
        public int ActiveUsers
        {
            get => GetProperty(ActiveUsersProperty);
            private set => LoadProperty(ActiveUsersProperty, value);
        }


        public static readonly PropertyInfo<int> OnlineUsersProperty = RegisterProperty<int>(c => c.OnlineUsers, friendlyName: "Online users");
        public int OnlineUsers
        {
            get => GetProperty(OnlineUsersProperty);
            private set => LoadProperty(OnlineUsersProperty, value);
        }


        public static readonly PropertyInfo<int> PublicGroupCountProperty = RegisterProperty<int>(c => c.PublicGroupCount, friendlyName: "Public group count");
        public int PublicGroupCount
        {
            get => GetProperty(PublicGroupCountProperty);
            private set => LoadProperty(PublicGroupCountProperty, value);
        }

        public static readonly PropertyInfo<int> PrivateGroupCountProperty = RegisterProperty<int>(c => c.PrivateGroupCount, friendlyName: "Private group count");
        public int PrivateGroupCount
        {
            get => GetProperty(PrivateGroupCountProperty);
            private set => LoadProperty(PrivateGroupCountProperty, value);
        }

        public static readonly PropertyInfo<int> GroupsPayingForProperty = RegisterProperty<int>(c => c.GroupsPayingFor, friendlyName: "Groups paying for");
        public int GroupsPayingFor
        {
            get => GetProperty(GroupsPayingForProperty);
            private set => LoadProperty(GroupsPayingForProperty, value);
        }




        public static readonly PropertyInfo<decimal> TotalPricesProperty = RegisterProperty<decimal>(c => c.TotalPrices, friendlyName: "Total prices");

        public decimal TotalPrices
        {
            get => GetProperty(TotalPricesProperty);
            private set => LoadProperty(TotalPricesProperty, value);
        }


        public static readonly PropertyInfo<decimal> MonthlyRevenueProperty = RegisterProperty<decimal>(c => c.MonthlyRevenue, friendlyName: "Monthly revenue");

        public decimal MonthlyRevenue
        {
            get => GetProperty(MonthlyRevenueProperty);
            private set => LoadProperty(MonthlyRevenueProperty, value);
        }


        public static readonly PropertyInfo<decimal> YearlyRevenueProperty = RegisterProperty<decimal>(c => c.YearlyRevenue, friendlyName: "Yearly revenue");

        public decimal YearlyRevenue
        {
            get => GetProperty(YearlyRevenueProperty);
            private set => LoadProperty(YearlyRevenueProperty, value);
        }

        public static readonly PropertyInfo<decimal> TotalRevenueProperty = RegisterProperty<decimal>(c => c.TotalRevenue, friendlyName: "Total revenue");

        public decimal TotalRevenue
        {
            get => GetProperty(TotalRevenueProperty);
            private set => LoadProperty(TotalRevenueProperty, value);
        }

    }
}

