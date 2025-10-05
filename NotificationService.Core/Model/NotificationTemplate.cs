namespace NotificationService.Core.Model;

public class NotificationTemplate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = null!;
    public string Locale { get; set; } = "en";
    public string Channel { get; set; } = "Email";
    public string SubjectTemplate { get; set; } = null!;
    public string BodyTemplate { get; set; } = null!; // html/plaintext with placeholders
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
