using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;

namespace TicketService.Business.Features.Tickets.Queries
{
    public record GetAllTicketsQuery() : IRequest<IReadOnlyList<TicketDto>>;
    
}
