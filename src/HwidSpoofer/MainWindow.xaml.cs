using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using HwidSpoofer.Models;
using HwidSpoofer.Services;

namespace HwidSpoofer
{
    /// <summary>
    /// پنجره اصلی برنامه - مدیریت رابط کاربری و عملیات spoofing.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly HwidService _hwidService = new();
        private readonly BackupService _backupService = new();
        private ObservableCollection<HwidEntry> _entries = new();

        public MainWindow()
        {
            InitializeComponent();
            LoadEntries();
        }

        /// <summary>
        /// بارگذاری لیست شناسه‌ها و خواندن مقادیر فعلی از رجیستری.
        /// </summary>
        private void LoadEntries()
        {
            _entries.Clear();
            foreach (var entry in _hwidService.GetDefaultEntries())
            {
                entry.CurrentValue = _hwidService.ReadValue(entry);
                EntriesControl.ItemsSource = _entries;
                _entries.Add(entry);
            }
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

        /// <summary>
        /// تغییر یک شناسه به‌صورت تکی (دکمه ⚡ کنار هر آیتم).
        /// </summary>
        private void SpoofEntry_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { Tag: HwidEntry entry }) return;

            // بکاپ خودکار قبل از اولین تغییر هر شناسه
            if (!entry.IsSpoofed && string.IsNullOrEmpty(entry.OriginalValue))
            {
                entry.OriginalValue = _hwidService.ReadValue(entry);
            }

            var newValue = _hwidService.GenerateRandom(entry);
            if (_hwidService.WriteValue(entry, newValue))
            {
                entry.CurrentValue = _hwidService.ReadValue(entry);
                entry.IsSpoofed = true;
                _backupService.Save(_entries);
                UpdateBackupStatus();
                Log($"✔ {entry.TechnicalName} تغییر کرد → {newValue}");
            }
            else
            {
                Log($"✖ خطا در نوشتن {entry.TechnicalName}");
                MessageBox.Show("نوشتن در رجیستری با خطا مواجه شد. مطمئن شوید برنامه با دسترسی Administrator اجرا شده است.",
                    "خطا", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// تغییر همه شناسه‌ها به مقادیر تصادفی جدید.
        /// </summary>
        private void SpoofAll_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show(
                "همه شناسه‌های سخت‌افزاری به مقادیر تصادفی جدید تغییر خواهند کرد.\n" +
                "مقادیر اصلی به‌صورت خودکار در بکاپ ذخیره می‌شوند.\n\nآیا مطمئن هستید؟",
                "تغییر همه شناسه‌ها",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            int success = 0, failed = 0;
            foreach (var entry in _entries)
            {
                if (!entry.IsSpoofed && string.IsNullOrEmpty(entry.OriginalValue))
                    entry.OriginalValue = _hwidService.ReadValue(entry);

                var newValue = _hwidService.GenerateRandom(entry);
                if (_hwidService.WriteValue(entry, newValue))
                {
                    entry.CurrentValue = _hwidService.ReadValue(entry);
                    entry.IsSpoofed = true;
                    success++;
                    Log($"✔ {entry.TechnicalName} → {newValue}");
                }
                else
                {
                    failed++;
                    Log($"✖ شکست در {entry.TechnicalName}");
                }
            }

            _backupService.Save(_entries);
            UpdateBackupStatus();

            MessageBox.Show(
                $"عملیات تمام شد.\nموفق: {success} / ناموفق: {failed}",
                "نتیجه", MessageBoxButton.OK,
                failed == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
        }

        /// <summary>
        /// بکاپ‌گیری دستی از وضعیت فعلی.
        /// </summary>
        private void Backup_Click(object sender, RoutedEventArgs e)
        {
            _backupService.Save(_entries);
            UpdateBackupStatus();
            Log("💾 بکاپ دستی ذخیره شد.");
            MessageBox.Show("بکاپ با موفقیت ذخیره شد.", "بکاپ", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// بازگردانی مقادیر اصلی از فایل بکاپ.
        /// </summary>
        private void Restore_Click(object sender, RoutedEventArgs e)
        {
            var data = _backupService.Load();
            if (data == null)
            {
                MessageBox.Show("هیچ فایل بکاپی یافت نشد.", "بازگردانی", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"بکاپ تاریخ {data.CreatedAt:yyyy-MM-dd HH:mm:ss} یافت شد.\n" +
                "مقادیر اصلی به رجیستری بازگردانی خواهند شد.\n\nآیا مطمئن هستید؟",
                "بازگردانی بکاپ",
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
                    Log($"↩ بازگردانی {entry.TechnicalName} انجام شد.");
                }
            }

            _backupService.DeleteBackup();
            UpdateBackupStatus();

            MessageBox.Show($"{restored} مقدار بازگردانی شد.", "بازگردانی", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// بروزرسانی مقادیر نمایش‌داده‌شده از رجیستری.
        /// </summary>
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            foreach (var entry in _entries)
            {
                entry.CurrentValue = _hwidService.ReadValue(entry);
            }
            Log("🔄 مقادیر بروزرسانی شدند.");
        }

        /// <summary>
        /// کپی مقدار فعلی به کلیپ‌بورد.
        /// </summary>
        private void CopyValue_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { Tag: HwidEntry entry }) return;
            try
            {
                Clipboard.SetText(entry.CurrentValue);
                Log($"📋 مقدار {entry.TechnicalName} کپی شد.");
            }
            catch (Exception ex)
            {
                Log($"✖ خطا در کپی: {ex.Message}");
            }
        }

        /// <summary>خروج از برنامه</summary>
        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        /// <summary>
        /// بروزرسانی برچسب وضعیت بکاپ در سربرگ.
        /// </summary>
        private void UpdateBackupStatus()
        {
            var date = _backupService.GetBackupDate();
            BackupStatusText.Text = date.HasValue
                ? $"بکاپ: {date:yyyy-MM-dd HH:mm}"
                : "بکاپ: ذخیره نشده";
        }
    }
}
