using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Abstract.Repositories
{
    public interface ITicketRepository:IRepository<Ticket>
    {
        Task<IReadOnlyList<Ticket>> GetAvailableTicketsByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
        Task<Ticket?> GetTicketByCodeAsync(string ticketCode, CancellationToken cancellationToken = default);
    }
}
