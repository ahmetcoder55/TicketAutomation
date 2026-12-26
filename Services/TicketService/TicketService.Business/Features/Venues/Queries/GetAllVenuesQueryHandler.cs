using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Venues.Queries
{
    public class GetAllVenuesQueryHandler : IRequestHandler<GetAllVenuesQuery, IReadOnlyList<VenueDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllVenuesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<VenueDto>> Handle(GetAllVenuesQuery request, CancellationToken cancellationToken)
        {
            var items = await _unitOfWork.Venues.GetAllAsync(null,cancellationToken);
            return _mapper.Map<IReadOnlyList<VenueDto>>(items);
        }
    }
}
