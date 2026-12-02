using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmUnit_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Unit, int> _editor;

    internal frmUnit_Detail(EntityServiceOperations<Unit, int> operations, Unit? entity)
    {
        _editor = new EntityDetailEditor<Unit, int>(
            operations,
            entity,
            ["UnitId"],
            false);
        _editor.Initialize(this, "Unit");
    }

    protected override void SaveData() => _editor.Save(this);
}