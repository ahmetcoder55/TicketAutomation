using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace TicketService.Entities.Concrete
{
    public class Event : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal BasePrice { get; set; }

        public Guid VenueId { get; set; }
        public Venue Venue { get; set; } = null!;

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
