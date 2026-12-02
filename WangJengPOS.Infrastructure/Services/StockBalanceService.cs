using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class StockBalanceService : IService<StockBalance, long>
{
    private readonly IRepository<StockBalance, long> _repository;

    public StockBalanceService(IRepository<StockBalance, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<StockBalance> GetAll() => _repository.GetAll();

    public StockBalance? GetById(long id) => _repository.GetById(id);

    public long Insert(StockBalance entity)
    {
        throw new NotSupportedException(
            "Stock balances can only be changed by an atomic inventory posting workflow.");
    }

    public void Update(StockBalance entity)
    {
        throw new NotSupportedException(
            "Stock balances can only be changed by an atomic inventory posting workflow.");
    }

    public void Delete(long id)
    {
        throw new NotSupportedException(
            "Stock balances can only be changed by an atomic inventory posting workflow.");
    }
}
