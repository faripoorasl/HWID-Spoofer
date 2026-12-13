using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Shell;
using HwidSpoofer.Models;
using HwidSpoofer.Services;

namespace HwidSpoofer
{
    /// <summary>
    /// پنجره اصلی برنامه - رابط کاربری دوزبانه (انگلیسی/فارسی) و عملیات spoofing.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly HwidService _hwidService = new();
        private readonly BackupService _backupService = new();
        private ObservableCollection<HwidEntry> _entries = new();

        public MainWindow()
        {
            InitializeComponent();

            FlowDirection = LocalizationManager.Direction;
            LocalizationManager.LanguageChanged += OnLanguageChanged;

            StateChanged += OnStateChanged;
            Loaded += (_, _) => OnStateChanged(this, EventArgs.Empty);

            LoadEntries();
            UpdateBackupStatus();
        }

        // ==================== Language ====================

        /// <summary>
        /// تغییر زبان رابط کاربری بین انگلیسی و فارسی.
        /// </summary>
        private void ToggleLanguage_Click(object sender, RoutedEventArgs e)
        {
            LocalizationManager.SetLanguage(LocalizationManager.Current == "en" ? "fa" : "en");
        }

        /// <summary>
        /// اعمال جهت چیدمان و بروزرسانی نام‌ها بعد از تغییر زبان.
        /// </summary>
        private void OnLanguageChanged()
        {
            FlowDirection = LocalizationManager.Direction;
            ApplyLocalizedDisplayNames();
            UpdateBackupStatus();
        }

        // ==================== Title bar ====================

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void MaximizeRestore_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        /// <summary>
        /// اصلاح حاشیه هنگام maximize و تغییر آیکون دکمه.
        /// </summary>
        private void OnStateChanged(object? sender, EventArgs e)
        {
            RootBorder.Padding = WindowState == WindowState.Maximized ? new Thickness(8) : new Thickness(0);
            MaximizeGlyph.Text = WindowState == WindowState.Maximized ? "\uE923" : "\uE922";
        }

        // ==================== Entries ====================

        /// <summary>
        /// بارگذاری لیست شناسه‌ها و خواندن مقادیر فعلی از رجیستری.
        /// </summary>
        private void LoadEntries()
        {
            _entries.Clear();
            EntriesControl.ItemsSource = _entries;

            foreach (var entry in _hwidService.GetDefaultEntries())
            {
                ApplyLocalizedDisplayName(entry);
                entry.CurrentValue = _hwidService.ReadValue(entry);
                _entries.Add(entry);
            }
        }

        /// <summary>
        /// تنظیم نام نمایشی هر شناسه بر اساس زبان فعلی.
        /// </summary>
        private void ApplyLocalizedDisplayName(HwidEntry entry)
        {
            entry.DisplayName = entry.KeyPath.StartsWith("HKCU", StringComparison.OrdinalIgnoreCase)
                ? LocalizationManager.T("Str_Entry_ProductIdUser")
                : entry.ValueName switch
                {
                    "MachineGuid"  => LocalizationManager.T("Str_Entry_MachineGuid"),
                    "ComputerName" => LocalizationManager.T("Str_Entry_ComputerName"),
                    "ProductId"    => LocalizationManager.T("Str_Entry_ProductId"),
                    "InstallDate"  => LocalizationManager.T("Str_Entry_InstallDate"),
                    _              => entry.TechnicalName
                };
        }

        private void ApplyLocalizedDisplayNames()
        {
            foreach (var entry in _entries)
                ApplyLocalizedDisplayName(entry);
        }

        /// <summary>
        /// ثبت پیام در پنل گزارش با زمان.
        /// </summary>
        private void Log(string message)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            LogTextBox.AppendText($"[{timestamp}] {message}\n");
            LogTextBox.ScrollToEnd();
        }

        // ==================== Spoof actions ====================

        /// <summary>
        /// تغییر یک شناسه به‌صورت تکی.
        /// </summary>
        private void SpoofEntry_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not System.Windows.Controls.Button { Tag: HwidEntry entry }) return;

            // ذخیره مقدار خام اصلی قبل از اولین تغییر (برای بازگردانی)
            if (!entry.IsSpoofed && string.IsNullOrEmpty(entry.OriginalValue))
            {
                entry.OriginalValue = _hwidService.ReadRaw(entry);
            }

            var newValue = _hwidService.GenerateRandom(entry);
            if (_hwidService.WriteValue(entry, newValue))
            {
                entry.CurrentValue = _hwidService.ReadValue(entry);
                entry.IsSpoofed = true;
                _backupService.Save(_entries);
                UpdateBackupStatus();
                Log(string.Format(LocalizationManager.T("Str_LogSpoofed"), entry.TechnicalName, newValue));
            }
            else
            {
                Log(string.Format(LocalizationManager.T("Str_LogFailWrite"), entry.TechnicalName));
                MessageBox.Show(LocalizationManager.T("Str_DlgWriteError"),
                    LocalizationManager.T("Str_DlgInfoTitle"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// تغییر همه شناسه‌ها به مقادیر تصادفی جدید.
        /// </summary>
        private void SpoofAll_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show(
                LocalizationManager.T("Str_DlgSpoofAllBody"),
                LocalizationManager.T("Str_DlgSpoofAllTitle"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            int success = 0, failed = 0;
            foreach (var entry in _entries)
            {
                if (!entry.IsSpoofed && string.IsNullOrEmpty(entry.OriginalValue))
                    entry.OriginalValue = _hwidService.ReadRaw(entry);

                var newValue = _hwidService.GenerateRandom(entry);
                if (_hwidService.WriteValue(entry, newValue))
                {
                    entry.CurrentValue = _hwidService.ReadValue(entry);
                    entry.IsSpoofed = true;
                    success++;
                    Log(string.Format(LocalizationManager.T("Str_LogSpoofed"), entry.TechnicalName, newValue));
                }
                else
                {
                    failed++;
                    Log(string.Format(LocalizationManager.T("Str_LogFailWrite"), entry.TechnicalName));
                }
            }

            _backupService.Save(_entries);
            UpdateBackupStatus();

            MessageBox.Show(
                string.Format(LocalizationManager.T("Str_DlgResultBody"), success, failed),
                LocalizationManager.T("Str_DlgInfoTitle"),
                MessageBoxButton.OK,
                failed == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
        }

        // ==================== Backup / Restore ====================

        /// <summary>
        /// بکاپ‌گیری دستی از مقادیر اصلی.
        /// </summary>
        private void Backup_Click(object sender, RoutedEventArgs e)
        {
            _backupService.Save(_entries);
            UpdateBackupStatus();
            Log(LocalizationManager.T("Str_LogBackup"));
            MessageBox.Show(LocalizationManager.T("Str_DlgBackupSaved"),
                LocalizationManager.T("Str_DlgInfoTitle"),
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// بازگردانی مقادیر اصلی از فایل بکاپ.
        /// </summary>
        private void Restore_Click(object sender, RoutedEventArgs e)
        {
            var data = _backupService.Load();
            if (data == null)
            {
                MessageBox.Show(LocalizationManager.T("Str_DlgNoBackup"),
                    LocalizationManager.T("Str_DlgRestoreTitle"),
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                string.Format(LocalizationManager.T("Str_DlgRestoreBody"), data.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")),
                LocalizationManager.T("Str_DlgRestoreTitle"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            int restored = 0;
            foreach (var snapshot in data.Values)
            {
                var entry = _entries.FirstOrDefault(en =>
                    en.KeyPath == snapshot.KeyPath && en.ValueName == snapshot.ValueName);
                if (entry == null) continue;

                if (_hwidService.WriteValue(entry, snapshot.Value))
                {
                    entry.CurrentValue = _hwidService.ReadValue(entry);
                    entry.OriginalValue = snapshot.Value;
                    entry.IsSpoofed = false;
                    restored++;
                    Log(string.Format(LocalizationManager.T("Str_LogRestore"), entry.TechnicalName));
                }
            }

            _backupService.DeleteBackup();
            UpdateBackupStatus();

            MessageBox.Show(
                string.Format(LocalizationManager.T("Str_DlgRestoredBody"), restored),
                LocalizationManager.T("Str_DlgRestoreTitle"),
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ==================== Utilities ====================

        /// <summary>
        /// بروزرسانی مقادیر نمایش‌داده‌شده از رجیستری.
        /// </summary>
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            foreach (var entry in _entries)
            {
                entry.CurrentValue = _hwidService.ReadValue(entry);
            }
            Log(LocalizationManager.T("Str_LogRefresh"));
        }

        /// <summary>
        /// کپی مقدار فعلی به کلیپ‌بورد.
        /// </summary>
        private void CopyValue_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not System.Windows.Controls.Button { Tag: HwidEntry entry }) return;
            try
            {
                Clipboard.SetText(entry.CurrentValue);
                Log(string.Format(LocalizationManager.T("Str_LogCopied"), entry.TechnicalName));
            }
            catch (Exception ex)
            {
                Log(string.Format(LocalizationManager.T("Str_LogCopyError"), ex.Message));
            }
        }

        /// <summary>بستن پنجره اصلی (خروج از برنامه)</summary>
        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        /// <summary>
        /// بروزرسانی برچسب وضعیت بکاپ در سربرگ.
        /// </summary>
        private void UpdateBackupStatus()
        {
            var date = _backupService.GetBackupDate();
            BackupStatusText.Text = date.HasValue
                ? $"{LocalizationManager.T("Str_BackupPrefix")} {date:yyyy-MM-dd HH:mm}"
                : $"{LocalizationManager.T("Str_BackupPrefix")} —";
        }
    }
}
