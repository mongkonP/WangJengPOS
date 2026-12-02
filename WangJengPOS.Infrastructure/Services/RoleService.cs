using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Repositorys;

namespace WangJengPOS.Infrastructure.Services;

public sealed class RoleService : IService<Role, int>
{
    private readonly RoleRepository _repository;

    public RoleService(RoleRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Role> GetAll() => _repository.GetAll();

    public Role? GetById(int id) => _repository.GetById(id);

    public Role? GetByRoleCode(string roleCode) => _repository.GetByRoleCode(roleCode);

    public int Insert(Role entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(Role entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
