using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class CashShiftService : IService<CashShift, long>
{
    private readonly IRepository<CashShift, long> _repository;

    public CashShiftService(IRepository<CashShift, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<CashShift> GetAll() => _repository.GetAll();

    public CashShift? GetById(long id) => _repository.GetById(id);

    public long Insert(CashShift entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(CashShift entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
