using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Orders.Queries
{
    public class GetAllTicketOrdersQueryHandler : IRequestHandler<GetAllTicketOrdersQuery, IReadOnlyList<TicketOrderDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTicketOrdersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<TicketOrderDto>> Handle(GetAllTicketOrdersQuery request, CancellationToken cancellationToken)
        {
            var values = await _unitOfWork.TicketOrders.GetAllAsync(null,cancellationToken);

            var returnDtos = _mapper.Map<IReadOnlyList<TicketOrderDto>>(values);

            return returnDtos;
        }
    }
}
