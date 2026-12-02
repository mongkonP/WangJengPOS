using Microsoft.Extensions.DependencyInjection;
using TORServices.WinForms;

namespace WangJengPOS.DeskTop;

public sealed class frmMain : frmMain_Base
{
    private readonly IServiceScopeFactory _scopeFactory;

    private static readonly Type[] ManagementForms =
    [
        typeof(frmAuditLog),
        typeof(frmCashClosing),
        typeof(frmCashClosingDetail),
        typeof(frmCashRegister),
        typeof(frmCashShift),
        typeof(frmCashTransaction),
        typeof(frmCategory),
        typeof(frmCustomer),
        typeof(frmCustomerGroup),
        typeof(frmEmployee),
        typeof(frmGoodsReceipt),
        typeof(frmGoodsReceiptDetail),
        typeof(frmPaymentMethod),
        typeof(frmPermission),
        typeof(frmProduct),
        typeof(frmProductBarcode),
        typeof(frmProductPrice),
        typeof(frmProductUnitConversion),
        typeof(frmPromotion),
        typeof(frmPromotionCategory),
        typeof(frmPromotionProduct),
        typeof(frmPurchaseOrder),
        typeof(frmPurchaseOrderDetail),
        typeof(frmRole),
        typeof(frmRolePermission),
        typeof(frmSale),
        typeof(frmSaleCancellation),
        typeof(frmSaleDetail),
        typeof(frmSalePayment),
        typeof(frmSaleReturn),
        typeof(frmSaleReturnDetail),
        typeof(frmSaleReturnPayment),
        typeof(frmStockAdjustment),
        typeof(frmStockAdjustmentDetail),
        typeof(frmStockBalance),
        typeof(frmStockCount),
        typeof(frmStockCountDetail),
        typeof(frmStockTransaction),
        typeof(frmStockTransfer),
        typeof(frmStockTransferDetail),
        typeof(frmSupplier),
        typeof(frmSystemSetting),
        typeof(frmTaxRate),
        typeof(frmUnit),
        typeof(frmUser),
        typeof(frmUserRole),
        typeof(frmWarehouse)
    ];

    public frmMain(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        Text = "WangJengPOS";

        mnuSetting.Visible = false;
        mnuCreateDatabase.Enabled = false;
        mnuSeedData.Enabled = false;

        foreach (var formType in ManagementForms)
        {
            var item = new ToolStripMenuItem(formType.Name[3..]);
            item.Click += (_, _) => OpenManagementForm(formType);
            mnuDatabase.DropDownItems.Add(item);
        }
    }

    private void OpenManagementForm(Type formType)
    {
        foreach (Form child in MdiChildren)
        {
            if (child.GetType() == formType)
            {
                child.Activate();
                return;
            }
        }

        var scope = _scopeFactory.CreateScope();
        try
        {
            var form = (Form)ActivatorUtilities.CreateInstance(scope.ServiceProvider, formType);
            form.MdiParent = this;
            form.FormClosed += (_, _) => scope.Dispose();
            form.Show();
        }
        catch (Exception exception)
        {
            scope.Dispose();
            MessageBox.Show(
                this,
                exception.Message,
                "เปิดหน้าจอไม่สำเร็จ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
