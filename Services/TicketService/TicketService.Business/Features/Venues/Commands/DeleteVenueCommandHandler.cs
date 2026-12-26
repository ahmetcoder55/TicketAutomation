using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Venues.Commands
{
    public class DeleteVenueCommandHandler : IRequestHandler<DeleteVenueCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteVenueCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteVenueCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Venues.GetByIdAsync(request.Id,cancellationToken);

            if (entity == null)
            {
                return false;
            }
            _unitOfWork.Venues.Delete(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
