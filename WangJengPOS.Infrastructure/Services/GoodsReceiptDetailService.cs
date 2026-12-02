using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class GoodsReceiptDetailService : IService<GoodsReceiptDetail, long>
{
    private readonly IRepository<GoodsReceiptDetail, long> _repository;

    public GoodsReceiptDetailService(IRepository<GoodsReceiptDetail, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<GoodsReceiptDetail> GetAll() => _repository.GetAll();

    public GoodsReceiptDetail? GetById(long id) => _repository.GetById(id);

    public long Insert(GoodsReceiptDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(GoodsReceiptDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
