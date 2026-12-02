using System.Windows.Forms;
using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Services;

namespace WangJengPOS.DeskTop;

public sealed class frmUserRole : frmDatagrid_base
{
    private readonly EntityGridController<UserRole, (int UserId, int RoleId)> _controller;

    public frmUserRole(UserRoleService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        var operations = new EntityServiceOperations<UserRole, (int UserId, int RoleId)>(
            service.GetAll,
            service.GetById,
            service.Insert,
            service.Update,
            service.Delete);
        _controller = new EntityGridController<UserRole, (int UserId, int RoleId)>(
            operations,
            entity => (entity.UserId, entity.RoleId),
            entity => new frmUserRole_Detail(operations, entity),
            false);

        Text = "UserRole";
        btnAdd.Enabled = !_controller.IsReadOnly;
        btnEdit.Enabled = !_controller.IsReadOnly;
        btnDelete.Enabled = !_controller.IsReadOnly;
    }

    protected override void ConfigureGrid() => EntityFormSupport.ConfigureGrid(dgv, typeof(UserRole));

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