using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class StockCountDetailService : IService<StockCountDetail, long>
{
    private readonly IRepository<StockCountDetail, long> _repository;

    public StockCountDetailService(IRepository<StockCountDetail, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<StockCountDetail> GetAll() => _repository.GetAll();

    public StockCountDetail? GetById(long id) => _repository.GetById(id);

    public long Insert(StockCountDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(StockCountDetail entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
