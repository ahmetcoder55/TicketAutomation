using System;
using System.Collections.Generic;
using System.Text;

namespace TicketService.Business.DTOs
{
    public record VenueDto(
         Guid Id,
         string Name,
         string City,
         string Address,
         int Capacity,
         DateTime CreatedAt);
}
