using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class SaleService : IService<Sale, long>
{
    private readonly IRepository<Sale, long> _repository;

    public SaleService(IRepository<Sale, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Sale> GetAll() => _repository.GetAll();

    public Sale? GetById(long id) => _repository.GetById(id);

    public long Insert(Sale entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(Sale entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
