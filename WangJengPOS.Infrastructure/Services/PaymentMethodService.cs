using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class PaymentMethodService : IService<PaymentMethod, int>
{
    private readonly IRepository<PaymentMethod, int> _repository;

    public PaymentMethodService(IRepository<PaymentMethod, int> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<PaymentMethod> GetAll() => _repository.GetAll();

    public PaymentMethod? GetById(int id) => _repository.GetById(id);

    public int Insert(PaymentMethod entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(PaymentMethod entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
