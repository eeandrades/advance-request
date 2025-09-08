namespace ReceivableAdvance.Common.Notifications;

public sealed class NotificationResult<TResult>
{
    private NotificationResult(Notification notification, TResult? value)
    {
        Notification = notification;
        Value = value;
    }

    public Notification Notification { get; }
    public TResult? Value { get; }
    public bool IsValid => Notification.Level.IsValid;

    public static NotificationResult<TResult> Create(Notification notification) => new(notification, default);
    public static NotificationResult<TResult> Create(Notification notification, TResult value) => new(notification, value);
}
