using Business.Abstract;
using Core.Utilities.MailService;

namespace Business.Concrete
{
    public class JobService : IJobService
    {
        private readonly IOrderMailJob _emailService;
        //private readonly ILogRepository _logRepository;

        public JobService(IOrderMailJob emailService
            //, ILogRepository logRepository
            )
        {
            _emailService = emailService;
            //_logRepository = logRepository;
        }

        public async Task SendDailyReportAsync()
        {
            MailSenderManager.SendMail(new EmailMessage());
            await _emailService.SendOrderMail();
        }

        public async Task CleanLogsAsync()
        {
            //await _logRepository.CleanOldLogsAsync();
        }

        public async Task ProcessPaymentQueueAsync()
        {
            // ödeme kuyruğu vs.
        }
    }

}
