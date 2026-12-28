using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace TicketService.Business.Features.Events.Commands
{
    public record DeleteEventCommand(Guid Id):IRequest<bool>;
    
}
