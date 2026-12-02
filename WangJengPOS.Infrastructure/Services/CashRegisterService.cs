using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class CashRegisterService : IService<CashRegister, int>
{
    private readonly IRepository<CashRegister, int> _repository;

    public CashRegisterService(IRepository<CashRegister, int> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<CashRegister> GetAll() => _repository.GetAll();

    public CashRegister? GetById(int id) => _repository.GetById(id);

    public int Insert(CashRegister entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(CashRegister entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
