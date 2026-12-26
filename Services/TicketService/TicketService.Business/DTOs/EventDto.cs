namespace TicketService.Business.DTOs
{
    public record EventDto(
        Guid Id,
        string Title,
        string? Description,
        DateTime StartDate,
        DateTime EndDate,
        decimal BasePrice,
        Guid VenueId,
        string VenueName);
}
