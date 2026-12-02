using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class SalePaymentService : IService<SalePayment, long>
{
    private readonly IRepository<SalePayment, long> _repository;

    public SalePaymentService(IRepository<SalePayment, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<SalePayment> GetAll() => _repository.GetAll();

    public SalePayment? GetById(long id) => _repository.GetById(id);

    public long Insert(SalePayment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(SalePayment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
