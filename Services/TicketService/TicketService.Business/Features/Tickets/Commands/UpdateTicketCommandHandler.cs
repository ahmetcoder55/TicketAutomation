using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Tickets.Commands
{
    public class UpdateTicketCommandHandler : IRequestHandler<UpdateTicketCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateTicketCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Tickets.GetByIdAsync(request.UpdateTicketDto.Id,cancellationToken);

            if (entity == null)
            {
                return false;
            }

            _mapper.Map(request.UpdateTicketDto,entity);

            _unitOfWork.Tickets.Update(entity);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
