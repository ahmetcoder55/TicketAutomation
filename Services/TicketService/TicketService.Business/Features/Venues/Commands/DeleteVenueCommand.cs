using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace TicketService.Business.Features.Venues.Commands
{
    public record DeleteVenueCommand(Guid Id):IRequest<bool>
    {
    }
}
