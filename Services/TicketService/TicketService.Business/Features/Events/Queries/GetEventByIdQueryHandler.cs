using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Events.Queries
{
    public class GetEventByIdQueryHandler : IRequestHandler<GetEventByIdQuery, EventDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetEventByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<EventDto?> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Events.GetByIdAsync(request.Id,cancellationToken);
            if (entity == null)
            {
                return null;
            }
            return _mapper.Map<EventDto?>(entity);
        }
    }
}
