using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class CashTransactionRepository : IRepository<CashTransaction, long>
{
    private readonly WangJengPOSDBContext _context;

    public CashTransactionRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<CashTransaction> GetAll() => _context.Set<CashTransaction>().AsNoTracking().ToList();

    public CashTransaction? GetById(long id) => _context.Set<CashTransaction>().Find(id);

    public long Insert(CashTransaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CashTransaction>().Add(entity);
        _context.SaveChanges();
        return entity.CashTransactionId;
    }

    public void Update(CashTransaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<CashTransaction>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(long id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<CashTransaction>().Remove(entity);
        _context.SaveChanges();
    }
}
