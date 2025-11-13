namespace Application.Abstractions.EventBus;

public interface IMessagePublisher
{
    Task PublishAsync<TMessage>(TMessage message, CancellationToken ct)
        where TMessage : class;
}
