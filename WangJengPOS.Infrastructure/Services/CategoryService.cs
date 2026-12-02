using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class CategoryService : IService<Category, int>
{
    private readonly IRepository<Category, int> _repository;

    public CategoryService(IRepository<Category, int> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<Category> GetAll() => _repository.GetAll();

    public Category? GetById(int id) => _repository.GetById(id);

    public int Insert(Category entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(Category entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
