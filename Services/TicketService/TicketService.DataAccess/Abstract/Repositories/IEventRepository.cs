using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Abstract.Repositories
{
    public interface IEventRepository:IRepository<Event>
    {
        Task<IReadOnlyList<Event>> GetUpcomingEventsAsync(DateTime fromDate, CancellationToken cancellationToken = default);
        Task<Event?> GetEventWithDetailsAsync(Guid eventId, CancellationToken cancellationToken = default);
    }
}
