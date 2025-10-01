using iPalmsAccess.AuthService.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace iPalmsAccess.AuthService.Services
{
    public class MessageQueueService : IMessageQueueService
    {
        private readonly AuthDbContext _context;
        private readonly ILogger<MessageQueueService> _logger;

        public MessageQueueService(AuthDbContext context, ILogger<MessageQueueService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task EnqueueAsync(string messageType, object payload)
        {
            try
            {
                var message = new Models.MessageQueue
                {
                    MessageType = messageType,
                    Payload = JsonSerializer.Serialize(payload),
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    Source = "AuthService"
                };

                _context.MessageQueue.Add(message);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Message enqueued: {MessageType}", messageType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enqueue message: {MessageType}", messageType);
                throw;
            }
        }

        public async Task<List<Models.MessageQueue>> GetUnprocessedMessagesAsync()
        {
            try
            {
                return await _context.MessageQueue
                    .Where(m => m.Status == "Pending")
                    .OrderBy(m => m.CreatedAt)
                    .Take(100) // Process max 100 messages at a time
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get unprocessed messages");
                return new List<Models.MessageQueue>();
            }
        }

        public async Task MarkAsProcessedAsync(int messageId)
        {
            try
            {
                var message = await _context.MessageQueue.FindAsync(messageId);
                if (message != null)
                {
                    message.Status = "Processed";
                    message.ProcessedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to mark message as processed: {MessageId}", messageId);
                throw;
            }
        }
    }
}