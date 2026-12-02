using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmEmployee_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<Employee, int> _editor;

    internal frmEmployee_Detail(EntityServiceOperations<Employee, int> operations, Employee? entity)
    {
        _editor = new EntityDetailEditor<Employee, int>(
            operations,
            entity,
            ["EmployeeId"],
            false);
        _editor.Initialize(this, "Employee");
    }

    protected override void SaveData() => _editor.Save(this);
}