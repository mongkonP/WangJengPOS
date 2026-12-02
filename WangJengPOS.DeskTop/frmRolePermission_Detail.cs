using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmRolePermission_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<RolePermission, (int RoleId, int PermissionId)> _editor;

    internal frmRolePermission_Detail(EntityServiceOperations<RolePermission, (int RoleId, int PermissionId)> operations, RolePermission? entity)
    {
        _editor = new EntityDetailEditor<RolePermission, (int RoleId, int PermissionId)>(
            operations,
            entity,
            ["RoleId", "PermissionId"],
            false);
        _editor.Initialize(this, "RolePermission");
    }

    protected override void SaveData() => _editor.Save(this);
}