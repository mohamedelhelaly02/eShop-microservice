namespace EventBus.Messages;

public sealed class CheckoutBasketV2Event : BaseIntegrationEvent
{
    public string UserName { get; set; }
    public decimal TotalPrice { get; set; }
}