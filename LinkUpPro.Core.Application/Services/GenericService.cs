using AutoMapper;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Interfaces;

namespace LinkUpPro.Core.Application.Services
{
    public class GenericService<DtoModel, Entity, TId> : IGenericService<DtoModel, Entity, TId>
        where DtoModel : class
        where Entity : class
    {
        protected readonly IGenericRepository<Entity, TId> _repository;
        protected readonly IMapper _mapper;

        public GenericService(IGenericRepository<Entity, TId> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public virtual async Task<DtoModel> AddAsync(DtoModel dto)
        {
            var entity = _mapper.Map<Entity>(dto);
            var result = await _repository.AddAsync(entity);
            return _mapper.Map<DtoModel>(result);
        }

        public virtual async Task UpdateAsync(DtoModel dto, TId id)
        {
            var entity = _mapper.Map<Entity>(dto);
            await _repository.UpdateAsync(entity, id);
        }

        public virtual async Task DeleteAsync(TId id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                await _repository.DeleteAsync(entity);
            }
        }

        public virtual async Task<List<DtoModel>> GetAll()
        {
            var list = await _repository.GetAllList();
            return _mapper.Map<List<DtoModel>>(list);
        }

        public virtual async Task<DtoModel?> GetById(TId id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<DtoModel>(entity);
        }
    }
}
