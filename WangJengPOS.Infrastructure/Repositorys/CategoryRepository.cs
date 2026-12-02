using Microsoft.EntityFrameworkCore;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Repositorys;

public sealed class CategoryRepository : IRepository<Category, int>
{
    private readonly WangJengPOSDBContext _context;

    public CategoryRepository(WangJengPOSDBContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public List<Category> GetAll() => _context.Set<Category>().AsNoTracking().ToList();

    public Category? GetById(int id) => _context.Set<Category>().Find(id);

    public int Insert(Category entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Category>().Add(entity);
        _context.SaveChanges();
        return entity.CategoryId;
    }

    public void Update(Category entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _context.Set<Category>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _context.Set<Category>().Remove(entity);
        _context.SaveChanges();
    }
}
