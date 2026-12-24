using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.Repositories;
using TicketService.DataAccess.Context;
using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Concrete.Repositories
{
    public class TicketOrderRepository : Repository<TicketOrder,TicketDbContext>, ITicketOrderRepository
    {
        public TicketOrderRepository(TicketDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<TicketOrder>> GetOrdersByBuyerIdAsync(
            Guid buyerUserId,
            CancellationToken cancellationToken = default)
        {
            return await _context.TicketOrders
                .AsNoTracking()
                .Include(o => o.Tickets)
                .Where(o => o.BuyerUserId == buyerUserId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<TicketOrder?> GetOrderWithTicketsAsync(
            Guid orderId,
            CancellationToken cancellationToken = default)
        {
            return await _context.TicketOrders
                .AsNoTracking()
                .Include(o => o.Tickets)
                    .ThenInclude(t => t.Seat)
                .Include(o => o.Tickets)
                    .ThenInclude(t => t.Event)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
        }
    }
}
