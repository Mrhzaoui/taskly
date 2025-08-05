using Taskly.Domain.Entities;
using DomainTask = Taskly.Domain.Entities.Task;

namespace Taskly.Domain.Repositories;

public interface ITaskRepository
{
    System.Threading.Tasks.Task<DomainTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IEnumerable<DomainTask>> GetAllAsync(CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<DomainTask> AddAsync(DomainTask task, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task UpdateAsync(DomainTask task, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
