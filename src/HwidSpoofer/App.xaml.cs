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

            // بررسی دسترسی Administrator
            if (!IsRunningAsAdmin())
            {
                MessageBox.Show(
                    "برنامه باید با دسترسی Administrator اجرا شود تا بتواند رجیستری ویندوز را ویرایش کند.\n" +
                    "لطفاً روی فایل exe راست‌کلیک کرده و Run as administrator را انتخاب کنید.",
                    "نیاز به دسترسی بالا",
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
