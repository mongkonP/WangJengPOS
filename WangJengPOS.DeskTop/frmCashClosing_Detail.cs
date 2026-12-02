using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmCashClosing_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<CashClosing, long> _editor;

    internal frmCashClosing_Detail(EntityServiceOperations<CashClosing, long> operations, CashClosing? entity)
    {
        _editor = new EntityDetailEditor<CashClosing, long>(
            operations,
            entity,
            ["CashClosingId"],
            true);
        _editor.Initialize(this, "CashClosing");
    }

    protected override void SaveData() => _editor.Save(this);
}