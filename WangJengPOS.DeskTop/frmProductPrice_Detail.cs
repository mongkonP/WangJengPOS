using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmProductPrice_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<ProductPrice, long> _editor;

    internal frmProductPrice_Detail(EntityServiceOperations<ProductPrice, long> operations, ProductPrice? entity)
    {
        _editor = new EntityDetailEditor<ProductPrice, long>(
            operations,
            entity,
            ["ProductPriceId"],
            false);
        _editor.Initialize(this, "ProductPrice");
    }

    protected override void SaveData() => _editor.Save(this);
}