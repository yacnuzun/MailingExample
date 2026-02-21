using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Hangfire
{
    public static class HangfireJobHelper
    {
        public static void FireAndForget<T>(Expression<Action<T>> methodCall)
        {
            BackgroundJob.Enqueue<T>(methodCall);
        }

        public static void Delayed<T>(Expression<Action<T>> methodCall, TimeSpan delay)
        {
            BackgroundJob.Schedule<T>(methodCall, delay);
        }

        public static void Recurring<T>(string name, Expression<Action<T>> methodCall, string cron)
        {
            RecurringJob.AddOrUpdate<T>(name, methodCall, cron);
        }
    }

}
