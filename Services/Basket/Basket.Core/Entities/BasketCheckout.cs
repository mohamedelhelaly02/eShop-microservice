namespace Basket.Core.Entities;

public sealed record BasketCheckout
{
    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string AddressLine { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public string Country { get; init; } = string.Empty;

    public string ZipCode { get; init; } = string.Empty;

    public int PaymentMethod { get; init; }
}