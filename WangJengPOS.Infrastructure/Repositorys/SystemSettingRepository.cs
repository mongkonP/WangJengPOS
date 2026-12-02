using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class SystemSettingRepository : IRepository<SystemSetting, string>
{
    private readonly WangJengPOSDBContext _context;

    public SystemSettingRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<SystemSetting> GetAll() => _context.Set<SystemSetting>().AsNoTracking().ToList();

    public SystemSetting? GetById(string id) => _context.Set<SystemSetting>().Find(id);

    public string Insert(SystemSetting entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SystemSetting>().Add(entity);
        _context.SaveChanges();
        return entity.SettingKey;
    }

    public void Update(SystemSetting entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<SystemSetting>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(string id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<SystemSetting>().Remove(entity);
        _context.SaveChanges();
    }
}
