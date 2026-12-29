using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Seats.Queries
{
    public class GetSeatByIdQueryHandler : IRequestHandler<GetSeatByIdQuery, SeatDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetSeatByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<SeatDto?> Handle(GetSeatByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Seats.GetByIdAsync(request.Id,cancellationToken);

            if (entity == null)
            {
                return null;
            }

            return _mapper.Map<SeatDto>(entity);
        }
    }
}
