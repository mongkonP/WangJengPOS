using TORServices.WinForms;

namespace WangJengPOS.DeskTop;

public sealed class frmLogin : frmLogin_Base
{
    public frmLogin(Func<string, string, bool>? authenticationHandler = null)
    {
        Text = "WangJengPOS Login";
        AuthenticationHandler = authenticationHandler;
    }
}
