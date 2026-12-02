using TORServices.WinForms;
using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.DeskTop;

public sealed class frmAuditLog_Detail : frmDatagrid_Detail
{
    private readonly EntityDetailEditor<AuditLog, long> _editor;

    internal frmAuditLog_Detail(EntityServiceOperations<AuditLog, long> operations, AuditLog? entity)
    {
        _editor = new EntityDetailEditor<AuditLog, long>(
            operations,
            entity,
            ["AuditLogId"],
            true);
        _editor.Initialize(this, "AuditLog");
    }

    protected override void SaveData() => _editor.Save(this);
}