using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Seats.Commands
{
    public class DeleteSeatCommandHandler : IRequestHandler<DeleteSeatCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteSeatCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteSeatCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Seats.GetByIdAsync(request.Id,cancellationToken);

            if (entity == null)
            {
                return false;
            }

            _unitOfWork.Seats.Delete(entity);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
