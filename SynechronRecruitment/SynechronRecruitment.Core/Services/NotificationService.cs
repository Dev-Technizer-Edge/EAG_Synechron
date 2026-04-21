using Microsoft.Extensions.Logging;

namespace SynechronRecruitment.Core.Services;

// Stub — replace with real Teams/email integration in production
public class NotificationService(ILogger<NotificationService> logger) : INotificationService
{
    public Task SendShortlistNotification(string managerEmail, string shortlistJson)
    {
        logger.LogInformation(
            "NOTIFICATION → {Email}: shortlist ready. Payload length: {Len} chars",
            managerEmail, shortlistJson.Length);
        return Task.CompletedTask;
    }
}
