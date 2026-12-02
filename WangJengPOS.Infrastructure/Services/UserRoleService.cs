using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class UserRoleService : IService<UserRole, (int UserId, int RoleId)>
{
    private readonly IRepository<UserRole, (int UserId, int RoleId)> _repository;

    public UserRoleService(IRepository<UserRole, (int UserId, int RoleId)> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<UserRole> GetAll() => _repository.GetAll();

    public UserRole? GetById((int UserId, int RoleId) id) => _repository.GetById(id);

    public (int UserId, int RoleId) Insert(UserRole entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(UserRole entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete((int UserId, int RoleId) id) => _repository.Delete(id);
}
