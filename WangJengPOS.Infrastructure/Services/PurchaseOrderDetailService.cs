using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class PurchaseOrderDetailService : IService<PurchaseOrderDetail, long>
{
    private readonly IRepository<PurchaseOrderDetail, long> _repository;

    public PurchaseOrderDetailService(IRepository<PurchaseOrderDetail, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<PurchaseOrderDetail> GetAll() => _repository.GetAll();

    public PurchaseOrderDetail? GetById(long id) => _repository.GetById(id);

    public long Insert(PurchaseOrderDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(PurchaseOrderDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
