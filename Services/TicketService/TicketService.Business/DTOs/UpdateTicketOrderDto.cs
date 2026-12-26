using TicketService.Entities.Enums;

namespace TicketService.Business.DTOs
{
    public record UpdateTicketOrderDto(
        Guid Id,
        OrderStatus Status);
}
