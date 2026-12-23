using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using TicketService.Entities.Abstract;

namespace TicketService.DataAccess.Abstract.Repositories
{
    public interface IRepository<T> where T:class,IEntity,new()
    {
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default);
        Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
        Task AddAsync(T entity, CancellationToken cancellationToken = default);
        void Update(T entity);
        void Delete(T entity);
    }
}
