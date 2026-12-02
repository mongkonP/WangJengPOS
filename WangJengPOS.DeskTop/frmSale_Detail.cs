using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmSale_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Sale, long> _editor;

    internal frmSale_Detail(EntityServiceOperations<Sale, long> operations, Sale? entity)
    {
        _editor = new EntityDetailEditor<Sale, long>(
            operations,
            entity,
            ["SaleId"],
            true);
        _editor.Initialize(this, "Sale");
    }

    protected override void SaveData() => _editor.Save(this);
}