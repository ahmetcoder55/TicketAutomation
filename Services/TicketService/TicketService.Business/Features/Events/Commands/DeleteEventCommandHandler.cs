using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Events.Commands
{
    public class DeleteEventCommandHandler : IRequestHandler<DeleteEventCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteEventCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Events.GetByIdAsync(request.Id,cancellationToken);

            if (entity == null)
            {
                return false;
            }

            _unitOfWork.Events.Delete(entity);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
