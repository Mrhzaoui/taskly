using FluentValidation;
using Taskly.Application.Common;
using Taskly.Application.DTOs;
using Taskly.Domain.Repositories;

namespace Taskly.Application.Tasks.Commands.UpdateTask;

public record UpdateTaskCommand(Guid Id, string Title, string Description, bool IsCompleted) : ICommand<TaskDto>;

public class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Task ID is required");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");
    }
}

public class UpdateTaskCommandHandler : ICommandHandler<UpdateTaskCommand, TaskDto>
{
    private readonly ITaskRepository _taskRepository;

    public UpdateTaskCommandHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async System.Threading.Tasks.Task<TaskDto> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);
        if (task == null)
            throw new KeyNotFoundException($"Task with ID {request.Id} not found");

        task.UpdateTitle(request.Title);
        task.UpdateDescription(request.Description);
        
        // Handle completion status
        if (request.IsCompleted && !task.IsCompleted)
        {
            task.MarkAsCompleted();
        }
        else if (!request.IsCompleted && task.IsCompleted)
        {
            task.MarkAsIncomplete();
        }

        await _taskRepository.UpdateAsync(task, cancellationToken);

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            CompletedAt = task.CompletedAt,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}
