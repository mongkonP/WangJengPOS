using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmPurchaseOrderDetail_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<PurchaseOrderDetail, long> _editor;

    internal frmPurchaseOrderDetail_Detail(EntityServiceOperations<PurchaseOrderDetail, long> operations, PurchaseOrderDetail? entity)
    {
        _editor = new EntityDetailEditor<PurchaseOrderDetail, long>(
            operations,
            entity,
            ["PurchaseOrderDetailId"],
            true);
        _editor.Initialize(this, "PurchaseOrderDetail");
    }

    protected override void SaveData() => _editor.Save(this);
}