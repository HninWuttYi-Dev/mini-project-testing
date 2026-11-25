---
name: flexible-notification-service
description: >
  Guide for maintaining and extending Experiments.FlexibleNotificationService:
  a .NET 10 Web API using the Strategy Pattern (INotificationProvider) with real
  SMTP email, Firebase Cloud Messaging (FCM), simulated SMS, .env config, and Scalar UI.
---

# Flexible Notification Service (Strategy Pattern)

## Architecture

- **Strategy Interface**: `Core/Interfaces/INotificationProvider.cs` (`Type`, `SendAsync`)
- **Concrete Strategies**:
  - `Providers/Email/EmailNotificationProvider.cs` — real SMTP via `System.Net.Mail.SmtpClient`
  - `Providers/Firebase/FirebaseNotificationProvider.cs` — real FCM push via `FirebaseAdmin`
  - `Providers/Sms/SMSNotificationProvider.cs` — simulated SMS (no gateway configured)
- **Context**: `Core/Services/NotificationService.cs` — selects the matching `INotificationProvider` by `NotificationMessage.Type`
- **API Endpoint**: `Controllers/NotificationController.cs` — `POST /api/notification/send`

## Sensitive Configuration (`appsettings.Development.json`)

Keep secrets out of git (`.gitignore` ignores `appsettings.Development.json`, `.env`, and `firebase-service-account.json`).
ASP.NET Core loads `appsettings.Development.json` and OS environment variables into `IConfiguration` automatically—no `.env` parser is needed in `Program.cs`:

- `Smtp:Host`, `Smtp:Port`, `Smtp:Secure`, `Smtp:User`, `Smtp:Pass`, `Smtp:From`
- `Firebase:CredentialsPath` (path to `firebase-service-account.json`)

## Adding a New Notification Channel

1. Add the channel to `Core/Enums/NotificationType.cs`.
2. Create a class implementing `INotificationProvider` in `Providers/<Channel>/`.
3. Register `builder.Services.AddScoped<INotificationProvider, YourProvider>();` in `Program.cs`.
4. Do not modify `NotificationService` or `NotificationController`.

## Testing with Scalar

Run the API in Development mode and open `http://localhost:5286/` (redirects to `/scalar/v1`):

```bash
dotnet run --project Experiments.FlexibleNotificationService/Experiments.FlexibleNotificationService.csproj
```
