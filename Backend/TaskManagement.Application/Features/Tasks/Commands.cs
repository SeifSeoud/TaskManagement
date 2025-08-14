
using MediatR;
using TaskManagement.Application.Exceptions;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Features.Tasks;

// Create
public record CreateTaskCommand(string Title, string Description) : IRequest<Guid>;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Guid>
{
    private readonly ITaskRepository _repository;

    public CreateTaskCommandHandler(ITaskRepository repository)
        => _repository = repository;

    public async Task<Guid> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = new Domain.Entities.Task
        {
            Title = request.Title,
            Description = request.Description
        };

        await _repository.AddAsync(task);
        return task.Id;
    }
}

// Update
public record UpdateTaskCommand(Guid Id, string Title, string Description) : IRequest;

public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand>
{
    private readonly ITaskRepository _repository;

    public UpdateTaskCommandHandler(ITaskRepository repository)
        => _repository = repository;

    public async Task Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _repository.GetByIdAsync(request.Id);
        if (task == null) throw new NotFoundException(nameof(Domain.Entities.Task), request.Id);

        task.UpdateDetails(request.Title, request.Description);
        await _repository.UpdateAsync(task);
    }
}

// Toggle Status
public record ToggleTaskStatusCommand(Guid Id) : IRequest;

public class ToggleTaskStatusCommandHandler : IRequestHandler<ToggleTaskStatusCommand>
{
    private readonly ITaskRepository _repository;

    public ToggleTaskStatusCommandHandler(ITaskRepository repository)
        => _repository = repository;

    public async Task Handle(ToggleTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await _repository.GetByIdAsync(request.Id);
        if (task == null) throw new NotFoundException(nameof(Domain.Entities.Task), request.Id);

        if (task.IsCompleted) task.MarkAsIncomplete();
        else task.MarkAsComplete();

        await _repository.UpdateAsync(task);
    }
}

// Delete
public record DeleteTaskCommand(Guid Id) : IRequest;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand>
{
    private readonly ITaskRepository _repository;

    public DeleteTaskCommandHandler(ITaskRepository repository)
        => _repository = repository;

    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _repository.GetByIdAsync(request.Id);
        if (task == null) throw new NotFoundException(nameof(Task), request.Id);

        await _repository.DeleteAsync(task);
    }
}
