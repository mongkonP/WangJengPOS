using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmStockBalance_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<StockBalance, long> _editor;

    internal frmStockBalance_Detail(EntityServiceOperations<StockBalance, long> operations, StockBalance? entity)
    {
        _editor = new EntityDetailEditor<StockBalance, long>(
            operations,
            entity,
            ["StockBalanceId"],
            true);
        _editor.Initialize(this, "StockBalance");
    }

    protected override void SaveData() => _editor.Save(this);
}