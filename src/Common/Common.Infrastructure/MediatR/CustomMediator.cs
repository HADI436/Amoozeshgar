using MediatR;
using System;
namespace Common.Infrastructure.MediatR;

public class CustomMediator:Mediator
{
    
    private readonly Func<IEnumerable<Func<INotification, CancellationToken, Task>>, INotification, CancellationToken, Task> _publish;

    public CustomMediator(ServiceFactor serviceFactory, Func<IEnumerable<Func<INotification, CancellationToken, Task>>, INotification, CancellationToken, Task> publish) : base((IServiceProvider)serviceFactory)
    {
        _publish = publish;
    }

    protected Task PublishCore(IEnumerable<Func<INotification, CancellationToken, Task>> allHandlers, INotification notification, CancellationToken cancellationToken)
    {
        return _publish(allHandlers, notification, cancellationToken);
    }
}
