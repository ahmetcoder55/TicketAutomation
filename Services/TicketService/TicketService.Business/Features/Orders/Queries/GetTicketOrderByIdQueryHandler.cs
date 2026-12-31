using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Orders.Queries
{
    public class GetTicketOrderByIdQueryHandler : IRequestHandler<GetTicketOrderByIdQuery, TicketOrderDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTicketOrderByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<TicketOrderDto?> Handle(GetTicketOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.TicketOrders.GetByIdAsync(request.Id,cancellationToken);

            if (entity == null)
            {
                return null;
            }

            var returnDto = _mapper.Map<TicketOrderDto>(entity);

            return returnDto;
        }
    }
}
