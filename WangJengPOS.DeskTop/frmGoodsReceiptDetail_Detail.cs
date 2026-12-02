using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmGoodsReceiptDetail_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<GoodsReceiptDetail, long> _editor;

    internal frmGoodsReceiptDetail_Detail(EntityServiceOperations<GoodsReceiptDetail, long> operations, GoodsReceiptDetail? entity)
    {
        _editor = new EntityDetailEditor<GoodsReceiptDetail, long>(
            operations,
            entity,
            ["GoodsReceiptDetailId"],
            true);
        _editor.Initialize(this, "GoodsReceiptDetail");
    }

    protected override void SaveData() => _editor.Save(this);
}