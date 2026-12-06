using System;
using System.Collections.Generic;
using Microsoft.Win32;
using HwidSpoofer.Models;

namespace HwidSpoofer.Services
{
    /// <summary>
    /// سرویس اصلی خواندن و نوشتن شناسه‌های سخت‌افزاری در رجیستری ویندوز.
    /// تمام عملیات روی HKLM/HKCU انجام می‌شود و نیازمند اجرای elevated (Administrator) است.
    /// </summary>
    public class HwidService
    {
        private readonly RandomValueGenerator _generator = new();

        /// <summary>
        /// ساخت لیست پیش‌فرض شناسه‌هایی که پشتیبانی می‌شوند.
        /// </summary>
        public List<HwidEntry> GetDefaultEntries()
        {
            return new List<HwidEntry>
            {
                new()
                {
                    DisplayName = "شناسه یکتای سیستم",
                    TechnicalName = "MachineGuid",
                    KeyPath = @"SOFTWARE\Microsoft\Cryptography",
                    ValueName = "MachineGuid",
                    Kind = "REG_SZ"
                },
                new()
                {
                    DisplayName = "نام کامپیوتر",
                    TechnicalName = "ComputerName",
                    KeyPath = @"SYSTEM\CurrentControlSet\Control\ComputerName\ComputerName",
                    ValueName = "ComputerName",
                    Kind = "REG_SZ"
                },
                new()
                {
                    DisplayName = "شناسه محصول ویندوز",
                    TechnicalName = "ProductId",
                    KeyPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion",
                    ValueName = "ProductId",
                    Kind = "REG_SZ"
                },
                new()
                {
                    DisplayName = "تاریخ نصب ویندوز",
                    TechnicalName = "InstallDate",
                    KeyPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion",
                    ValueName = "InstallDate",
                    Kind = "REG_DWORD"
                },
                new()
                {
                    DisplayName = "شناسه محصول (سطح کاربر)",
                    TechnicalName = "ProductId (HKCU)",
                    KeyPath = @"HKCU\SOFTWARE\Microsoft\Windows NT\CurrentVersion",
                    ValueName = "ProductId",
                    Kind = "REG_SZ"
                }
            };
        }

        /// <summary>
        /// خواندن مقدار خام از رجیستری (برای بکاپ و بازگردانی - بدون قالب‌بندی).
        /// </summary>
        public string ReadRaw(HwidEntry entry)
        {
            try
            {
                var (hive, path) = ResolveHive(entry.KeyPath);
                using (var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64))
                using (var key = baseKey.OpenSubKey(path, writable: false))
                {
                    if (key == null) return "";
                    var value = key.GetValue(entry.ValueName);
                    if (value == null) return "";

                    if (entry.Kind == "REG_DWORD" && value is int dword)
                        return dword.ToString();

                    return value.ToString() ?? "";
                }
            }
            catch
            {
                return "";
            }
        }

        /// <summary>
        /// قالب‌بندی مقدار خام برای نمایش در UI.
        /// </summary>
        public static string FormatDisplay(HwidEntry entry, string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return "(یافت نشد)";

            if (entry.Kind == "REG_DWORD" && long.TryParse(raw, out var ts) && ts > 0)
            {
                var date = DateTimeOffset.FromUnixTimeSeconds(ts).ToLocalTime();
                return $"{raw}  ({date:yyyy-MM-dd HH:mm:ss})";
            }

            return raw;
        }

        /// <summary>
        /// خواندن مقدار فعلی به‌صورت قالب‌بندی‌شده برای نمایش.
        /// </summary>
        public string ReadValue(HwidEntry entry) => FormatDisplay(entry, ReadRaw(entry));

        /// <summary>
        /// نوشتن مقدار در رجیستری. برای REG_DWORD مقدار ورودی باید عدد باشد.
        /// </summary>
        public bool WriteValue(HwidEntry entry, string newValue)
        {
            try
            {
                var (hive, path) = ResolveHive(entry.KeyPath);
                using (var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64))
                using (var key = baseKey.OpenSubKey(path, writable: true))
                {
                    if (key == null) return false;

                    if (entry.Kind == "REG_DWORD")
                    {
                        if (!long.TryParse(newValue, out var numeric))
                            return false;
                        key.SetValue(entry.ValueName, unchecked((int)numeric), RegistryValueKind.DWord);
                    }
                    else
                    {
                        key.SetValue(entry.ValueName, newValue, RegistryValueKind.String);
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// تولید یک مقدار تصادفی جدید متناسب با نوع هر شناسه.
        /// </summary>
        public string GenerateRandom(HwidEntry entry) => entry.ValueName switch
        {
            "MachineGuid"  => _generator.RandomGuid(),
            "ComputerName" => _generator.RandomComputerName(),
            "InstallDate"  => _generator.RandomInstallDate(),
            "ProductId"    => _generator.RandomProductId(),
            _              => _generator.RandomHex(32)
        };

        /// <summary>
        /// تبدیل مسیر متنی رجیستری به hive و subkey.
        /// </summary>
        private static (RegistryHive, string) ResolveHive(string keyPath)
        {
            if (keyPath.StartsWith("HKCU\\", StringComparison.OrdinalIgnoreCase))
                return (RegistryHive.CurrentUser, keyPath.Substring(5));

            if (keyPath.StartsWith("HKLM\\", StringComparison.OrdinalIgnoreCase))
                return (RegistryHive.LocalMachine, keyPath.Substring(5));

            // مسیرهای بدون prefix روی HKLM هستند
            return (RegistryHive.LocalMachine, keyPath);
        }
    }
}
