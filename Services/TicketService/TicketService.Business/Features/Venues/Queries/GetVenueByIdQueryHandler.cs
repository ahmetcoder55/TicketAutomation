using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Venues.Queries
{
    public class GetVenueByIdQueryHandler : IRequestHandler<GetVenueByIdQuery, VenueDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetVenueByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<VenueDto?> Handle(GetVenueByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Venues.GetByIdAsync(request.Id,cancellationToken);
            return entity is null ? null : _mapper.Map<VenueDto>(entity);
        }
    }
}
