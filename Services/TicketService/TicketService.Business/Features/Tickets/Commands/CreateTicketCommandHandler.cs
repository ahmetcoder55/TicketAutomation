using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;
using TicketService.Entities.Concrete;
using TicketService.Entities.Enums;

namespace TicketService.Business.Features.Tickets.Commands
{
    public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateTicketCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
        {
            var ev = await _unitOfWork.Events.GetByIdAsync(request.CreateTicketDto.EventId, cancellationToken);
            if (ev is null)
                throw new KeyNotFoundException($"Event not found: {request.CreateTicketDto.EventId}");

            var seat = await _unitOfWork.Seats.GetByIdAsync(request.CreateTicketDto.SeatId, cancellationToken);
            if (seat is null)
                throw new KeyNotFoundException($"Seat not found: {request.CreateTicketDto.SeatId}");

            var existing = await _unitOfWork.Tickets.GetFirstOrDefaultAsync(
                t => t.EventId == request.CreateTicketDto.EventId && t.SeatId == request.CreateTicketDto.SeatId, cancellationToken);
            if (existing is not null)
                throw new InvalidOperationException("Bu etkinlik ve koltuk için zaten bir bilet mevcut.");

            var ticket = _mapper.Map<Ticket>(request.CreateTicketDto);
            ticket.Status = TicketStatus.Available;

            await _unitOfWork.Tickets.AddAsync(ticket, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ticket.Id;
        }
    }
}
