using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmCategory_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Category, int> _editor;

    internal frmCategory_Detail(EntityServiceOperations<Category, int> operations, Category? entity)
    {
        _editor = new EntityDetailEditor<Category, int>(
            operations,
            entity,
            ["CategoryId"],
            false);
        _editor.Initialize(this, "Category");
    }

    protected override void SaveData() => _editor.Save(this);
}