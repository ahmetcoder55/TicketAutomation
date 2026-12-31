using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace TicketService.Business.Features.Tickets.Commands
{
    public record DeleteTicketOrderCommand(Guid Id):IRequest<bool>;
    
}
