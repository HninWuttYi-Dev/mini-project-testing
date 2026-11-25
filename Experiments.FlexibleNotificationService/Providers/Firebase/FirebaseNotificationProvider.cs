using Experiments.FlexibleNotificationService.Core.Enums;
using Experiments.FlexibleNotificationService.Core.Interfaces;
using Experiments.FlexibleNotificationService.Core.Models;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;

namespace Experiments.FlexibleNotificationService.Providers.Firebase;

public class FirebaseNotificationProvider : INotificationProvider
{
    private static readonly object InitLock = new();
    private readonly IConfiguration _config;
    private readonly IHostEnvironment _env;

    public FirebaseNotificationProvider(IConfiguration config, IHostEnvironment env)
    {
        _config = config;
        _env = env;
    }

    public NotificationType Type => NotificationType.Firebase;

    public async Task<NotificationResult> SendAsync(NotificationMessage message)
    {
        var rawPath = _config["GOOGLE_APPLICATION_CREDENTIALS"] ?? _config["Firebase:CredentialsPath"];
        var credentialsPath = !string.IsNullOrWhiteSpace(rawPath) && !Path.IsPathRooted(rawPath) && !File.Exists(rawPath)
            ? Path.Combine(_env.ContentRootPath, rawPath)
            : rawPath;

        if (string.IsNullOrWhiteSpace(credentialsPath) || !File.Exists(credentialsPath))
        {
            return new NotificationResult
            {
                Success = false,
                Message = $"Firebase credentials file not found at '{credentialsPath ?? "(unset)"}'. Set GOOGLE_APPLICATION_CREDENTIALS in .env."
            };
        }

        try
        {
            EnsureFirebaseInitialized(credentialsPath);

            var fcmMessage = new Message
            {
#pragma warning disable CS0618 // FirebaseAdmin 3.7.1 marks Token obsolete in favor of Fid, but FCM registration tokens require "token".
                Token = message.To,
#pragma warning restore CS0618
                Notification = new Notification
                {
                    Title = message.Subject,
                    Body = message.Body
                }
            };

            var messageId = await FirebaseMessaging.DefaultInstance.SendAsync(fcmMessage);
            return new NotificationResult
            {
                Success = true,
                Message = $"Firebase notification sent to {message.To} (MessageId: {messageId})"
            };
        }
        catch (Exception ex)
        {
            return new NotificationResult
            {
                Success = false,
                Message = $"Failed to send Firebase notification: {ex.Message}"
            };
        }
    }

    private static void EnsureFirebaseInitialized(string credentialsPath)
    {
        if (FirebaseApp.DefaultInstance != null) return;

        lock (InitLock)
        {
            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = CredentialFactory.FromFile<ServiceAccountCredential>(credentialsPath).ToGoogleCredential()
                });
            }
        }
    }
}
