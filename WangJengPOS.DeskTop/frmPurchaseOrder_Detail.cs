using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmPurchaseOrder_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<PurchaseOrder, long> _editor;

    internal frmPurchaseOrder_Detail(EntityServiceOperations<PurchaseOrder, long> operations, PurchaseOrder? entity)
    {
        _editor = new EntityDetailEditor<PurchaseOrder, long>(
            operations,
            entity,
            ["PurchaseOrderId"],
            true);
        _editor.Initialize(this, "PurchaseOrder");
    }

    protected override void SaveData() => _editor.Save(this);
}