using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Messages;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.DataLayer.Entities;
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
            services.AddTransient<IMessageDal, MessageDLGDal>();
        }
  }
}
