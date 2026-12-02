using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class CashTransactionService : IService<CashTransaction, long>
{
    private readonly IRepository<CashTransaction, long> _repository;

    public CashTransactionService(IRepository<CashTransaction, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<CashTransaction> GetAll() => _repository.GetAll();

    public CashTransaction? GetById(long id) => _repository.GetById(id);

    public long Insert(CashTransaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(CashTransaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
