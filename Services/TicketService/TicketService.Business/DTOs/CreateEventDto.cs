namespace TicketService.Business.DTOs
{
    public record CreateEventDto(
        string Title,
        string? Description,
        DateTime StartDate,
        DateTime EndDate,
        decimal BasePrice,
        Guid VenueId);
}
