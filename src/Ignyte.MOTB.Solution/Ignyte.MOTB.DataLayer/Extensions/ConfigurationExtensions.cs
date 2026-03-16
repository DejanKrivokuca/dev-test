using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.AdministratorDashboards;
using Ignyte.MOTB.DataAccess.Banners;
using Ignyte.MOTB.DataAccess.DataSync;
using Ignyte.MOTB.DataAccess.LogViewer;
using Ignyte.MOTB.DataAccess.Brackets;
using Ignyte.MOTB.DataAccess.Conferences;
using Ignyte.MOTB.DataAccess.BracketSizes;
using Ignyte.MOTB.DataAccess.Countries;
using Ignyte.MOTB.DataAccess.Entries;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries;
using Ignyte.MOTB.DataAccess.FakeUsers;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.GroupLeaderboards;
using Ignyte.MOTB.DataAccess.GroupLeaderboardUsers;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews;
using Ignyte.MOTB.DataAccess.GroupToUsers;
using Ignyte.MOTB.DataAccess.GroupUserInvites;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds;
using Ignyte.MOTB.DataAccess.Leaderboards;
using Ignyte.MOTB.DataAccess.Messages;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.RandomPickEntries;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.DataAccess.Sports;
using Ignyte.MOTB.DataAccess.StripePlans;
using Ignyte.MOTB.DataAccess.Teams;
using Ignyte.MOTB.DataAccess.TournamentGameScores;
using Ignyte.MOTB.DataAccess.TournamentLeaderboardUsers;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataLayer.DataSync;
using Ignyte.MOTB.DataLayer.Entities;
using Ignyte.MOTB.DataLayer.LogViewer;
using Ignyte.MOTB.DataLayer.Strategies;
using Microsoft.Extensions.DependencyInjection;

namespace Ignyte.MOTB.DataLayer.Extensions
{
    /// <summary>
    /// Configuration extension methods
    /// </summary>
    public static class ConfigurationExtensions
    {
        /// <summary>
        /// Add the services for ProjectTracker.Dal that
        /// use Entity Framework
        /// </summary>
        /// <param name="services"></param>
        public static void AddDLGDal(this IServiceCollection services)
        {
            services.AddTransient<ISettingDal, SettingDLGDal>();
            services.AddTransient<IGroupDal, GroupDLGDal>();
            services.AddTransient<ITeamDal, TeamDLGDal>();
            services.AddTransient<ITournamentDal, TournamentDLGDal>();
            services.AddTransient<IBracketDal, BracketDLGDal>();
            services.AddTransient<ITournamentToTeamDal, TournamentToTeamDLGDal>();
            services.AddTransient<ISportDal, SportDLGDal>();
            services.AddTransient<IBracketSizeDal, BracketSizeDLGDal>();
            services.AddTransient<IMessageDal, MessageDLGDal>();
            services.AddTransient<IGameTypeDal, GameTypeDLGDal>();
            services.AddTransient<IGroupToTournamentDal, GroupToTournamentDLGDal>();
            services.AddTransient<IUserDal, UserDLGDal>();

            // Register tournament loading strategy - HybridTournamentStrategy is the recommended default
            services.AddTransient<ITournamentLoadingStrategy, HybridTournamentStrategy>();

            services.AddTransient<ICountryDal, CountryDLGDal>();
            services.AddTransient<IUserRoleDal, UserRoleDLGDal>();
            services.AddTransient<IGameDal, GameDLGDal>();
            services.AddTransient<IGroupToUserDal, GroupToUserDLGDal>();
            services.AddTransient<IFantasyEntryDal,FantasyEntryDLGDal>();
            services.AddScoped<IOfficialTournamentToGameTypeDal, OfficialTournamentToGameTypeDLGDal>();
            services.AddTransient<IFantasyDraftedTeamDal, FantasyDraftedTeamDLGDal>();
            services.AddTransient<ITraditionalEntryDal, TraditionalEntryDLGDal>();
            services.AddTransient<IEntryDal, EntryDLGDal>();
            services.AddTransient<ILeaderboardDal, LeaderboardDLGDal>();
            services.AddTransient<IGroupUserInviteDal, GroupUserInviteDLGDal>();
            services.AddTransient<IGroupLeaderboardDal, GroupLeaderboardDLGDal>();
            services.AddTransient<IGroupLeaderboardUserDal, GroupLeaderboardUserDLGDal>();
            services.AddTransient<ITournamentGameScoreDal, TournamentGameScoreDLGDal>();
            services.AddTransient<ITournamentLeaderboardUserDal, TournamentLeaderboardUserDLGDal>();
            services.AddTransient<IFakeUserDal, FakeUserDLGDal>();
            services.AddTransient<ILeaderboardRecordPerRoundDal, LeaderboardRecordPerRoundDLGDal>();
            services.AddTransient<IPaymentRecordDal, PaymentRecordDLGDal>();
            services.AddTransient<IStripePlanDal, StripePlanDLGDal>();
            services.AddTransient<IAdministratorDashboardDal, AdministratorDashboardDLGDal>();
            services.AddTransient<IRandomPickEntryDal, RandomPickEntryDLGDal>();
            services.AddTransient<IBannerDal, BannerDLGDal>();
            services.AddTransient<IGroupToTournamentViewDal, GroupToTournamentViewDLGDal>();
            services.AddTransient<IConferenceDal, ConferenceDLGDal>();
            services.AddTransient<IDataSyncDal, DataSyncDal>();
            services.AddTransient<ILogDal, LogDal>();
        }
    }
}
