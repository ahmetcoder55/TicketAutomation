using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Seats.Queries
{
    public class GetAllSeatsQueryHandler : IRequestHandler<GetAllSeatsQuery, IReadOnlyList<SeatDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllSeatsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<SeatDto>> Handle(GetAllSeatsQuery request, CancellationToken cancellationToken)
        {
            var values = await _unitOfWork.Seats.GetAllAsync(null,cancellationToken);

            var returnDtos = _mapper.Map<IReadOnlyList<SeatDto>>(values);

            return returnDtos;
        }
    }
}
