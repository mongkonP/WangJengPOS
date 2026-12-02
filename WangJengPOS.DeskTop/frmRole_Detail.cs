using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmRole_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Role, int> _editor;

    internal frmRole_Detail(EntityServiceOperations<Role, int> operations, Role? entity)
    {
        _editor = new EntityDetailEditor<Role, int>(
            operations,
            entity,
            ["RoleId"],
            false);
        _editor.Initialize(this, "Role");
    }

    protected override void SaveData() => _editor.Save(this);
}