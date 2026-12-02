using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmCashShift_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<CashShift, long> _editor;

    internal frmCashShift_Detail(EntityServiceOperations<CashShift, long> operations, CashShift? entity)
    {
        _editor = new EntityDetailEditor<CashShift, long>(
            operations,
            entity,
            ["CashShiftId"],
            true);
        _editor.Initialize(this, "CashShift");
    }

    protected override void SaveData() => _editor.Save(this);
}