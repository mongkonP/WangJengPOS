using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmStockTransaction_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<StockTransaction, long> _editor;

    internal frmStockTransaction_Detail(EntityServiceOperations<StockTransaction, long> operations, StockTransaction? entity)
    {
        _editor = new EntityDetailEditor<StockTransaction, long>(
            operations,
            entity,
            ["StockTransactionId"],
            true);
        _editor.Initialize(this, "StockTransaction");
    }

    protected override void SaveData() => _editor.Save(this);
}