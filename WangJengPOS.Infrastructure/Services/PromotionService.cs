using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class PromotionService : IService<Promotion, int>
{
    private readonly IRepository<Promotion, int> _repository;

    public PromotionService(IRepository<Promotion, int> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Promotion> GetAll() => _repository.GetAll();

    public Promotion? GetById(int id) => _repository.GetById(id);

    public int Insert(Promotion entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(Promotion entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
