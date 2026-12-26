using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;

namespace TicketService.Business.Features.Venues.Queries
{
    public record GetAllVenuesQuery() : IRequest<IReadOnlyList<VenueDto>>;
}
