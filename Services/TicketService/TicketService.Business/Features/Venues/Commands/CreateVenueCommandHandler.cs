using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;
using TicketService.Entities.Concrete;

namespace TicketService.Business.Features.Venues.Commands
{
    public class CreateVenueCommandHandler : IRequestHandler<CreateVenueCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateVenueCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateVenueCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Venue>(request.Dto);
            await _unitOfWork.Venues.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}
