using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmWarehouse_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Warehouse, int> _editor;

    internal frmWarehouse_Detail(EntityServiceOperations<Warehouse, int> operations, Warehouse? entity)
    {
        _editor = new EntityDetailEditor<Warehouse, int>(
            operations,
            entity,
            ["WarehouseId"],
            false);
        _editor.Initialize(this, "Warehouse");
    }

    protected override void SaveData() => _editor.Save(this);
}