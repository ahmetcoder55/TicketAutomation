using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.UnitOfWorks;
using TicketService.Entities.Concrete;
using TicketService.Entities.Enums;

namespace TicketService.Business.Features.Orders.Commands
{
    public class CreateTicketOrderCommandHandler : IRequestHandler<CreateTicketOrderCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateTicketOrderCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateTicketOrderCommand request, CancellationToken cancellationToken)
        {
            var distinctIds = request.CreateTicketOrderDto.TicketIds.Distinct().ToList();
            if (distinctIds.Count == 0)
                throw new ArgumentException("En az bir bilet seçmelisiniz.");

            var tickets = await _unitOfWork.Tickets.GetAllAsync(t => distinctIds.Contains(t.Id), cancellationToken);
            if (tickets.Count != distinctIds.Count)
                throw new KeyNotFoundException("Seçilen biletlerden bazıları bulunamadı.");

            if (tickets.Any(t => t.Status != TicketStatus.Available))
                throw new InvalidOperationException("Seçilen biletlerden en az biri satışa/rezervasyona uygun değil.");

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var order = new TicketOrder
                {
                    OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                    BuyerUserId = request.CreateTicketOrderDto.BuyerUserId,
                    TotalAmount = tickets.Sum(t => t.Price),
                    Status = OrderStatus.Pending
                };

                await _unitOfWork.TicketOrders.AddAsync(order, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var reserveUntil = DateTime.UtcNow.AddMinutes(10);
                foreach (var ticket in tickets)
                {
                    ticket.TicketOrderId = order.Id;
                    ticket.Status = TicketStatus.Reserved;
                    ticket.ReservedUntil = reserveUntil;
                    _unitOfWork.Tickets.Update(ticket);
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return order.Id;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}
