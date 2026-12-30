namespace EventBus.Messages;

public sealed class CheckoutBasketV2Event : BaseIntegrationEvent
{
    public string UserName { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
}