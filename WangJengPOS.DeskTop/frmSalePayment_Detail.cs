using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmSalePayment_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<SalePayment, long> _editor;

    internal frmSalePayment_Detail(EntityServiceOperations<SalePayment, long> operations, SalePayment? entity)
    {
        _editor = new EntityDetailEditor<SalePayment, long>(
            operations,
            entity,
            ["SalePaymentId"],
            true);
        _editor.Initialize(this, "SalePayment");
    }

    protected override void SaveData() => _editor.Save(this);
}