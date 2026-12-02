using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class PromotionRepository : IRepository<Promotion, int>
{
    private readonly WangJengPOSDBContext _context;

    public PromotionRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Promotion> GetAll() => _context.Set<Promotion>().AsNoTracking().ToList();

    public Promotion? GetById(int id) => _context.Set<Promotion>().Find(id);

    public int Insert(Promotion entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Promotion>().Add(entity);
        _context.SaveChanges();
        return entity.PromotionId;
    }

    public void Update(Promotion entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Promotion>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Promotion>().Remove(entity);
        _context.SaveChanges();
    }
}
