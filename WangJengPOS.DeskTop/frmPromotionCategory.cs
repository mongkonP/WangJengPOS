using System.Windows.Forms;
using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Services;

namespace WangJengPOS.DeskTop;

public sealed class frmPromotionCategory : frmDatagrid_base
{
    private readonly EntityGridController<PromotionCategory, (int PromotionId, int CategoryId)> _controller;

    public frmPromotionCategory(PromotionCategoryService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        var operations = new EntityServiceOperations<PromotionCategory, (int PromotionId, int CategoryId)>(
            service.GetAll,
            service.GetById,
            service.Insert,
            service.Update,
            service.Delete);
        _controller = new EntityGridController<PromotionCategory, (int PromotionId, int CategoryId)>(
            operations,
            entity => (entity.PromotionId, entity.CategoryId),
            entity => new frmPromotionCategory_Detail(operations, entity),
            false);

        Text = "PromotionCategory";
        btnAdd.Enabled = !_controller.IsReadOnly;
        btnEdit.Enabled = !_controller.IsReadOnly;
        btnDelete.Enabled = !_controller.IsReadOnly;
    }

    protected override void ConfigureGrid() => EntityFormSupport.ConfigureGrid(dgv, typeof(PromotionCategory));

    protected override void LoadData() => SetPagedData(_controller.Load());

    protected override void SearchData() => SetPagedData(_controller.Search(txtSearch.Text));

    protected override void AddData()
    {
        _controller.Add(this);
        LoadData();
    }

    protected override void EditData()
    {
        _controller.Edit(dgv, this);
        LoadData();
    }

    protected override void DeleteData()
    {
        _controller.Delete(dgv, this);
        LoadData();
    }
}