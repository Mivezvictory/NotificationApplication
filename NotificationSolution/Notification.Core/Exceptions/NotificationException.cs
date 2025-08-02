using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Core.Exceptions
{
    public class NotificationException : Exception
    {
        public NotificationException() : base("An error occurred in the notification service.")
        {
        }
        public NotificationException(string message) : base(message)
        {
        }
        public NotificationException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
