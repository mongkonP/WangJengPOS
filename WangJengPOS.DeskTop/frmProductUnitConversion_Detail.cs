using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmProductUnitConversion_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<ProductUnitConversion, long> _editor;

    internal frmProductUnitConversion_Detail(EntityServiceOperations<ProductUnitConversion, long> operations, ProductUnitConversion? entity)
    {
        _editor = new EntityDetailEditor<ProductUnitConversion, long>(
            operations,
            entity,
            ["ProductUnitConversionId"],
            false);
        _editor.Initialize(this, "ProductUnitConversion");
    }

    protected override void SaveData() => _editor.Save(this);
}