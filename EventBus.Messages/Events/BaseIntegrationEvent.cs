namespace EventBus.Messages.Events;

public abstract class BaseIntegrationEvent
{
    public string CorrelationId { get; }
    public DateTime CreationDate { get; }
    public BaseIntegrationEvent()
    {
        CorrelationId = Guid.NewGuid().ToString();
        CreationDate = DateTime.UtcNow;
    }

    public BaseIntegrationEvent(Guid correlationId, DateTime creationDate)
    {
        CorrelationId = correlationId.ToString();
        CreationDate = creationDate;
    }
}
