namespace TicketService.Business.DTOs
{
    public record UpdateSeatDto(
        Guid Id,
        string Section,
        string RowNumber,
        string SeatNumber,
        Guid VenueId);
}
