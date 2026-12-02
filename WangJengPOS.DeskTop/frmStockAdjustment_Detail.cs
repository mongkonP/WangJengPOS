using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmStockAdjustment_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<StockAdjustment, long> _editor;

    internal frmStockAdjustment_Detail(EntityServiceOperations<StockAdjustment, long> operations, StockAdjustment? entity)
    {
        _editor = new EntityDetailEditor<StockAdjustment, long>(
            operations,
            entity,
            ["StockAdjustmentId"],
            true);
        _editor.Initialize(this, "StockAdjustment");
    }

    protected override void SaveData() => _editor.Save(this);
}