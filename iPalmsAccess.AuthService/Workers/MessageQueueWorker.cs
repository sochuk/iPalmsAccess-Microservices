using iPalmsAccess.AuthService.Services;
using System.Text.Json;

namespace iPalmsAccess.AuthService.Workers
{
    public class MessageQueueWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<MessageQueueWorker> _logger;

        public MessageQueueWorker(IServiceProvider serviceProvider, ILogger<MessageQueueWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Message Queue Worker started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var messageQueueService = scope.ServiceProvider.GetRequiredService<IMessageQueueService>();

                    var messages = await messageQueueService.GetUnprocessedMessagesAsync();

                    foreach (var message in messages)
                    {
                        try
                        {
                            await ProcessMessageAsync(message);
                            await messageQueueService.MarkAsProcessedAsync(message.Id);
                            
                            _logger.LogInformation("Processed message: {MessageId} of type: {MessageType}", 
                                message.Id, message.MessageType);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to process message: {MessageId} of type: {MessageType}",
                                message.Id, message.MessageType);
                        }
                    }

                    // Wait 30 seconds before checking for new messages
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in Message Queue Worker");
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }

            _logger.LogInformation("Message Queue Worker stopped");
        }

        private async Task ProcessMessageAsync(Models.MessageQueue message)
        {
            switch (message.MessageType)
            {
                case "UserLogin":
                    await ProcessUserLoginAsync(message.Payload);
                    break;
                case "MobileLogin":
                    await ProcessMobileLoginAsync(message.Payload);
                    break;
                case "UserLogout":
                    await ProcessUserLogoutAsync(message.Payload);
                    break;
                case "PasswordChanged":
                    await ProcessPasswordChangedAsync(message.Payload);
                    break;
                case "PasswordResetRequest":
                    await ProcessPasswordResetRequestAsync(message.Payload);
                    break;
                case "PasswordReset":
                    await ProcessPasswordResetAsync(message.Payload);
                    break;
                default:
                    _logger.LogWarning("Unknown message type: {MessageType}", message.MessageType);
                    break;
            }
        }

        private async Task ProcessUserLoginAsync(string payload)
        {
            try
            {
                var loginData = JsonSerializer.Deserialize<Dictionary<string, object>>(payload);
                _logger.LogInformation("User login processed: {Username} at {Timestamp}", 
                    loginData?["Username"], loginData?["Timestamp"]);
                
                // Add any additional processing logic here (e.g., audit logging, notifications)
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process user login message");
            }
        }

        private async Task ProcessMobileLoginAsync(string payload)
        {
            try
            {
                var loginData = JsonSerializer.Deserialize<Dictionary<string, object>>(payload);
                _logger.LogInformation("Mobile login processed: {Username} with device {DeviceId} at {Timestamp}", 
                    loginData?["Username"], loginData?["DeviceId"], loginData?["Timestamp"]);
                
                // Add any additional processing logic here
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process mobile login message");
            }
        }

        private async Task ProcessUserLogoutAsync(string payload)
        {
            try
            {
                var logoutData = JsonSerializer.Deserialize<Dictionary<string, object>>(payload);
                _logger.LogInformation("User logout processed at {Timestamp}", logoutData?["Timestamp"]);
                
                // Add any additional processing logic here
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process user logout message");
            }
        }

        private async Task ProcessPasswordChangedAsync(string payload)
        {
            try
            {
                var passwordData = JsonSerializer.Deserialize<Dictionary<string, object>>(payload);
                _logger.LogInformation("Password changed processed: {Username} at {Timestamp}", 
                    passwordData?["Username"], passwordData?["Timestamp"]);
                
                // Add any additional processing logic here (e.g., send notification email)
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process password changed message");
            }
        }

        private async Task ProcessPasswordResetRequestAsync(string payload)
        {
            try
            {
                var resetData = JsonSerializer.Deserialize<Dictionary<string, object>>(payload);
                _logger.LogInformation("Password reset request processed: {Username} ({Email}) at {Timestamp}", 
                    resetData?["Username"], resetData?["Email"], resetData?["Timestamp"]);
                
                // In a real implementation, you would send an email with the reset token
                // For now, just log the reset token
                _logger.LogInformation("Reset token for {Username}: {ResetToken}", 
                    resetData?["Username"], resetData?["ResetToken"]);
                
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process password reset request message");
            }
        }

        private async Task ProcessPasswordResetAsync(string payload)
        {
            try
            {
                var resetData = JsonSerializer.Deserialize<Dictionary<string, object>>(payload);
                _logger.LogInformation("Password reset processed: {Username} at {Timestamp}", 
                    resetData?["Username"], resetData?["Timestamp"]);
                
                // Add any additional processing logic here
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process password reset message");
            }
        }
    }
}