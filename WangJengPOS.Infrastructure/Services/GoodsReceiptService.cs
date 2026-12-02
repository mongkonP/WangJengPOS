using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class GoodsReceiptService : IService<GoodsReceipt, long>
{
    private readonly IRepository<GoodsReceipt, long> _repository;

    public GoodsReceiptService(IRepository<GoodsReceipt, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<GoodsReceipt> GetAll() => _repository.GetAll();

    public GoodsReceipt? GetById(long id) => _repository.GetById(id);

    public long Insert(GoodsReceipt entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(GoodsReceipt entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
