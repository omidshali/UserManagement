using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;

namespace UserManagement.Domain.Interfaces
{
    public interface ITodoRepository
    {
        Task<Todo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Todo>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task AddAsync(Todo todo, CancellationToken cancellationToken = default);
        Task UpdateAsync(Todo todo, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default); //we can undo deleted todo
        Task DeleteAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
