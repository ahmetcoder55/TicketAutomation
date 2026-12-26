using TicketService.Entities.Enums;

namespace TicketService.Business.DTOs
{
    public record TicketOrderDto(
        Guid Id,
        string OrderNumber,
        Guid BuyerUserId,
        decimal TotalAmount,
        OrderStatus Status,
        DateTime CreatedAt);
}
