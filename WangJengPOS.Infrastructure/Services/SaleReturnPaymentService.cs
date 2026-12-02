using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class SaleReturnPaymentService : IService<SaleReturnPayment, long>
{
    private readonly IRepository<SaleReturnPayment, long> _repository;

    public SaleReturnPaymentService(IRepository<SaleReturnPayment, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<SaleReturnPayment> GetAll() => _repository.GetAll();

    public SaleReturnPayment? GetById(long id) => _repository.GetById(id);

    public long Insert(SaleReturnPayment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(SaleReturnPayment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
