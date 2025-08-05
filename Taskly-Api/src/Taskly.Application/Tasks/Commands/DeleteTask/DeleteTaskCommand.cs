using FluentValidation;
using Taskly.Application.Common;
using Taskly.Domain.Repositories;

namespace Taskly.Application.Tasks.Commands.DeleteTask;

public record DeleteTaskCommand(Guid Id) : ICommand;

public class DeleteTaskCommandValidator : AbstractValidator<DeleteTaskCommand>
{
    public DeleteTaskCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Task ID is required");
    }
}

public class DeleteTaskCommandHandler : ICommandHandler<DeleteTaskCommand>
{
    private readonly ITaskRepository _taskRepository;

    public DeleteTaskCommandHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async System.Threading.Tasks.Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);
        if (task == null)
            throw new KeyNotFoundException($"Task with ID {request.Id} not found");

        await _taskRepository.DeleteAsync(request.Id, cancellationToken);
    }
}
