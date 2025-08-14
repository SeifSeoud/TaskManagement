using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
        => _context = context;

    public async Task<Domain.Entities.Task?> GetByIdAsync(Guid id)
        => await _context.Tasks.FindAsync(id);

    public async Task<IEnumerable<Domain.Entities.Task>> GetAllAsync()
        => await _context.Tasks.ToListAsync();

    public async Task<IEnumerable<Domain.Entities.Task>> GetTasksByStatusAsync(bool isCompleted)
        => await _context.Tasks.Where(t => t.IsCompleted == isCompleted).ToListAsync();

    public async Task AddAsync(Domain.Entities.Task entity)
    {
        await _context.Tasks.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Domain.Entities.Task entity)
    {
        _context.Tasks.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Domain.Entities.Task entity)
    {
        _context.Tasks.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public Task<IEnumerable<Domain.Entities.Task>> GetRecentTasksAsync(int count)
    {
        throw new NotImplementedException();
    }
}
