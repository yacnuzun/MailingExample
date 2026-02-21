namespace Core.Utilities.BackgroundService
{
    public interface IBackgroundJobService
    {
        void EnqueueSendOrderMail(int orderId);
    }


}
