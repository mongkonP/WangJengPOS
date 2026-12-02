using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class StockTransferDetailService : IService<StockTransferDetail, long>
{
    private readonly IRepository<StockTransferDetail, long> _repository;

    public StockTransferDetailService(IRepository<StockTransferDetail, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<StockTransferDetail> GetAll() => _repository.GetAll();

    public StockTransferDetail? GetById(long id) => _repository.GetById(id);

    public long Insert(StockTransferDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(StockTransferDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
