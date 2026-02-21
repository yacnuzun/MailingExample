namespace Core.Utilities.MailService
{
    public class OrderMailJob : IOrderMailJob
    {
        public async Task SendOrderMail()
        {
            // SMTP or RabbitMQ ile mail gönder
        }
    }


}
