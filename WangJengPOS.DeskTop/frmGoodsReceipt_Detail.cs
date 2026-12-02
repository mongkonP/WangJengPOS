using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmGoodsReceipt_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<GoodsReceipt, long> _editor;

    internal frmGoodsReceipt_Detail(EntityServiceOperations<GoodsReceipt, long> operations, GoodsReceipt? entity)
    {
        _editor = new EntityDetailEditor<GoodsReceipt, long>(
            operations,
            entity,
            ["GoodsReceiptId"],
            true);
        _editor.Initialize(this, "GoodsReceipt");
    }

    protected override void SaveData() => _editor.Save(this);
}