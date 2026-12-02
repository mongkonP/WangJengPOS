using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmPromotionCategory_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<PromotionCategory, (int PromotionId, int CategoryId)> _editor;

    internal frmPromotionCategory_Detail(EntityServiceOperations<PromotionCategory, (int PromotionId, int CategoryId)> operations, PromotionCategory? entity)
    {
        _editor = new EntityDetailEditor<PromotionCategory, (int PromotionId, int CategoryId)>(
            operations,
            entity,
            ["PromotionId", "CategoryId"],
            false);
        _editor.Initialize(this, "PromotionCategory");
    }

    protected override void SaveData() => _editor.Save(this);
}