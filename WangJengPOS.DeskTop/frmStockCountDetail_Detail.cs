using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmStockCountDetail_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<StockCountDetail, long> _editor;

    internal frmStockCountDetail_Detail(EntityServiceOperations<StockCountDetail, long> operations, StockCountDetail? entity)
    {
        _editor = new EntityDetailEditor<StockCountDetail, long>(
            operations,
            entity,
            ["StockCountDetailId"],
            true);
        _editor.Initialize(this, "StockCountDetail");
    }

    protected override void SaveData() => _editor.Save(this);
}