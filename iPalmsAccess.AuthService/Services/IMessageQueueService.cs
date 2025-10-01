namespace iPalmsAccess.AuthService.Services
{
    public interface IMessageQueueService
    {
        Task EnqueueAsync(string messageType, object payload);
        Task<List<Models.MessageQueue>> GetUnprocessedMessagesAsync();
        Task MarkAsProcessedAsync(int messageId);
    }
}