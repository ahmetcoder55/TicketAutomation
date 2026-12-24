using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Abstract.Repositories
{
    public interface IVenueRepository:IRepository<Venue>
    {
        Task<Venue?> GetVenueWithEventsAsync(Guid venueId, CancellationToken cancellationToken = default);
    }
}
