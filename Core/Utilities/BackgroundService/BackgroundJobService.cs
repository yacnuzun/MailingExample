using Core.Utilities.MailService;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.BackgroundService
{
    public class BackgroundJobService : IBackgroundJobService
    {
        public void EnqueueSendOrderMail(int orderId)
        {
            BackgroundJob.Enqueue<IOrderMailJob>(job => job.SendOrderMail());
        }
    }


}
