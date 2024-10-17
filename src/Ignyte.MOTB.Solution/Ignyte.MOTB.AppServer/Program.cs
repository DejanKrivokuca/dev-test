using Csla.Blazor.State;
using Csla.Configuration;
using Csla.State;
//using Ignyte.MOTB.DataLayer.Extensions;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace Ignyte.MOTB.AppServer
{
    public class Program
    {
        const string BlazorClientPolicy = "AllowAllOrigins";
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            // Add services to the container.
            builder.Services.AddControllers();
            
            ////Configure Authentication
            //builder.Services.AddCascadingAuthenticationState();

            // CSLA requires AddHttpContextAccessor
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(BlazorClientPolicy,
                    builder =>
                    {
                        builder
                            .AllowAnyOrigin()
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
            });

            // Required by CSLA data portal controller. If using Kestrel:
            builder.Services.Configure<KestrelServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
            });

            // Required by CSLA data portal controller. If using IIS:
            builder.Services.Configure<IISServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
            });

            
            //// Register CSLA services
            //builder.Services.AddCsla(options =>
            //{
            //    // The DataPortalProxy can be used if this server also acts as a client. For a pure server, this might not be necessary.
            //    // options.DataPortalProxy = new HttpDataPortalProxy(builder.Configuration.GetValue<string>("DataPortal:ServerUrl"));
            //});

            //builder.Services.AddCsla(o => o.Security(so => so.FlowSecurityPrincipalFromClient = true));
            builder.Services.AddCsla();
            //// Add CSLA
            //builder.Services.AddCsla(o => o
            //    .AddAspNetCore()
            //    //.Security(so => so.FlowSecurityPrincipalFromClient = false)
            //    .DataPortal(dpo => dpo
            //        .AddServerSideDataPortal()
            //        .ClientSideDataPortal(co => co
            //            .UseLocalProxy())));

            //builder.Services.AddDLGDal();

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();

            //app.UseCsla();

            app.UseCors(BlazorClientPolicy); // This must be used or failed to Fetch will be thrown

            app.MapControllers();

            app.Run();
        }
    }
}
