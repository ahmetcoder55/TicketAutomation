namespace TicketService.Business.DTOs
{
    public record UpdateVenueDto(
        Guid Id,
        string Name,
        string City,
        string Address,
        int Capacity);
}
