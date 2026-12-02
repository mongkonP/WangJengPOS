using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class TaxRateService : IService<TaxRate, int>
{
    private readonly IRepository<TaxRate, int> _repository;

    public TaxRateService(IRepository<TaxRate, int> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<TaxRate> GetAll() => _repository.GetAll();

    public TaxRate? GetById(int id) => _repository.GetById(id);

    public int Insert(TaxRate entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(TaxRate entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
