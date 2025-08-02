using Notification.Core.Exceptions;
using Notification.Core.Models;

namespace Notification.Core.Tests
{
    public class NotificationMessageTests
    {
        [Fact]
        public void Ctor_WithValidInput_SetProperties()
        {
            var message = new NotificationMessage("foo@bar.com", "Hi", "Hello World");
            Assert.Equal("foo@bar.com", message.To);
            Assert.Equal("Hi", message.Subject);
            Assert.Equal("Hello World", message.Body);
        }

        [Theory]
        [InlineData(null, "S", "B")]// Case 1: To is null
        [InlineData("", "S", "B")]//Case 2: To is empty
        [InlineData("T", null, "B")] // Case 3: Subject is null
        [InlineData("T", "", "B")] // Case 4: Subject is empty
        [InlineData("T", "S", null)] // Case 5: Body is null
        [InlineData("T", null, "")] // Case 6: Body is empty
        [InlineData(null, null, null)] // Case 7: To, Subject, & Body are each null
        public void Ctor_WithInvalidInput_ThrowsNotificationException(string to, string subject, string body)
        {
            Assert.Throws<NotificationException>(() => new NotificationMessage(to, subject, body));
        }
    }
}