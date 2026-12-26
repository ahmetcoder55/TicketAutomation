namespace TicketService.Business.DTOs
{
    public record UpdateEventDto(
        Guid Id,
        string Title,
        string? Description,
        DateTime StartDate,
        DateTime EndDate,
        decimal BasePrice,
        Guid VenueId);
}
