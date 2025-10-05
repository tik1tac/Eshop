using Microsoft.AspNetCore.Identity;

namespace Auth.Core.Model;

public class UserEntity : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Telegram { get; set; } = string.Empty;
    public string Token { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsRevoked { get; set; }
    public List<ShippingAddress> Address { get; set; }
}
