using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmUser_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<User, int> _editor;

    internal frmUser_Detail(EntityServiceOperations<User, int> operations, User? entity)
    {
        _editor = new EntityDetailEditor<User, int>(
            operations,
            entity,
            ["UserId"],
            true);
        _editor.Initialize(this, "User");
    }

    protected override void SaveData() => _editor.Save(this);
}