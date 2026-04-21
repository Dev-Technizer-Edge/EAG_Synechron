namespace SynechronRecruitment.Core.Services;

public interface INotificationService
{
    Task SendShortlistNotification(string managerEmail, string shortlistJson);
}
