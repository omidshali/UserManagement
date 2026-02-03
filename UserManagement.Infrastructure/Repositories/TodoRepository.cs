using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;
using UserManagement.Infrastructure.Persistence;

namespace UserManagement.Infrastructure.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly ApplicationDbContext _context;
        public TodoRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Todo todo, CancellationToken cancellationToken = default)
        {
            await _context.Todos.AddAsync(todo, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var todos = await _context.Todos
                 .Where(t => t.UserId == userId)
                 .ToListAsync(cancellationToken);

            if(todos.Any())
            {
                _context.Todos.RemoveRange(todos);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var todo = await _context.Todos.FindAsync(id, cancellationToken);
            if (todo != null)
            {
                _context.Todos.Remove(todo);
                await _context.SaveChangesAsync(cancellationToken);
            }

        }

        public async Task<IEnumerable<Todo>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.Todos
                 .Where(t => t.UserId == userId)
                 .OrderByDescending(t => t.Created)
                 .ToListAsync(cancellationToken);
        }

        public async Task<Todo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Todos.FindAsync(id, cancellationToken);
        }

        public async Task UpdateAsync(Todo todo, CancellationToken cancellationToken = default)
        {
            _context.Todos.Update(todo);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
