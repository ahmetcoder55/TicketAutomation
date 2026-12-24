using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.Repositories;
using TicketService.DataAccess.Context;
using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Concrete.Repositories
{
    public class TicketRepository : Repository<Ticket,TicketDbContext>, ITicketRepository
    {
        public TicketRepository(TicketDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Ticket>> GetAvailableTicketsByEventIdAsync(
            Guid eventId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Tickets
                .AsNoTracking()
                .Include(t => t.Seat)
                .Where(t => t.EventId == eventId && t.Status == Entities.Enums.TicketStatus.Available)
                .ToListAsync(cancellationToken);
        }

        public async Task<Ticket?> GetTicketByCodeAsync(
            string ticketCode,
            CancellationToken cancellationToken = default)
        {
            return await _context.Tickets
                .AsNoTracking()
                .Include(t => t.Event)
                .Include(t => t.Seat)
                .FirstOrDefaultAsync(t => t.TicketCode == ticketCode, cancellationToken);
        }
    }
}
