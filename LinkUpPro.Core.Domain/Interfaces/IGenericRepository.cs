namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IGenericRepository<Entity, TId> where Entity : class
    {
        Task<Entity> AddAsync(Entity entity);
        Task<List<Entity>> AddRangeAsync(List<Entity> entities);
        Task UpdateAsync(Entity entity, TId id);
        Task DeleteAsync(Entity entity);
        Task<List<Entity>> GetAllList();
        Task<List<Entity>> GetAllListWithInclude(List<string> properties);
        IQueryable<Entity> GetAllQuery();
        IQueryable<Entity> GetAllQueryWithInclude(List<string> properties);
        Task<Entity?> GetByIdAsync(TId id);
    }
}
