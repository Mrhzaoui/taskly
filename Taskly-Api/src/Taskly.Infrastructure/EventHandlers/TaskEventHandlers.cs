using MediatR;
using Microsoft.Extensions.Logging;
using Taskly.Domain.Events;

namespace Taskly.Infrastructure.EventHandlers;

public class TaskCreatedEventHandler : INotificationHandler<TaskCreatedEvent>
{
    private readonly ILogger<TaskCreatedEventHandler> _logger;

    public TaskCreatedEventHandler(ILogger<TaskCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public System.Threading.Tasks.Task Handle(TaskCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Task created: {TaskId} - {Title} at {OccurredOn}", 
            notification.TaskId, notification.Title, notification.OccurredOn);
        
        // Add additional business logic here (e.g., send notifications, update read models, etc.)
        
        return System.Threading.Tasks.Task.CompletedTask;
    }
}

public class TaskCompletedEventHandler : INotificationHandler<TaskCompletedEvent>
{
    private readonly ILogger<TaskCompletedEventHandler> _logger;

    public TaskCompletedEventHandler(ILogger<TaskCompletedEventHandler> logger)
    {
        _logger = logger;
    }

    public System.Threading.Tasks.Task Handle(TaskCompletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Task completed: {TaskId} - {Title} at {OccurredOn}", 
            notification.TaskId, notification.Title, notification.OccurredOn);
        
        // Add additional business logic here (e.g., send notifications, update metrics, etc.)
        
        return System.Threading.Tasks.Task.CompletedTask;
    }
}
