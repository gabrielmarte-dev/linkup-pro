namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IGenericService<DtoModel, Entity, TId>
        where DtoModel : class
        where Entity : class
    {
        Task<DtoModel> AddAsync(DtoModel dto);
        Task UpdateAsync(DtoModel dto, TId id);
        Task DeleteAsync(TId id);
        Task<List<DtoModel>> GetAll();
        Task<DtoModel?> GetById(TId id);
    }
}
