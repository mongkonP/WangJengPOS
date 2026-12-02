using System.Windows.Forms;
using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Services;

namespace WangJengPOS.DeskTop;

public sealed class frmSaleReturnPayment : frmDatagrid_base
{
    private readonly EntityGridController<SaleReturnPayment, long> _controller;

    public frmSaleReturnPayment(SaleReturnPaymentService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        var operations = new EntityServiceOperations<SaleReturnPayment, long>(
            service.GetAll,
            service.GetById,
            service.Insert,
            service.Update,
            service.Delete);
        _controller = new EntityGridController<SaleReturnPayment, long>(
            operations,
            entity => entity.SaleReturnPaymentId,
            entity => new frmSaleReturnPayment_Detail(operations, entity),
            true);

        Text = "SaleReturnPayment";
        btnAdd.Enabled = !_controller.IsReadOnly;
        btnEdit.Enabled = !_controller.IsReadOnly;
        btnDelete.Enabled = !_controller.IsReadOnly;
    }

    protected override void ConfigureGrid() => EntityFormSupport.ConfigureGrid(dgv, typeof(SaleReturnPayment));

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