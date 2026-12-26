namespace TicketService.Business.DTOs
{
    public record SeatDto(
        Guid Id,
        string Section,
        string RowNumber,
        string SeatNumber,
        Guid VenueId);
}
