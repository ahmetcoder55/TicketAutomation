namespace TicketService.Business.DTOs
{
    public record CreateTicketOrderDto(
        Guid BuyerUserId,
        IReadOnlyList<Guid> TicketIds);
}
