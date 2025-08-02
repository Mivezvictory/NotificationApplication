using Notification.Core.Exceptions;

namespace Notification.Core.Models
{
    public class NotificationTemplate
    {
        public string Name { get; set; }
        public string Content { get; set; }
        public NotificationTemplate(string name, string content) {
            if(string.IsNullOrWhiteSpace(name))
                throw new NotificationException("Template name cannot be null or empty");
            if(string.IsNullOrWhiteSpace(content))
                throw new NotificationException("Template content cannot be null or empty");
            Name = name;
            Content = content;
        }
    }
}
