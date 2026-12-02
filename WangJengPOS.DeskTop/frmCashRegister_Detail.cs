using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmCashRegister_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<CashRegister, int> _editor;

    internal frmCashRegister_Detail(EntityServiceOperations<CashRegister, int> operations, CashRegister? entity)
    {
        _editor = new EntityDetailEditor<CashRegister, int>(
            operations,
            entity,
            ["CashRegisterId"],
            false);
        _editor.Initialize(this, "CashRegister");
    }

    protected override void SaveData() => _editor.Save(this);
}