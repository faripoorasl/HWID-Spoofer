using System;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace HwidSpoofer.Services
{
    /// <summary>
    /// سرویس مدیریت زبان رابط کاربری (انگلیسی پیش‌فرض + فارسی).
    /// انتخاب کاربر در فایل settings.json کنار برنامه ذخیره می‌شود.
    /// </summary>
    public static class LocalizationManager
    {
        /// <summary>زبان فعلی (en یا fa)</summary>
        public static string Current { get; private set; } = "en";

        /// <summary>جهت چیدمان متناسب با زبان فعلی</summary>
        public static FlowDirection Direction =>
            Current == "fa" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

        /// <summary>رویداد تغییر زبان برای بروزرسانی UI</summary>
        public static event Action? LanguageChanged;

        private static readonly string SettingsFile =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

        /// <summary>
        /// خواندن مقدار رشته‌ای از منابع زبان فعلی.
        /// </summary>
        public static string T(string key) =>
            Application.Current?.TryFindResource(key) as string ?? key;

        /// <summary>
        /// بارگذاری زبان ذخیره‌شده هنگام شروع برنامه.
        /// </summary>
        public static void Initialize()
        {
            var lang = "en";
            try
            {
                if (File.Exists(SettingsFile))
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(SettingsFile));
                    if (doc.RootElement.TryGetProperty("language", out var value))
                    {
                        var saved = value.GetString();
                        if (saved == "en" || saved == "fa")
                            lang = saved;
                    }
                }
            }
            catch
            {
                // در صورت خرابی فایل تنظیمات، زبان پیش‌فرض انگلیسی استفاده می‌شود
            }

            Apply(lang, save: false);
        }

        /// <summary>
        /// تغییر زبان و ذخیره انتخاب کاربر.
        /// </summary>
        public static void SetLanguage(string lang) => Apply(lang, save: true);

        /// <summary>
        /// تعویض دیکشنری منابع زبان در Application.Resources.
        /// </summary>
        private static void Apply(string lang, bool save)
        {
            var uri = new Uri($"pack://application:,,,/Localization/Strings.{lang}.xaml");
            var dict = new ResourceDictionary { Source = uri };

            var dictionaries = Application.Current.Resources.MergedDictionaries;
            for (var i = dictionaries.Count - 1; i >= 0; i--)
            {
                if (dictionaries[i].Source?.OriginalString.Contains("Strings.") == true)
                    dictionaries.RemoveAt(i);
            }
            dictionaries.Insert(0, dict);

            Current = lang;

            if (save)
            {
                try
                {
                    File.WriteAllText(SettingsFile,
                        JsonSerializer.Serialize(new { language = lang }));
                }
                catch
                {
                    // ذخیره ناموفق نباید اجرا را متوقف کند
                }
            }

            LanguageChanged?.Invoke();
        }
    }
}
