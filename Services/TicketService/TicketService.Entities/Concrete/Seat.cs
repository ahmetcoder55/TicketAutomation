using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace TicketService.Entities.Concrete
{
    public class Seat : BaseEntity
    {
        public string Section { get; set; } = string.Empty;
        public string RowNumber { get; set; } = string.Empty;
        public string SeatNumber { get; set; } = string.Empty;

        public Guid VenueId { get; set; }
        public Venue Venue { get; set; } = null!;

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
