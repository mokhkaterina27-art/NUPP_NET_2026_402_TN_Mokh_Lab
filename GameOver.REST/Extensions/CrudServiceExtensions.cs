using GameOver.Common.Interfaces;

namespace GameOver.REST.Extensions;

public static class CrudServiceExtensions
{
    public static async Task<T?> FindAsync<T>(this ICrudServiceAsync<T> service, Guid id) where T : class
    {
        try
        {
            return await service.ReadAsync(id);
        }
        catch (KeyNotFoundException)
        {
            return null;
        }
    }
}
