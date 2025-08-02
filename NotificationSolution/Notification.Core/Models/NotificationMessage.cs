using Notification.Core.Exceptions;
namespace Notification.Core.Models
{
    public class NotificationMessage
    {
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public NotificationMessage(string to, string subject, string body)
        {
            if(string.IsNullOrWhiteSpace(to))
                throw new NotificationException("Recipient address cannot be null or empty");
            if(string.IsNullOrWhiteSpace(subject))
                throw new NotificationException("Subject cannot be null or empty");
            if(string.IsNullOrWhiteSpace(body)) 
                throw new NotificationException("Body cannot be null or empty");
            To = to;
            Subject = subject;
            Body = body;
        }

    }
}
