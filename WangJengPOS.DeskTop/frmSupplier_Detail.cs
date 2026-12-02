using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmSupplier_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Supplier, int> _editor;

    internal frmSupplier_Detail(EntityServiceOperations<Supplier, int> operations, Supplier? entity)
    {
        _editor = new EntityDetailEditor<Supplier, int>(
            operations,
            entity,
            ["SupplierId"],
            false);
        _editor.Initialize(this, "Supplier");
    }

    protected override void SaveData() => _editor.Save(this);
}