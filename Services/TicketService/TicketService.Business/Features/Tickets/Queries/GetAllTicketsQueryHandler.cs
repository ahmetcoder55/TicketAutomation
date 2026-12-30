using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Tickets.Queries
{
    public class GetAllTicketsQueryHandler : IRequestHandler<GetAllTicketsQuery, IReadOnlyList<TicketDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTicketsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<TicketDto>> Handle(GetAllTicketsQuery request, CancellationToken cancellationToken)
        {
            var values = await _unitOfWork.Tickets.GetAllAsync(null,cancellationToken);
            var returnDtos = _mapper.Map<IReadOnlyList<TicketDto>>(values);

            return returnDtos;
        }
    }
}
