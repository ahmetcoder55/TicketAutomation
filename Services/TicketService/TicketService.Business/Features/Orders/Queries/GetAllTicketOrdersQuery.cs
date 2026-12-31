using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;

namespace TicketService.Business.Features.Orders.Queries
{
    public record GetAllTicketOrdersQuery() : IRequest<IReadOnlyList<TicketOrderDto>>;
    
}
