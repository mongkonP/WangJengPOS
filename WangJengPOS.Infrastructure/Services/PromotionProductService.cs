using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class PromotionProductService : IService<PromotionProduct, (int PromotionId, long ProductId)>
{
    private readonly IRepository<PromotionProduct, (int PromotionId, long ProductId)> _repository;

    public PromotionProductService(IRepository<PromotionProduct, (int PromotionId, long ProductId)> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<PromotionProduct> GetAll() => _repository.GetAll();

    public PromotionProduct? GetById((int PromotionId, long ProductId) id) => _repository.GetById(id);

    public (int PromotionId, long ProductId) Insert(PromotionProduct entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(PromotionProduct entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete((int PromotionId, long ProductId) id) => _repository.Delete(id);
}
