namespace GameOver.Infrastructure.Models;

public interface IDbEntity
{
    int Id { get; set; }

    Guid PublicId { get; set; }
}
