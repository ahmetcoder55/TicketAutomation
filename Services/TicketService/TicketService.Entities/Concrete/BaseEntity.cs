using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Entities.Abstract;

namespace TicketService.Entities.Concrete
{
    public abstract class BaseEntity : IEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
