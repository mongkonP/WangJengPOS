using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class AuditLogService : IService<AuditLog, long>
{
    private readonly IRepository<AuditLog, long> _repository;

    public AuditLogService(IRepository<AuditLog, long> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<AuditLog> GetAll() => _repository.GetAll();

    public AuditLog? GetById(long id) => _repository.GetById(id);

    public long Insert(AuditLog entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(AuditLog entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(long id) => _repository.Delete(id);
}
