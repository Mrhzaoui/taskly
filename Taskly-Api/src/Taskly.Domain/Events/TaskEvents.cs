using Taskly.Domain.Common;

namespace Taskly.Domain.Events;

public record TaskCreatedEvent(Guid TaskId, string Title) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record TaskUpdatedEvent(Guid TaskId, string Title) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record TaskCompletedEvent(Guid TaskId, string Title) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
