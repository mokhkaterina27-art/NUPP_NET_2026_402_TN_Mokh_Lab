using GameOver.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace GameOver.Infrastructure.Repositories;

public class Repository<T> : IEntityRepository<T> where T : class, IDbEntity
{
    public Repository(GameOverContext context)
    {
        Context = context;
    }

    protected GameOverContext Context { get; }

    protected DbSet<T> Set => Context.Set<T>();

    public async Task<T> GetByIdAsync(int id)
    {
        return await Query().FirstOrDefaultAsync(e => e.Id == id)
               ?? throw new KeyNotFoundException($"{typeof(T).Name} з Id {id} не знайдено.");
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await Query().OrderBy(e => e.Id).ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await Set.AddAsync(entity);
        await SaveChangesAsync();
    }

    public async Task Update(T entity)
    {
        Set.Update(entity);
        await SaveChangesAsync();
    }

    public async Task Delete(T entity)
    {
        Set.Remove(entity);
        await SaveChangesAsync();
    }

    public Task<T?> GetByPublicIdAsync(Guid publicId)
    {
        return Query().FirstOrDefaultAsync(e => e.PublicId == publicId);
    }

    public async Task<IEnumerable<T>> GetPageAsync(int skip, int take)
    {
        return await Query().OrderBy(e => e.Id).Skip(skip).Take(take).ToListAsync();
    }

    public Task<int> CountAsync() => Set.CountAsync();

    protected virtual IQueryable<T> Query() => Set.AsNoTracking();

    private async Task SaveChangesAsync()
    {
        try
        {
            await Context.SaveChangesAsync();
        }
        finally
        {
            Context.ChangeTracker.Clear();
        }
    }
}
