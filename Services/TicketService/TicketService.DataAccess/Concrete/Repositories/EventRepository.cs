using Microsoft.EntityFrameworkCore;
using TicketService.DataAccess.Abstract.Repositories;
using TicketService.DataAccess.Context;
using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Concrete.Repositories
{
    public class EventRepository : Repository<Event,TicketDbContext>, IEventRepository
    {
        public EventRepository(TicketDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Event>> GetUpcomingEventsAsync(
            DateTime fromDate,
            CancellationToken cancellationToken = default)
        {
            return await _context.Events
                .AsNoTracking()
                .Include(e => e.Venue)
                .Where(e => e.StartDate >= fromDate)
                .OrderBy(e => e.StartDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<Event?> GetEventWithDetailsAsync(Guid eventId, CancellationToken cancellationToken = default)
        {
            return await _context.Events
                .AsNoTracking()
                .Include(e => e.Venue)
                .Include(e => e.Tickets)
                .FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken);
        }
    }
}
