using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmProductBarcode_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<ProductBarcode, long> _editor;

    internal frmProductBarcode_Detail(EntityServiceOperations<ProductBarcode, long> operations, ProductBarcode? entity)
    {
        _editor = new EntityDetailEditor<ProductBarcode, long>(
            operations,
            entity,
            ["ProductBarcodeId"],
            false);
        _editor.Initialize(this, "ProductBarcode");
    }

    protected override void SaveData() => _editor.Save(this);
}