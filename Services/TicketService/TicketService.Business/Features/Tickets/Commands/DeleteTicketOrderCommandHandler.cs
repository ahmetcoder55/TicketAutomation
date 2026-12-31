using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Tickets.Commands
{
    public class DeleteTicketOrderCommandHandler : IRequestHandler<DeleteTicketOrderCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTicketOrderCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteTicketOrderCommand request, CancellationToken cancellationToken)
        {
            var ticket = await _unitOfWork.Tickets.GetByIdAsync(request.Id,cancellationToken);

            if (ticket == null)
            {
                return false;
            }

            _unitOfWork.Tickets.Delete(ticket);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
