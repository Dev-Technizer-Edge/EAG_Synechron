using System.ComponentModel;
using Microsoft.SemanticKernel;
using SynechronRecruitment.Core.Services;

namespace SynechronRecruitment.Agent.Plugins;

public class NotificationPlugin(INotificationService notifier)
{
    [KernelFunction("notify_resource_manager")]
    [Description("Send shortlist notification to the resource manager via email and MS Teams.")]
    public async Task<string> NotifyResourceManager(
        [Description("Resource manager email address")]
        string managerEmail,
        [Description("JSON string containing the shortlist summary")]
        string shortlistJson)
    {
        await notifier.SendShortlistNotification(managerEmail, shortlistJson);
        return $"Notification sent to {managerEmail}";
    }
}
