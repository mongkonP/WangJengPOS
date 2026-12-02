using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class PermissionService : IService<Permission, int>
{
    private readonly IRepository<Permission, int> _repository;

    public PermissionService(IRepository<Permission, int> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Permission> GetAll() => _repository.GetAll();

    public Permission? GetById(int id) => _repository.GetById(id);

    public int Insert(Permission entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(Permission entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
