using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;

namespace TicketService.Business.Features.Events.Queries
{
    public record GetAllEventsQuery() : IRequest<IReadOnlyList<EventDto>>;
    
}
