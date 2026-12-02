using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmCustomer_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Customer, long> _editor;

    internal frmCustomer_Detail(EntityServiceOperations<Customer, long> operations, Customer? entity)
    {
        _editor = new EntityDetailEditor<Customer, long>(
            operations,
            entity,
            ["CustomerId"],
            false);
        _editor.Initialize(this, "Customer");
    }

    protected override void SaveData() => _editor.Save(this);
}