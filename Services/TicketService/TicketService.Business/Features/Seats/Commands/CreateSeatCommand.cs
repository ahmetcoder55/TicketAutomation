using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.Business.Features.Events.Commands;

namespace TicketService.Business.Features.Seats.Commands
{
    public record CreateSeatCommand(CreateSeatDto CreateSeatDto) : IRequest<Guid>;
    
}
