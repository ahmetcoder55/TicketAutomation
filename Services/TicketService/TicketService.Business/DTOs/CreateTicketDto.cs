namespace TicketService.Business.DTOs
{
    public record CreateTicketDto(
        string TicketCode,
        decimal Price,
        Guid EventId,
        Guid SeatId);
}
