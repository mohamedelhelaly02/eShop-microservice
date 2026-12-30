using MediatR;
using Ordering.Application.Common;

namespace Ordering.Application.Features.CheckoutV2;

public class CheckoutV2Command : IRequest<Result<int>>
{
    public string UserName { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
}
