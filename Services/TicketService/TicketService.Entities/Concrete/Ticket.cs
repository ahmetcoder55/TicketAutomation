using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Entities.Enums;

namespace TicketService.Entities.Concrete
{
    public class Ticket : BaseEntity
    {
        public string TicketCode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Available;
        public DateTime? ReservedUntil { get; set; }

        public Guid EventId { get; set; }
        public Event Event { get; set; } = null!;

        public Guid SeatId { get; set; }
        public Seat Seat { get; set; } = null!;

        public Guid? TicketOrderId { get; set; }
        public TicketOrder? TicketOrder { get; set; }
    }
}
