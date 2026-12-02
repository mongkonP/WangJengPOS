using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmPaymentMethod_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<PaymentMethod, int> _editor;

    internal frmPaymentMethod_Detail(EntityServiceOperations<PaymentMethod, int> operations, PaymentMethod? entity)
    {
        _editor = new EntityDetailEditor<PaymentMethod, int>(
            operations,
            entity,
            ["PaymentMethodId"],
            false);
        _editor.Initialize(this, "PaymentMethod");
    }

    protected override void SaveData() => _editor.Save(this);
}