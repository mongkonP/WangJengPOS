using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class CashClosingService : IService<CashClosing, long>
{
    private readonly IRepository<CashClosing, long> _repository;

    public CashClosingService(IRepository<CashClosing, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<CashClosing> GetAll() => _repository.GetAll();

    public CashClosing? GetById(long id) => _repository.GetById(id);

    public long Insert(CashClosing entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(CashClosing entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
