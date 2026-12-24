using Microsoft.EntityFrameworkCore;
using TicketService.DataAccess.Abstract.Repositories;
using TicketService.DataAccess.Context;
using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Concrete.Repositories
{
    public class SeatRepository : Repository<Seat,TicketDbContext>, ISeatRepository
    {
        public SeatRepository(TicketDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Seat>> GetSeatsByVenueIdAsync(
            Guid venueId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Seats
                .AsNoTracking()
                .Where(s => s.VenueId == venueId)
                .OrderBy(s => s.Section)
                .ThenBy(s => s.RowNumber)
                .ThenBy(s => s.SeatNumber)
                .ToListAsync(cancellationToken);
        }
    }
}
