using MediatR;
using Ordering.Application.Common;

namespace Ordering.Application.Features.UpateOrder;

public sealed class UpdateOrderCommand : IRequest<Result>
{
    public int Id { get; set; }
    public string? UserName { get; set; }
    public decimal TotalPrice { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? AddressLine { get; set; }
    public string? Country { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? CardName { get; set; }
    public string? CardNumber { get; set; }
    public string? Expiration { get; set; }
    public string? Cvv { get; set; }
    public int? PaymentMethod { get; set; }
}
