using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class RolePermissionService : IService<RolePermission, (int RoleId, int PermissionId)>
{
    private readonly IRepository<RolePermission, (int RoleId, int PermissionId)> _repository;

    public RolePermissionService(IRepository<RolePermission, (int RoleId, int PermissionId)> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<RolePermission> GetAll() => _repository.GetAll();

    public RolePermission? GetById((int RoleId, int PermissionId) id) => _repository.GetById(id);

    public (int RoleId, int PermissionId) Insert(RolePermission entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(RolePermission entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete((int RoleId, int PermissionId) id) => _repository.Delete(id);
}
