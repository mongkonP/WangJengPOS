using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Repositorys;

namespace WangJengPOS.Infrastructure.Services;

public sealed class UserService : IService<User, int>
{
    private readonly UserRepository _repository;

    public UserService(UserRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<User> GetAll() => _repository.GetAll();

    public User? GetById(int id) => _repository.GetById(id);

    public User? GetByUserName(string userName) => _repository.GetByUserName(userName);

    public User? GetByEmployeeId(int employeeId) => _repository.GetByEmployeeId(employeeId);

    public int Insert(User entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(User entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(int id) => _repository.Delete(id);
}
