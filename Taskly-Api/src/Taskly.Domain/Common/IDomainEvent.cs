using MediatR;

namespace Taskly.Domain.Common;

public interface IDomainEvent : INotification
{
    DateTime OccurredOn { get; }
}
