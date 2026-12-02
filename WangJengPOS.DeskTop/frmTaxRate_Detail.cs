using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmTaxRate_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<TaxRate, int> _editor;

    internal frmTaxRate_Detail(EntityServiceOperations<TaxRate, int> operations, TaxRate? entity)
    {
        _editor = new EntityDetailEditor<TaxRate, int>(
            operations,
            entity,
            ["TaxRateId"],
            false);
        _editor.Initialize(this, "TaxRate");
    }

    protected override void SaveData() => _editor.Save(this);
}