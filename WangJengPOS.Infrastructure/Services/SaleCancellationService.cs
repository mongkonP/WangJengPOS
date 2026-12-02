using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class SaleCancellationService : IService<SaleCancellation, long>
{
    private readonly IRepository<SaleCancellation, long> _repository;

    public SaleCancellationService(IRepository<SaleCancellation, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<SaleCancellation> GetAll() => _repository.GetAll();

    public SaleCancellation? GetById(long id) => _repository.GetById(id);

    public long Insert(SaleCancellation entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(SaleCancellation entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
