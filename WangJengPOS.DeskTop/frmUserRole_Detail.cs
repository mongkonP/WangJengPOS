using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmUserRole_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<UserRole, (int UserId, int RoleId)> _editor;

    internal frmUserRole_Detail(EntityServiceOperations<UserRole, (int UserId, int RoleId)> operations, UserRole? entity)
    {
        _editor = new EntityDetailEditor<UserRole, (int UserId, int RoleId)>(
            operations,
            entity,
            ["UserId", "RoleId"],
            false);
        _editor.Initialize(this, "UserRole");
    }

    protected override void SaveData() => _editor.Save(this);
}