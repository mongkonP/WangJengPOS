using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class PurchaseOrderService : IService<PurchaseOrder, long>
{
    private readonly IRepository<PurchaseOrder, long> _repository;

    public PurchaseOrderService(IRepository<PurchaseOrder, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<PurchaseOrder> GetAll() => _repository.GetAll();

    public PurchaseOrder? GetById(long id) => _repository.GetById(id);

    public long Insert(PurchaseOrder entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(PurchaseOrder entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
