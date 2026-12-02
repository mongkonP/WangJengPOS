using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class SystemSettingService : IService<SystemSetting, string>
{
    private readonly IRepository<SystemSetting, string> _repository;

    public SystemSettingService(IRepository<SystemSetting, string> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<SystemSetting> GetAll() => _repository.GetAll();

    public SystemSetting? GetById(string id) => _repository.GetById(id);

    public string Insert(SystemSetting entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _repository.Insert(entity);
    }

    public void Update(SystemSetting entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _repository.Update(entity);
    }

    public void Delete(string id) => _repository.Delete(id);
}
