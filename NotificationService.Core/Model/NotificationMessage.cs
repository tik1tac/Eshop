using NotificationService.Core.Services;

namespace NotificationService.Core.Model;

public class NotificationMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Recipient { get; set; } = null!; // email/phone/device token
    public NotificationChannel Channel { get; set; } // Email, SMS, Push
    public string Subject { get; set; } = null!;
    public string Body { get; set; } = null!;
    public string TemplateName { get; set; } = null!;
    public string PayloadJson { get; set; } = "{}"; // original event payload
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
    public int Attempts { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SentAt { get; set; }
    public string? ProviderResponse { get; set; }
    public string? ExternalId { get; set; } // id from provider (txn id)
    // Idempotency key to avoid duplicates:
    public string? IdempotencyKey { get; set; }
}
