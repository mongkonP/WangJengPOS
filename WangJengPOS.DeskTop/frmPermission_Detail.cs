using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmPermission_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Permission, int> _editor;

    internal frmPermission_Detail(EntityServiceOperations<Permission, int> operations, Permission? entity)
    {
        _editor = new EntityDetailEditor<Permission, int>(
            operations,
            entity,
            ["PermissionId"],
            false);
        _editor.Initialize(this, "Permission");
    }

    protected override void SaveData() => _editor.Save(this);
}