using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;

namespace TicketService.Business.Features.Orders.Commands
{
    public record CreateTicketOrderCommand(CreateTicketOrderDto CreateTicketOrderDto) : IRequest<Guid>;
    
}
