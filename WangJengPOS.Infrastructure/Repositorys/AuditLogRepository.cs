using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class AuditLogRepository : IRepository<AuditLog, long>
{
    private readonly WangJengPOSDBContext _context;

    public AuditLogRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<AuditLog> GetAll() => _context.Set<AuditLog>().AsNoTracking().ToList();

    public AuditLog? GetById(long id) => _context.Set<AuditLog>().Find(id);

    public long Insert(AuditLog entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<AuditLog>().Add(entity);
        _context.SaveChanges();
        return entity.AuditLogId;
    }

    public void Update(AuditLog entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<AuditLog>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<AuditLog>().Remove(entity);
        _context.SaveChanges();
    }
}
