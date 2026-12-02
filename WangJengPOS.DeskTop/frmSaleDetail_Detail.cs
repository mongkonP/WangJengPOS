using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmSaleDetail_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<SaleDetail, long> _editor;

    internal frmSaleDetail_Detail(EntityServiceOperations<SaleDetail, long> operations, SaleDetail? entity)
    {
        _editor = new EntityDetailEditor<SaleDetail, long>(
            operations,
            entity,
            ["SaleDetailId"],
            true);
        _editor.Initialize(this, "SaleDetail");
    }

    protected override void SaveData() => _editor.Save(this);
}