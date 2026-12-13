using System.Windows;

namespace HwidSpoofer
{
    /// <summary>
    /// نقطه شروع برنامه.
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // بارگذاری زبان ذخیره‌شده (پیش‌فرض انگلیسی)
            Services.LocalizationManager.Initialize();

            // بررسی دسترسی Administrator
            if (!IsRunningAsAdmin())
            {
                MessageBox.Show(
                    "The program must run with Administrator rights to edit the Windows registry.\n" +
                    "Right-click the exe file and choose \"Run as administrator\".",
                    "Administrator required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                Shutdown();
            }
        }

        /// <summary>
        /// بررسی اینکه آیا برنامه با دسترسی Administrator اجرا شده است.
        /// </summary>
        private static bool IsRunningAsAdmin()
        {
            using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
            var principal = new System.Security.Principal.WindowsPrincipal(identity);
            return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
        }
    }
}
