using System;
using System.Collections.Generic;
using System.Text;

namespace TicketService.Entities.Enums
{
    public enum TicketStatus
    {
        Available = 1,
        Reserved = 2,
        Sold = 3,
        Cancelled = 4,
        Used = 5
    }
}
