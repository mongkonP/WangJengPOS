using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmSaleReturnPayment_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<SaleReturnPayment, long> _editor;

    internal frmSaleReturnPayment_Detail(EntityServiceOperations<SaleReturnPayment, long> operations, SaleReturnPayment? entity)
    {
        _editor = new EntityDetailEditor<SaleReturnPayment, long>(
            operations,
            entity,
            ["SaleReturnPaymentId"],
            true);
        _editor.Initialize(this, "SaleReturnPayment");
    }

    protected override void SaveData() => _editor.Save(this);
}