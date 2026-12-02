using Microsoft.Extensions.DependencyInjection;
using WangJengPOS.Infrastructure;
using WangJengPOS.Infrastructure.Services;

namespace WangJengPOS.DeskTop
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var services = new ServiceCollection();
            services.AddWangJengPOSInfrastructure();

            using var provider = services.BuildServiceProvider();
            try
            {
                using (var authenticationScope = provider.CreateScope())
                {
                    var authentication = authenticationScope.ServiceProvider
                        .GetRequiredService<AuthenticationService>();
                    authentication.EnsureDefaultAdministrator();

                    using var login = new frmLogin(
                        (userName, password) => authentication.Authenticate(userName, password) is not null);
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "WangJengPOS startup error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(
                ActivatorUtilities.CreateInstance<frmMain>(provider));
        }
    }
}