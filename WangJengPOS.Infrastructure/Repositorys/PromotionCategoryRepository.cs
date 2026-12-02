using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class PromotionCategoryRepository : IRepository<PromotionCategory, (int PromotionId, int CategoryId)>
{
    private readonly WangJengPOSDBContext _context;

    public PromotionCategoryRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<PromotionCategory> GetAll() => _context.Set<PromotionCategory>().AsNoTracking().ToList();

    public PromotionCategory? GetById((int PromotionId, int CategoryId) id) => _context.Set<PromotionCategory>().Find(id.PromotionId, id.CategoryId);

    public (int PromotionId, int CategoryId) Insert(PromotionCategory entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<PromotionCategory>().Add(entity);
        _context.SaveChanges();
        return (entity.PromotionId, entity.CategoryId);
    }

    public void Update(PromotionCategory entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<PromotionCategory>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete((int PromotionId, int CategoryId) id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<PromotionCategory>().Remove(entity);
        _context.SaveChanges();
    }
}
