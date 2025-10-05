namespace NotificationService.Core.Services;

public enum NotificationStatus
{
    Pending = 0, 
    Sent = 1, 
    Failed = 2, 
    DeadLettered = 3
}
