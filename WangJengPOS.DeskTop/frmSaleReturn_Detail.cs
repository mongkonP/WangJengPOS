using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmSaleReturn_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<SaleReturn, long> _editor;

    internal frmSaleReturn_Detail(EntityServiceOperations<SaleReturn, long> operations, SaleReturn? entity)
    {
        _editor = new EntityDetailEditor<SaleReturn, long>(
            operations,
            entity,
            ["SaleReturnId"],
            true);
        _editor.Initialize(this, "SaleReturn");
    }

    protected override void SaveData() => _editor.Save(this);
}