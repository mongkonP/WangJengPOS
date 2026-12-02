using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class CashRegisterRepository : IRepository<CashRegister, int>
{
    private readonly WangJengPOSDBContext _context;

    public CashRegisterRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<CashRegister> GetAll() => _context.Set<CashRegister>().AsNoTracking().ToList();

    public CashRegister? GetById(int id) => _context.Set<CashRegister>().Find(id);

    public int Insert(CashRegister entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CashRegister>().Add(entity);
        _context.SaveChanges();
        return entity.CashRegisterId;
    }

    public void Update(CashRegister entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CashRegister>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<CashRegister>().Remove(entity);
        _context.SaveChanges();
    }
}
