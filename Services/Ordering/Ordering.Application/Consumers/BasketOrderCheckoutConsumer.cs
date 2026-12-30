using AutoMapper;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Features.Checkout;

namespace Ordering.Application.Consumers;

public sealed class BasketOrderCheckoutConsumer(
    ISender sender,
    IMapper mapper,
    ILogger<BasketOrderCheckoutConsumer> logger) : IConsumer<CheckoutBasketEvent>
{
    public async Task Consume(ConsumeContext<CheckoutBasketEvent> context)
    {
        var message = context.Message;
        using var scope = logger.BeginScope(
            "Consuming basket checkout event {CorrelationId} ({MessageId})",
            message.CorrelationId,
            context.MessageId);

        logger.LogInformation(
            "Processing checkout for user {UserName}, created at {CreationDate}.",
            message.UserName,
            message.CreationDate);

        var command = mapper.Map<CheckoutCommand>(message);
        var result = await sender.Send(command, context.CancellationToken);

        if (result.IsFailure)
        {
            logger.LogError(
                "Checkout event {CorrelationId} failed with {ErrorCode}: {ErrorDescription}",
                message.CorrelationId,
                result.Error.Code,
                result.Error.Description);

            throw new InvalidOperationException(
                $"Checkout failed ({result.Error.Code}): {result.Error.Description}");
        }

        logger.LogInformation(
            "Checkout event {CorrelationId} completed. Order ID: {OrderId}.",
            message.CorrelationId,
            result.Value);
    }
}

