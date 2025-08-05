# Notification.Core

**Core abstractions for a channel-agnostic notification system**

## Table of Contents
1. [Overview](#overview)
2. [Architecture](#architecture)
3. [Getting Started](#getting-started)
4. [Key Components](#key-components)
5. [Usage](#usage)
6. [Testing](#testing)
7. [Contributing](#contributing)
8. [License](#license)

## Overview
`Notification.Core` is a .NET Standard 2.1 class library that defines the core models, interfaces, factories, and exceptions for a flexible notification framework. It contains no external dependencies, making it easy to integrate into any .NET application—such as Web APIs, console apps, Azure Functions, or background workers.

## Architecture
The library follows SOLID principles and clean separation of concerns:

- **Models**: Data Transfer Objects (DTOs) representing messages and templates
- **Interfaces**: Contracts for sending, rendering, and creating notifications
- **Factories**: Abstractions for building messages from templates and data
- **Exceptions**: Domain-specific exceptions for fail-fast validation and rendering errors

## Getting Started
1. **Clone the repository**
   ```bash
   git clone https://github.com/your-org/Notification.Core.git
   cd Notification.Core
   ```
2. **Reference in your project**
   ```bash
   dotnet add <YourProject>.csproj reference Notification.Core/Notification.Core.csproj
   ```
3. **Implement or inject services** that depend on these abstractions:
   - Provide concrete `INotificationService` implementations (e.g., `EmailService`, `SmsService`).
   - Provide a template renderer (`INotificationTemplateRenderer<TModel>`) and a message factory (`INotificationMessageFactory<TModel>`).

## Key Components

| Folder       | Component                                   | Description                                               |
|--------------|---------------------------------------------|-----------------------------------------------------------|
| Models       | `NotificationMessage`                       | DTO with built-in validation for basic notification data. |
|              | `NotificationTemplate`                      | Template DTO with validation for name and content.        |
| Interfaces   | `INotificationService`                      | Contract for sending notifications asynchronously.        |
|              | `INotificationTemplateRenderer<TModel>`     | Contract for rendering templates using a model.           |
|              | `INotificationMessageFactory<TModel>`       | Contract for creating messages from templates and models. |
| Exceptions   | `NotificationException`                     | Base exception for notification errors.                   |
|              | `TemplateRenderingException`                | Exception for template rendering failures.                |

## Usage
```csharp
// Register your implementations via DI
services.AddTransient<IEmailService, EmailService>();
services.AddTransient<ISmsService, SmsService>();
services.AddTransient(typeof(INotificationMessageFactory<>), typeof(NotificationMessageFactory<>));
services.AddTransient(typeof(INotificationTemplateRenderer<>), typeof(SimpleTemplateRenderer<>));

// Consume in your code
var template = new NotificationTemplate("Welcome", "Hello {Name}, welcome to our platform!");
var message = _factory.Create("user@example.com", template, new { Name = "Alice" });
await _notificationService.SendAsync(message);
```

## Testing
A companion test project `Notification.Core.Tests` uses xUnit to cover:
- DTO validation (success and exception scenarios)
- Template rendering and factory behavior

Run tests via:
```bash
cd tests/Notification.Core.Tests
dotnet test
```

## Contributing
Contributions are welcome! Please follow these steps:
1. Fork the repository
2. Create a feature branch (`git checkout -b feature/YourFeature`)
3. Commit your changes (`git commit -am 'Add some feature'`)
4. Push to the branch (`git push origin feature/YourFeature`)
5. Open a Pull Request

## License
This project is licensed under the [MIT License](LICENSE).
