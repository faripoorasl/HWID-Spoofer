using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using HwidSpoofer.Models;

namespace HwidSpoofer.Services
{
    /// <summary>
    /// مدیریت بکاپ و بازگردانی مقادیر رجیستری.
    /// بکاپ به‌صورت خودکار قبل از هر تغییر در پوشه Backups ذخیره می‌شود.
    /// </summary>
    public class BackupService
    {
        private static readonly string BackupDirectory =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");

        private static readonly string BackupFile = Path.Combine(BackupDirectory, "hwid_backup.json");

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>موجود بودن بکاپ ذخیره‌شده</summary>
        public bool HasBackup => File.Exists(BackupFile);

        /// <summary>
        /// ذخیره بکاپ از وضعیت فعلی ورودی‌ها (فقط مقادیر اصلی و سالم).
        /// </summary>
        public void Save(ObservableCollection<HwidEntry> entries)
        {
            Directory.CreateDirectory(BackupDirectory);

            var data = new BackupData
            {
                CreatedAt = DateTime.Now,
                Values = new List<RegistryValueSnapshot>()
            };

            foreach (var entry in entries)
            {
                // فقط مقادیری که مقدار اصلی برایشان موجود است بکاپ گرفته شود
                if (string.IsNullOrEmpty(entry.OriginalValue))
                    continue;

                data.Values.Add(new RegistryValueSnapshot
                {
                    KeyPath = entry.KeyPath,
                    ValueName = entry.ValueName,
                    Kind = entry.Kind.ToString(),
                    Value = entry.OriginalValue
                });
            }

            // اگر هیچ مقدار اصلی موجود نبود بکاپ خالی ذخیره نکن
            if (data.Values.Count == 0)
                return;

            var json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(BackupFile, json);
        }

        /// <summary>
        /// بارگذاری بکاپ ذخیره‌شده.
        /// </summary>
        public BackupData? Load()
        {
            if (!HasBackup)
                return null;

            try
            {
                var json = File.ReadAllText(BackupFile);
                return JsonSerializer.Deserialize<BackupData>(json, JsonOptions);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// حذف بکاپ موجود.
        /// </summary>
        public void DeleteBackup()
        {
            if (HasBackup)
                File.Delete(BackupFile);
        }

        /// <summary>
        /// خواندن تاریخ ایجاد بکاپ برای نمایش در UI.
        /// </summary>
        public DateTime? GetBackupDate()
        {
            var data = Load();
            return data?.CreatedAt;
        }
    }
}
