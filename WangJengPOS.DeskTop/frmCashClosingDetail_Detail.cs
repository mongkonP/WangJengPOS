using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmCashClosingDetail_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<CashClosingDetail, long> _editor;

    internal frmCashClosingDetail_Detail(EntityServiceOperations<CashClosingDetail, long> operations, CashClosingDetail? entity)
    {
        _editor = new EntityDetailEditor<CashClosingDetail, long>(
            operations,
            entity,
            ["CashClosingDetailId"],
            true);
        _editor.Initialize(this, "CashClosingDetail");
    }

    protected override void SaveData() => _editor.Save(this);
}