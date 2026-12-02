using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmCashTransaction_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<CashTransaction, long> _editor;

    internal frmCashTransaction_Detail(EntityServiceOperations<CashTransaction, long> operations, CashTransaction? entity)
    {
        _editor = new EntityDetailEditor<CashTransaction, long>(
            operations,
            entity,
            ["CashTransactionId"],
            true);
        _editor.Initialize(this, "CashTransaction");
    }

    protected override void SaveData() => _editor.Save(this);
}