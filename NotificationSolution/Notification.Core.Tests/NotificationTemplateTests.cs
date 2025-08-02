using Notification.Core.Exceptions;
using Notification.Core.Models;

namespace Notification.Core.Tests
{
    public class NotificationTemplateTests
    {
        [Fact]
        public void Ctor_withValidInput_SetProperties()
        {
            var template = new NotificationTemplate("EmailTemplate", "This contains a e-mail");
            Assert.Equal("EmailTemplate", template.Name);
            Assert.Equal("This contains a e-mail", template.Content);
        }

        [Theory]
        [InlineData(null, "Content")] // Case 1: Name is null
        [InlineData("", "Content")] // Case 2: Name is empty
        [InlineData("Name", null)] // Case 3: Content is null
        [InlineData("Name", "")] // Case 4: Content is empty
        public void Ctor_WithInvalidInput_ThrowsNotificationException(string name, string content)
        {
            Assert.Throws<NotificationException>( () => new NotificationTemplate(name, content));
        }
    }
}
