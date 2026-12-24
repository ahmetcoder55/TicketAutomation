using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Abstract.Repositories
{
    public interface ITicketOrderRepository:IRepository<TicketOrder>
    {
        Task<IReadOnlyList<TicketOrder>> GetOrdersByBuyerIdAsync(Guid buyerUserId, CancellationToken cancellationToken = default);
        Task<TicketOrder?> GetOrderWithTicketsAsync(Guid orderId, CancellationToken cancellationToken = default);
    }
}
