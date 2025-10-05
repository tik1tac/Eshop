namespace OrderService.Core.Model.Auth;

public class SgippingAddress
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public string Country { get; set; } = null!;
}
