using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class SaleReturnDetailService : IService<SaleReturnDetail, long>
{
    private readonly IRepository<SaleReturnDetail, long> _repository;

    public SaleReturnDetailService(IRepository<SaleReturnDetail, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<SaleReturnDetail> GetAll() => _repository.GetAll();

    public SaleReturnDetail? GetById(long id) => _repository.GetById(id);

    public long Insert(SaleReturnDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(SaleReturnDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
