using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmStockTransferDetail_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<StockTransferDetail, long> _editor;

    internal frmStockTransferDetail_Detail(EntityServiceOperations<StockTransferDetail, long> operations, StockTransferDetail? entity)
    {
        _editor = new EntityDetailEditor<StockTransferDetail, long>(
            operations,
            entity,
            ["StockTransferDetailId"],
            true);
        _editor.Initialize(this, "StockTransferDetail");
    }

    protected override void SaveData() => _editor.Save(this);
}