using Csla;

using Ignyte.MOTB.BusinessLayer.Brackets;

using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.AdministratorDashboards
{
    [Serializable]
    public partial class AdministratorDashboard : BusinessBase<AdministratorDashboard>
    {
        public static readonly PropertyInfo<int> ActiveUsersProperty = RegisterProperty<int>(c => c.ActiveUsers, friendlyName: "Active users");
        public int ActiveUsers
        {
            get => GetProperty(ActiveUsersProperty);
            set => SetProperty(ActiveUsersProperty, value);
        }

        public static readonly PropertyInfo<int> OnlineUsersProperty = RegisterProperty<int>(c => c.OnlineUsers, friendlyName: "Online users");
        public int OnlineUsers
        {
            get => GetProperty(OnlineUsersProperty);
            set => SetProperty(OnlineUsersProperty, value);
        }

        public static readonly PropertyInfo<int> PublicGroupCountProperty = RegisterProperty<int>(c => c.PublicGroupCount, friendlyName: "Public group count");
        public int PublicGroupCount
        {
            get => GetProperty(PublicGroupCountProperty);
            set => SetProperty(PublicGroupCountProperty, value);
        }

        public static readonly PropertyInfo<int> PrivateGroupCountProperty = RegisterProperty<int>(c => c.PrivateGroupCount, friendlyName: "Private group count");
        public int PrivateGroupCount
        {
            get => GetProperty(PrivateGroupCountProperty);
            set => SetProperty(PrivateGroupCountProperty, value);
        }

        public static readonly PropertyInfo<int> GroupsPayingForProperty = RegisterProperty<int>(c => c.GroupsPayingFor, friendlyName: "Groups paying for");
        public int GroupsPayingFor
        {
            get => GetProperty(GroupsPayingForProperty);
            set => SetProperty(GroupsPayingForProperty, value);
        }

        public static readonly PropertyInfo<decimal> TotalPricesProperty = RegisterProperty<decimal>(c => c.TotalPrices, friendlyName: "Total prices");

        public decimal TotalPrices
        {
            get => GetProperty(TotalPricesProperty);
            set => SetProperty(TotalPricesProperty, value);
        }

        public static readonly PropertyInfo<decimal> MonthlyRevenueProperty = RegisterProperty<decimal>(c => c.MonthlyRevenue, friendlyName: "Monthly revenue");

        public decimal MonthlyRevenue
        {
            get => GetProperty(MonthlyRevenueProperty);
            set => SetProperty(MonthlyRevenueProperty, value);
        }

        public static readonly PropertyInfo<decimal> YearlyRevenueProperty = RegisterProperty<decimal>(c => c.YearlyRevenue, friendlyName: "Yearly revenue");

        public decimal YearlyRevenue
        {
            get => GetProperty(YearlyRevenueProperty);
            set => SetProperty(YearlyRevenueProperty, value);
        }

        public static readonly PropertyInfo<decimal> TotalRevenueProperty = RegisterProperty<decimal>(c => c.TotalRevenue, friendlyName: "Total revenue");

        public decimal TotalRevenue
        {
            get => GetProperty(TotalRevenueProperty);
            set => SetProperty(TotalRevenueProperty, value);
        }
    }
}

