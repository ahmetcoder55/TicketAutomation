using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Venues.Commands
{
    public class UpdateVenueCommandHandler : IRequestHandler<UpdateVenueCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateVenueCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateVenueCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Venues.GetByIdAsync(request.Dto.Id, cancellationToken);
            if (entity is null) return false;

            _mapper.Map(request.Dto, entity);
            _unitOfWork.Venues.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
