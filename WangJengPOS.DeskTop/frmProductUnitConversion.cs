using System.Windows.Forms;
using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Services;

namespace WangJengPOS.DeskTop;

public sealed class frmProductUnitConversion : frmDatagrid_base
{
    private readonly EntityGridController<ProductUnitConversion, long> _controller;

    public frmProductUnitConversion(ProductUnitConversionService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        var operations = new EntityServiceOperations<ProductUnitConversion, long>(
            service.GetAll,
            service.GetById,
            service.Insert,
            service.Update,
            service.Delete);
        _controller = new EntityGridController<ProductUnitConversion, long>(
            operations,
            entity => entity.ProductUnitConversionId,
            entity => new frmProductUnitConversion_Detail(operations, entity),
            false);

        Text = "ProductUnitConversion";
        btnAdd.Enabled = !_controller.IsReadOnly;
        btnEdit.Enabled = !_controller.IsReadOnly;
        btnDelete.Enabled = !_controller.IsReadOnly;
    }

    protected override void ConfigureGrid() => EntityFormSupport.ConfigureGrid(dgv, typeof(ProductUnitConversion));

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