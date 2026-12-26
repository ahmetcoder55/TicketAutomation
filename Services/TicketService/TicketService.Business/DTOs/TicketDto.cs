using TicketService.Entities.Enums;

namespace TicketService.Business.DTOs
{
    public record TicketDto(
        Guid Id,
        string TicketCode,
        decimal Price,
        TicketStatus Status,
        DateTime? ReservedUntil,
        Guid EventId,
        Guid SeatId,
        Guid? TicketOrderId);
}
