namespace OrderService.Core.DTOs;

public class CreateAddressDto
{
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public string Country { get; set; } = null!;
}
