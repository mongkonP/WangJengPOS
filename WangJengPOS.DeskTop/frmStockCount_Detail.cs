using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmStockCount_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<StockCount, long> _editor;

    internal frmStockCount_Detail(EntityServiceOperations<StockCount, long> operations, StockCount? entity)
    {
        _editor = new EntityDetailEditor<StockCount, long>(
            operations,
            entity,
            ["StockCountId"],
            true);
        _editor.Initialize(this, "StockCount");
    }

    protected override void SaveData() => _editor.Save(this);
}