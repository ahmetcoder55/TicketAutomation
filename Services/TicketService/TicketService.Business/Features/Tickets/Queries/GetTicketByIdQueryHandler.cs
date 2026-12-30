using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Tickets.Queries
{
    public class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, TicketDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTicketByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<TicketDto?> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
        {
            var ticket = await _unitOfWork.Tickets.GetByIdAsync(request.Id,cancellationToken);


            if (ticket == null)
            {
                return null;
            }

            return _mapper.Map<TicketDto>(ticket);
        }
    }
}
