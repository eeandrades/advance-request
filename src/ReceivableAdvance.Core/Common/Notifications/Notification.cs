namespace ReceivableAdvance.Common.Notifications;

public record Notification(string Message, Level Level)
{
    public bool IsValid => Level.IsValid;
    public bool IsInvalid => !IsValid;

    public readonly static Notification Success = new(nameof(Success), Levels.Success);
}