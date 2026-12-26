namespace Ordering.Application.Features.GetUserOrders;

public sealed record UserOrderDto(
    int Id,
    string Username,
    string FirstName,
    string LastName,
    string Email,
    decimal TotalPrice,
    string AddressLine,
    string Country,
    string State,
    string ZipCode,
    string CardNumber,
    string Cvv,
    int PaymentMethod,
    string Expiration
);
