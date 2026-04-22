using Microsoft.EntityFrameworkCore;
using SampleApi.Data;
using SampleApi.Models;

namespace SampleApi.Services;

public class EfTodoStore : ITodoStore
{
    private readonly AppDbContext _db;

    public EfTodoStore(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _db.TodoItems.AsNoTracking().OrderBy(t => t.Title).ToListAsync(cancellationToken);

    public async Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _db.TodoItems.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<TodoItem> AddAsync(string title, CancellationToken cancellationToken = default)
    {
        var item = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = title,
            IsComplete = false
        };
        _db.TodoItems.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<bool> UpdateAsync(Guid id, string? title, bool? isComplete, CancellationToken cancellationToken = default)
    {
        var existing = await _db.TodoItems.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (existing is null)
            return false;

        if (title != null)
            existing.Title = title;
        if (isComplete.HasValue)
            existing.IsComplete = isComplete.Value;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.TodoItems.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (existing is null)
            return false;

        _db.TodoItems.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
