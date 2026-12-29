using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Events.Queries
{
    public class GetAllEventsQueryHandler : IRequestHandler<GetAllEventsQuery, IReadOnlyList<EventDto>>
    {
        //Dependeny Injection
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllEventsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<EventDto>> Handle(GetAllEventsQuery request, CancellationToken cancellationToken)
        {
            var values = await _unitOfWork.Events.GetAllAsync(null,cancellationToken);
            return _mapper.Map<IReadOnlyList<EventDto>>(values);
        }
    }
}
