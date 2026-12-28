namespace EventBus.Messages;

public abstract class BaseIntegrationEvent
{
    public BaseIntegrationEvent(string correlationId, DateTime creationDate)
    {
        CorrelationId = correlationId;
        CreationDate = creationDate;
    }

    public string CorrelationId { get; }
    public DateTime CreationDate { get; }

    public BaseIntegrationEvent()
    {
        CorrelationId = Guid.NewGuid().ToString();
        CreationDate = DateTime.UtcNow;
    }

}
