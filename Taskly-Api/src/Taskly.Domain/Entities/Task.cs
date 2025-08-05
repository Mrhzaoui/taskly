using Taskly.Domain.Common;
using Taskly.Domain.Events;

namespace Taskly.Domain.Entities;

public class Task : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public bool IsCompleted { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private Task() { } // For EF Core

    public Task(string title, string description)
    {
        Title = title;
        Description = description;
        IsCompleted = false;
        
        AddDomainEvent(new TaskCreatedEvent(Id, Title));
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        Title = title;
        MarkAsUpdated();
        
        AddDomainEvent(new TaskUpdatedEvent(Id, Title));
    }

    public void UpdateDescription(string description)
    {
        Description = description ?? string.Empty;
        MarkAsUpdated();
        
        AddDomainEvent(new TaskUpdatedEvent(Id, Title));
    }

    public void MarkAsCompleted()
    {
        if (IsCompleted) return;

        IsCompleted = true;
        CompletedAt = DateTime.UtcNow;
        MarkAsUpdated();
        
        AddDomainEvent(new TaskCompletedEvent(Id, Title));
    }

    public void MarkAsIncomplete()
    {
        if (!IsCompleted) return;

        IsCompleted = false;
        CompletedAt = null;
        MarkAsUpdated();
        
        AddDomainEvent(new TaskUpdatedEvent(Id, Title));
    }
}
