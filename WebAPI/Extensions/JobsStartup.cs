using Business.Abstract;
using Hangfire;

namespace WebAPI.Extensions
{
    public static class JobsStartup
    {
        public static void Register()
        {
            RecurringJob.AddOrUpdate<IJobService>(
                "daily-report",
                x => x.SendDailyReportAsync(),
                Cron.Daily(3)
            );

            RecurringJob.AddOrUpdate<IJobService>(
                "clean-logs",
                x => x.CleanLogsAsync(),
                Cron.Hourly
            );
        }
    }

}
