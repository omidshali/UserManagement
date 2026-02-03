using UserManagement.Domain.Enums;
using System;

namespace UserManagement.Domain.Entities
{
    public class Todo
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime? Updated { get; set; }
        public Priority Priority { get; set; } = 0;

        //Foreign Key
        public Guid UserId { get; set; }

        public  User User { get; set; } = null!;

    }

    
}
