using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;

namespace TicketService.Business.Features.Events.Commands
{
    public record CreateEventCommand(CreateEventDto CreateEventDto) : IRequest<Guid>;
   
}
