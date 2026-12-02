using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class CashClosingDetailService : IService<CashClosingDetail, long>
{
    private readonly IRepository<CashClosingDetail, long> _repository;

    public CashClosingDetailService(IRepository<CashClosingDetail, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<CashClosingDetail> GetAll() => _repository.GetAll();

    public CashClosingDetail? GetById(long id) => _repository.GetById(id);

    public long Insert(CashClosingDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(CashClosingDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
