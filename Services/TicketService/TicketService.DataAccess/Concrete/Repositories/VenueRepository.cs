using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.Repositories;
using TicketService.DataAccess.Context;
using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Concrete.Repositories
{
    public class VenueRepository : Repository<Venue, TicketDbContext>, IVenueRepository
    {
        public VenueRepository(TicketDbContext context) : base(context)
        {
        }

        public async Task<Venue?> GetVenueWithEventsAsync(Guid venueId, CancellationToken cancellationToken = default)
        {
            var values = await _dbSet.
                AsNoTracking().Include(x => x.Events)
                .FirstOrDefaultAsync(x=>x.Id==venueId,cancellationToken);

            return values;
        }
    }
}
