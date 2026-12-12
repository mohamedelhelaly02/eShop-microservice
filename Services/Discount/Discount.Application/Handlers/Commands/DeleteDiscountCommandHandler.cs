using Discount.Application.Commands;
using Discount.Core.Repository;
using MediatR;

namespace Discount.Application.Handlers.Commands;

public sealed class DeleteDiscountCommandHandler(
    IDiscountRepository discountRepository) : IRequestHandler<DeleteDiscountCommand, bool>
{
    public async Task<bool> Handle(DeleteDiscountCommand request, CancellationToken cancellationToken)
    {
        return await discountRepository.DeleteDiscountAsync(request.ProductId, cancellationToken);
    }
}
