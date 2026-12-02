using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmSystemSetting_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<SystemSetting, string> _editor;

    internal frmSystemSetting_Detail(EntityServiceOperations<SystemSetting, string> operations, SystemSetting? entity)
    {
        _editor = new EntityDetailEditor<SystemSetting, string>(
            operations,
            entity,
            ["SettingKey"],
            false);
        _editor.Initialize(this, "SystemSetting");
    }

    protected override void SaveData() => _editor.Save(this);
}