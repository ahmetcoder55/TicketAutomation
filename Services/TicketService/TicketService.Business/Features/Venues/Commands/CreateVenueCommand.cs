using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;

namespace TicketService.Business.Features.Venues.Commands
{
    public record CreateVenueCommand(CreateVenueDto Dto) : IRequest<Guid>;
}
