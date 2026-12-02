using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmSaleReturnDetail_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<SaleReturnDetail, long> _editor;

    internal frmSaleReturnDetail_Detail(EntityServiceOperations<SaleReturnDetail, long> operations, SaleReturnDetail? entity)
    {
        _editor = new EntityDetailEditor<SaleReturnDetail, long>(
            operations,
            entity,
            ["SaleReturnDetailId"],
            true);
        _editor.Initialize(this, "SaleReturnDetail");
    }

    protected override void SaveData() => _editor.Save(this);
}