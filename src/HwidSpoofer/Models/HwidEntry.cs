using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HwidSpoofer.Models
{
    /// <summary>
    /// مدل داده برای هر شناسه سخت‌افزاری که در رجیستری ذخیره شده است.
    /// INotifyPropertyChanged برای بروزرسانی خودکار UI پیاده‌سازی شده است.
    /// </summary>
    public class HwidEntry : INotifyPropertyChanged
    {
        private string _currentValue = "";
        private bool _isSpoofed;
        private string _originalValue = "";
        private string _displayName = "";

        /// <summary>نام نمایشی (متناسب با زبان فعال)</summary>
        public string DisplayName
        {
            get => _displayName;
            set { _displayName = value; OnPropertyChanged(); }
        }

        /// <summary>نام انگلیسی/فنی</summary>
        public string TechnicalName { get; set; } = "";

        /// <summary>مسیر کلید رجیستری</summary>
        public string KeyPath { get; set; } = "";

        /// <summary>نام مقدار داخل کلید</summary>
        public string ValueName { get; set; } = "";

        /// <summary>نوع مقدار رجیستری (REG_SZ, REG_DWORD, ...)</summary>
        public string Kind { get; set; } = "REG_SZ";

        /// <summary>مقدار خام اصلی (قبل از هر تغییر) - برای بازگردانی</summary>
        public string OriginalValue
        {
            get => _originalValue;
            set { _originalValue = value; OnPropertyChanged(); }
        }

        /// <summary>مقدار فعلی (قالب‌بندی‌شده برای نمایش)</summary>
        public string CurrentValue
        {
            get => _currentValue;
            set { _currentValue = value; OnPropertyChanged(); }
        }

        /// <summary>آیا مقدار تغییر کرده است؟</summary>
        public bool IsSpoofed
        {
            get => _isSpoofed;
            set { _isSpoofed = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    /// <summary>
    /// یک اسنپ‌شات از یک مقدار رجیستری برای ذخیره در فایل بکاپ JSON.
    /// </summary>
    public class RegistryValueSnapshot
    {
        public string KeyPath { get; set; } = "";
        public string ValueName { get; set; } = "";
        public string Kind { get; set; } = "REG_SZ";
        public string Value { get; set; } = "";
    }

    /// <summary>
    /// ساختار کلی فایل بکاپ.
    /// </summary>
    public class BackupData
    {
        public DateTime CreatedAt { get; set; }
        public string AppVersion { get; set; } = "1.1.0";
        public List<RegistryValueSnapshot> Values { get; set; } = new();
    }
}
