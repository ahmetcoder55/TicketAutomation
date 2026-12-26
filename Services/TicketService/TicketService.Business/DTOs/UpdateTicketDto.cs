using TicketService.Entities.Enums;

namespace TicketService.Business.DTOs
{
    public record UpdateTicketDto(
        Guid Id,
        decimal Price,
        TicketStatus Status,
        DateTime? ReservedUntil,
        Guid? TicketOrderId);
}
