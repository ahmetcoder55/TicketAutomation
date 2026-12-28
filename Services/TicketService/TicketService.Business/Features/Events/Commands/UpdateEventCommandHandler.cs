using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;
using TicketService.Entities.Concrete;

namespace TicketService.Business.Features.Events.Commands
{
    public class UpdateEventCommandHandler : IRequestHandler<UpdateEventCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateEventCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateEventCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Events.GetByIdAsync(request.UpdateEventDto.Id, cancellationToken);

            if (entity == null)
            {
                return false;
            }

            _mapper.Map(request.UpdateEventDto, entity);
            _unitOfWork.Events.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;

        }
    }
}
