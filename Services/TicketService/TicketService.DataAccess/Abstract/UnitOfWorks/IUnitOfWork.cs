using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.Repositories;

namespace TicketService.DataAccess.Abstract.UnitOfWorks
{
    public interface IUnitOfWork:IAsyncDisposable
    {
        IVenueRepository Venues { get; }
        IEventRepository Events { get; }
        ISeatRepository Seats { get; }
        ITicketRepository Tickets { get; }
        ITicketOrderRepository TicketOrders { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
