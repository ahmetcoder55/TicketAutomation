using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace TicketService.Business.Features.Seats.Commands
{
    public record DeleteSeatCommand(Guid Id) : IRequest<bool>;
    
}
