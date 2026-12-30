using AutoMapper;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Features.CheckoutV2;

namespace Ordering.Application.Consumers;

public sealed class BasketOrderCheckoutV2Consumer(
    ISender sender,
    IMapper mapper,
    ILogger<BasketOrderCheckoutV2Consumer> logger) : IConsumer<CheckoutBasketV2Event>
{
    public async Task Consume(ConsumeContext<CheckoutBasketV2Event> context)
    {
        var message = context.Message;
        using var scope = logger.BeginScope(
            "Consuming basket checkout event v2 {CorrelationId} ({MessageId})",
            message.CorrelationId,
            context.MessageId);

        logger.LogInformation(
            "Processing checkout v2 for user {UserName}, created at {CreationDate}.",
            message.UserName,
            message.CreationDate);

        var command = mapper.Map<CheckoutV2Command>(message);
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
            "Checkout v2 event {CorrelationId} completed. Order ID: {OrderId}.",
            message.CorrelationId,
            result.Value);
    }
}

