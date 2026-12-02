using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class PromotionProductRepository : IRepository<PromotionProduct, (int PromotionId, long ProductId)>
{
    private readonly WangJengPOSDBContext _context;

    public PromotionProductRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<PromotionProduct> GetAll() => _context.Set<PromotionProduct>().AsNoTracking().ToList();

    public PromotionProduct? GetById((int PromotionId, long ProductId) id) => _context.Set<PromotionProduct>().Find(id.PromotionId, id.ProductId);

    public (int PromotionId, long ProductId) Insert(PromotionProduct entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<PromotionProduct>().Add(entity);
        _context.SaveChanges();
        return (entity.PromotionId, entity.ProductId);
    }

    public void Update(PromotionProduct entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<PromotionProduct>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete((int PromotionId, long ProductId) id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<PromotionProduct>().Remove(entity);
        _context.SaveChanges();
    }
}
