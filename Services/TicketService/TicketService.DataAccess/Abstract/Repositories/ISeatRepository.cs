using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Abstract.Repositories
{
    public interface ISeatRepository:IRepository<Seat>
    {
        Task<IReadOnlyList<Seat>> GetSeatsByVenueIdAsync(Guid venueId, CancellationToken cancellationToken = default);
    }
}
