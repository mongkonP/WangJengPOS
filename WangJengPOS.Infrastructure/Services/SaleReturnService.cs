using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class SaleReturnService : IService<SaleReturn, long>
{
    private readonly IRepository<SaleReturn, long> _repository;

    public SaleReturnService(IRepository<SaleReturn, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<SaleReturn> GetAll() => _repository.GetAll();

    public SaleReturn? GetById(long id) => _repository.GetById(id);

    public long Insert(SaleReturn entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(SaleReturn entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
