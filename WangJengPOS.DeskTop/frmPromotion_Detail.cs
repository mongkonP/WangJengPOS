using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmPromotion_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Promotion, int> _editor;

    internal frmPromotion_Detail(EntityServiceOperations<Promotion, int> operations, Promotion? entity)
    {
        _editor = new EntityDetailEditor<Promotion, int>(
            operations,
            entity,
            ["PromotionId"],
            false);
        _editor.Initialize(this, "Promotion");
    }

    protected override void SaveData() => _editor.Save(this);
}