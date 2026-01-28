using Avalonia.Controls;
using Avalonia.Controls.Notifications;

//Class for reminder notification
public class NotificationService
{
    private readonly WindowNotificationManager _notificationManager;

    public NotificationService(Window hostWindow)
    {
        _notificationManager = new WindowNotificationManager(hostWindow)
        {
            Position = NotificationPosition.BottomRight,
            MaxItems = 3
        };
    }

    public void ShowNotification(string title, string message)
    {
        _notificationManager.Show(new Notification(title, message, NotificationType.Information));
    }
}