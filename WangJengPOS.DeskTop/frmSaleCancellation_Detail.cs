using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmSaleCancellation_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<SaleCancellation, long> _editor;

    internal frmSaleCancellation_Detail(EntityServiceOperations<SaleCancellation, long> operations, SaleCancellation? entity)
    {
        _editor = new EntityDetailEditor<SaleCancellation, long>(
            operations,
            entity,
            ["SaleCancellationId"],
            true);
        _editor.Initialize(this, "SaleCancellation");
    }

    protected override void SaveData() => _editor.Save(this);
}