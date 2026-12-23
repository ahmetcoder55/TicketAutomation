using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using TicketService.Entities.Enums;

namespace TicketService.Entities.Concrete
{
    public class TicketOrder : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty;
        public Guid BuyerUserId { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
