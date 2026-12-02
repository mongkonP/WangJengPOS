using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmProduct_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Product, long> _editor;

    internal frmProduct_Detail(EntityServiceOperations<Product, long> operations, Product? entity)
    {
        _editor = new EntityDetailEditor<Product, long>(
            operations,
            entity,
            ["ProductId"],
            false);
        _editor.Initialize(this, "Product");
    }

    protected override void SaveData() => _editor.Save(this);
}