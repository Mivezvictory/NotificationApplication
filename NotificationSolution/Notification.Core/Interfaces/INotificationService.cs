using Notification.Core.Models;

namespace Notification.Core.Interfaces
{
    public interface INotificationService
    {
        Task SendAsync(NotificationMessage message);
    }
}
