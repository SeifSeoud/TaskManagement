namespace TaskManagement.Domain.Interfaces;

public interface ITaskRepository:IRepository<Domain.Entities.Task>
{
    Task<IEnumerable<Domain.Entities.Task>> GetTasksByStatusAsync(bool isCompleted);
    Task<IEnumerable<Domain.Entities.Task>> GetRecentTasksAsync(int count);
}
