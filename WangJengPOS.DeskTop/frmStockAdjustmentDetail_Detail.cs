using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmStockAdjustmentDetail_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<StockAdjustmentDetail, long> _editor;

    internal frmStockAdjustmentDetail_Detail(EntityServiceOperations<StockAdjustmentDetail, long> operations, StockAdjustmentDetail? entity)
    {
        _editor = new EntityDetailEditor<StockAdjustmentDetail, long>(
            operations,
            entity,
            ["StockAdjustmentDetailId"],
            true);
        _editor.Initialize(this, "StockAdjustmentDetail");
    }

    protected override void SaveData() => _editor.Save(this);
}