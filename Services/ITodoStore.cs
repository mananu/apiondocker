using SampleApi.Models;

namespace SampleApi.Services;

public interface ITodoStore
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TodoItem> AddAsync(string title, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, string? title, bool? isComplete, CancellationToken cancellationToken = default);
    Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}
