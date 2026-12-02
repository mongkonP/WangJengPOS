using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmCustomerGroup_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<CustomerGroup, int> _editor;

    internal frmCustomerGroup_Detail(EntityServiceOperations<CustomerGroup, int> operations, CustomerGroup? entity)
    {
        _editor = new EntityDetailEditor<CustomerGroup, int>(
            operations,
            entity,
            ["CustomerGroupId"],
            false);
        _editor.Initialize(this, "CustomerGroup");
    }

    protected override void SaveData() => _editor.Save(this);
}