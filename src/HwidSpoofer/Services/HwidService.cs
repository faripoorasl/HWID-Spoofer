using System;
using System.Collections.Generic;
using System.Security;
using Microsoft.Win32;
using HwidSpoofer.Models;

namespace HwidSpoofer.Services
{
    /// <summary>
    /// سرویس اصلی خواندن و نوشتن شناسه‌های سخت‌افزاری در رجیستری ویندوز.
    /// تمام عملیات روی HKLM انجام می‌شود و نیازمند اجرای elevated (Administrator) است.
    /// </summary>
    public class HwidService
    {
        private readonly RandomValueGenerator _generator = new();

        /// <summary>
        /// ساخت لیست پیش‌فرض شناسه‌هایی که پشتیبانی می‌شوند.
        /// </summary>
        public List<HwidEntry> GetDefaultEntries()
        {
            var entries = new List<HwidEntry>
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
                    DisplayName = "شناسه محصول (کاربر)",
                    TechnicalName = "ProductId (HKCU)",
                    KeyPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion",
                    ValueName = "ProductId",
                    Kind = "REG_SZ",
                }
            };

            // مسیر HKCU برای شناسه آخر
            entries[4].KeyPath = "HKCU\\" + entries[4].KeyPath;

            return entries;
        }

        /// <summary>
        /// خواندن مقدار فعلی از رجیستری.
        /// </summary>
        public string ReadValue(HwidEntry entry)
        {
            try
            {
                var (hive, path) = ResolveHive(entry.KeyPath);
                using var key = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64)
                    .OpenSubKey(path, writable: false);
                if (key == null) return "(کلید یافت نشد)";

                var value = key.GetValue(entry.ValueName);
                if (value == null) return "(مقدار یافت نشد)";

                if (entry.Kind == "REG_DWORD" && value is int dword)
                {
                    // نمایش به‌صورت Unix timestamp
                    var date = DateTimeOffset.FromUnixTimeSeconds(dword).ToLocalTime();
                    return $"{dword}  ({date:yyyy-MM-dd HH:mm:ss})";
                }

                return value.ToString() ?? "(خالی)";
            }
            catch (Exception ex)
            {
                return "(خطا: " + ex.Message + ")";
            }
        }

        /// <summary>
        /// نوشتن مقدار خام در رجیستری.
        /// </summary>
        public bool WriteValue(HwidEntry entry, string newValue)
        {
            try
            {
                var (hive, path) = ResolveHive(entry.KeyPath);
                using var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
                using var key = baseKey.OpenSubKey(path, writable: true);
                if (key == null) return false;

                if (entry.Kind == "REG_DWORD")
                {
                    // تبدیل مقدار متنی به int (برای InstallDate)
                    var numeric = long.Parse(newValue);
                    key.SetValue(entry.ValueName, unchecked((int)numeric), RegistryValueKind.DWord);
                }
                else
                {
                    key.SetValue(entry.ValueName, newValue, RegistryValueKind.String);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// تولید یک مقدار تصادفی جدید برای هر شناسه.
        /// </summary>
        public string GenerateRandom(HwidEntry entry)
        {
            return entry.TechnicalName switch
            {
                "MachineGuid" => _generator.RandomGuid(),
                "ComputerName" => _generator.RandomComputerName(),
                "InstallDate" => _generator.RandomInstallDate(),
                "ProductId" => _generator.RandomProductId(),
                _ => _generator.RandomHex(32)
            };
        }

        /// <summary>
        /// تبدیل مسیر متنی رجیستری به hive و subkey.
        /// </summary>
        private static (RegistryHive, string) ResolveHive(string keyPath)
        {
            if (keyPath.StartsWith("HKCU\\", StringComparison.OrdinalIgnoreCase))
                return (RegistryHive.CurrentUser, keyPath.Substring(5));

            if (keyPath.StartsWith("HKLM\\", StringComparison.OrdinalIgnoreCase))
                return (RegistryHive.LocalMachine, keyPath.Substring(5));

            // مسیرهای پیش‌فرض بدون prefix روی HKLM هستند
            return (RegistryHive.LocalMachine, keyPath);
        }
    }
}
