using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class StockTransactionService : IService<StockTransaction, long>
{
    private readonly IRepository<StockTransaction, long> _repository;

    public StockTransactionService(IRepository<StockTransaction, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<StockTransaction> GetAll() => _repository.GetAll();

    public StockTransaction? GetById(long id) => _repository.GetById(id);

    public long Insert(StockTransaction entity)
    {
        throw new NotSupportedException(
            "Stock transactions can only be written by an atomic inventory posting workflow.");
    }

    public void Update(StockTransaction entity)
    {
        throw new NotSupportedException("Stock transaction history is immutable.");
    }

    public void Delete(long id)
    {
        throw new NotSupportedException("Stock transaction history is immutable.");
    }
}
