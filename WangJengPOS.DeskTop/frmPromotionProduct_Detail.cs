using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmPromotionProduct_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<PromotionProduct, (int PromotionId, long ProductId)> _editor;

    internal frmPromotionProduct_Detail(EntityServiceOperations<PromotionProduct, (int PromotionId, long ProductId)> operations, PromotionProduct? entity)
    {
        _editor = new EntityDetailEditor<PromotionProduct, (int PromotionId, long ProductId)>(
            operations,
            entity,
            ["PromotionId", "ProductId"],
            false);
        _editor.Initialize(this, "PromotionProduct");
    }

    protected override void SaveData() => _editor.Save(this);
}