using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class SaleDetailService : IService<SaleDetail, long>
{
    private readonly IRepository<SaleDetail, long> _repository;

    public SaleDetailService(IRepository<SaleDetail, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<SaleDetail> GetAll() => _repository.GetAll();

    public SaleDetail? GetById(long id) => _repository.GetById(id);

    public long Insert(SaleDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(SaleDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
