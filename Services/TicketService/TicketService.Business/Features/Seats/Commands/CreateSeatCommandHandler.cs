using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;
using TicketService.Entities.Concrete;

namespace TicketService.Business.Features.Seats.Commands
{
    public class CreateSeatCommandHandler : IRequestHandler<CreateSeatCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateSeatCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateSeatCommand request, CancellationToken cancellationToken)
        {
            var venue = await _unitOfWork.Venues.GetByIdAsync(request.CreateSeatDto.VenueId, cancellationToken);
            if (venue is null)
                throw new KeyNotFoundException($"Venue not found: {request.CreateSeatDto.VenueId}");

            var seat = _mapper.Map<Seat>(request.CreateSeatDto);
            await _unitOfWork.Seats.AddAsync(seat, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return seat.Id;
        }
    }
}
