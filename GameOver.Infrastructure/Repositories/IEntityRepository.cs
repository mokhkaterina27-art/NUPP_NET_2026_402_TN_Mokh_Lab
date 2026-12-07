using GameOver.Infrastructure.Models;

namespace GameOver.Infrastructure.Repositories;

public interface IEntityRepository<T> : IRepository<T> where T : class, IDbEntity
{
    Task<T?> GetByPublicIdAsync(Guid publicId);

    Task<IEnumerable<T>> GetPageAsync(int skip, int take);

    Task<int> CountAsync();
}
