using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmStockTransfer_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<StockTransfer, long> _editor;

    internal frmStockTransfer_Detail(EntityServiceOperations<StockTransfer, long> operations, StockTransfer? entity)
    {
        _editor = new EntityDetailEditor<StockTransfer, long>(
            operations,
            entity,
            ["StockTransferId"],
            true);
        _editor.Initialize(this, "StockTransfer");
    }

    protected override void SaveData() => _editor.Save(this);
}