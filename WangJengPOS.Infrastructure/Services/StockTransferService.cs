using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class StockTransferService : IService<StockTransfer, long>
{
    private readonly IRepository<StockTransfer, long> _repository;

    public StockTransferService(IRepository<StockTransfer, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<StockTransfer> GetAll() => _repository.GetAll();

    public StockTransfer? GetById(long id) => _repository.GetById(id);

    public long Insert(StockTransfer entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(StockTransfer entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
