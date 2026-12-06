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

        public string DisplayName { get; set; } = "";
        public string TechnicalName { get; set; } = "";
        public string KeyPath { get; set; } = "";
        public string ValueName { get; set; } = "";
        public string Kind { get; set; } = "REG_SZ";

        /// <summary>مقدار اصلی (قبل از هر تغییر) - برای بازگردانی</summary>
        public string OriginalValue
        {
            get => _originalValue;
            set { _originalValue = value; OnPropertyChanged(); }
        }

        /// <summary>مقدار فعلی (بعد از تغییر)</summary>
        public string CurrentValue
        {
            get => _currentValue;
            set { _currentValue = value; OnPropertyChanged(); }
        }

        /// <summary>آیا مقدار تغییر کرده است؟</summary>
        public bool IsSpoofed
        {
            get => _isSpoofed;
            set
            {
                _isSpoofed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        /// <summary>وضعیت نمایش</summary>
        public string StatusText => IsSpoofed ? "● تغییر یافته" : "● اصلی";

        /// <summary>رنگ وضعیت برای UI</summary>
        public string StatusColor => IsSpoofed ? "#F59E0B" : "#10B981";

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
        public string AppVersion { get; set; } = "1.0.0";
        public List<RegistryValueSnapshot> Values { get; set; } = new();
    }
}
