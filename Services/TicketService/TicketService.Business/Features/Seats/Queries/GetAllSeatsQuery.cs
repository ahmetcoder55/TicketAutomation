using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;

namespace TicketService.Business.Features.Seats.Queries
{
    public record GetAllSeatsQuery() : IRequest<IReadOnlyList<SeatDto>>;
   
}
