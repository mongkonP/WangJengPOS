using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class PromotionCategoryService : IService<PromotionCategory, (int PromotionId, int CategoryId)>
{
    private readonly IRepository<PromotionCategory, (int PromotionId, int CategoryId)> _repository;

    public PromotionCategoryService(IRepository<PromotionCategory, (int PromotionId, int CategoryId)> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<PromotionCategory> GetAll() => _repository.GetAll();

    public PromotionCategory? GetById((int PromotionId, int CategoryId) id) => _repository.GetById(id);

    public (int PromotionId, int CategoryId) Insert(PromotionCategory entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(PromotionCategory entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete((int PromotionId, int CategoryId) id) => _repository.Delete(id);
}
