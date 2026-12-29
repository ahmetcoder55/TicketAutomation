using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;

namespace TicketService.Business.Features.Seats.Commands
{
    public class UpdateSeatCommandHandler : IRequestHandler<UpdateSeatCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateSeatCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateSeatCommand request, CancellationToken cancellationToken)
        {
            var seat = await _unitOfWork.Seats.GetByIdAsync(request.Dto.Id, cancellationToken);
            if (seat is null) return false;

            _mapper.Map(request.Dto, seat);
            _unitOfWork.Seats.Update(seat);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
