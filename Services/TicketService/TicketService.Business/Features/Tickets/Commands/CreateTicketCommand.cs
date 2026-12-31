using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;

namespace TicketService.Business.Features.Tickets.Commands
{
    public record CreateTicketCommand(CreateTicketDto CreateTicketDto) : IRequest<Guid>;
   
}
