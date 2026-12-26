using Microsoft.EntityFrameworkCore.Storage;
using TicketService.DataAccess.Abstract.Repositories;
using TicketService.DataAccess.Abstract.UnitOfWorks;
using TicketService.DataAccess.Concrete.Repositories;
using TicketService.DataAccess.Context;

namespace TicketService.DataAccess.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TicketDbContext _context;
        private IDbContextTransaction? _transaction;

        private IVenueRepository? _venues;
        private IEventRepository? _events;
        private ISeatRepository? _seats;
        private ITicketRepository? _tickets;
        private ITicketOrderRepository? _ticketOrders;

        public UnitOfWork(TicketDbContext context)
        {
            _context = context;
        }

        public IVenueRepository Venues => _venues ??= new VenueRepository(_context);
        public IEventRepository Events => _events ??= new EventRepository(_context);
        public ISeatRepository Seats => _seats ??= new SeatRepository(_context);
        public ITicketRepository Tickets => _tickets ??= new TicketRepository(_context);
        public ITicketOrderRepository TicketOrders => _ticketOrders ??= new TicketOrderRepository(_context);

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction is not null)
            {
                await _transaction.CommitAsync(cancellationToken);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction is not null)
            {
                await _transaction.RollbackAsync(cancellationToken);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction is not null)
            {
                await _transaction.DisposeAsync();
            }

            await _context.DisposeAsync();
        }
    }
}