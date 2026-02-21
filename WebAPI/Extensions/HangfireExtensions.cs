using Hangfire;
using Hangfire.PostgreSql;

namespace WebAPI.Extensions
{
    public static class HangfireExtensions
    {
        public static void AddHangfireServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddHangfire(x =>
                x.UsePostgreSqlStorage(config.GetConnectionString("HangfireConnection"))
                );

            services.AddHangfireServer();
        }

        public static void UseHangfireDashboardUI(this IApplicationBuilder app)
        {
            app.UseHangfireDashboard("/hangfire");
        }
    }

}
