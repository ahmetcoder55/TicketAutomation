namespace TicketService.Business.DTOs
{
    public record CreateVenueDto(
        string Name,
        string City,
        string Address,
        int Capacity);
}
