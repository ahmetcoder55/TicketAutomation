namespace TicketService.Business.DTOs
{
    public record CreateSeatDto(
        string Section,
        string RowNumber,
        string SeatNumber,
        Guid VenueId);
}
