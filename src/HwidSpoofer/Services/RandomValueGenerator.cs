using System;
using System.Security.Cryptography;
using System.Text;

namespace HwidSpoofer.Services
{
    /// <summary>
    /// تولیدکننده مقادیر تصادفی برای انواع مختلف شناسه‌های سخت‌افزاری.
    /// از RNG رمزنگاشتی (RNGCryptoServiceProvider) برای تصادفی بودن قوی استفاده می‌کند.
    /// </summary>
    public class RandomValueGenerator
    {
        private const string HexChars = "0123456789ABCDEF";
        private const string AlnumChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        /// <summary>GUID تصادفی فرمت استاندارد (8-4-4-4-12)</summary>
        public string RandomGuid()
        {
            return Guid.NewGuid().ToString();
        }

        /// <summary>نام کامپیوتر تصادفی - فرمت DESKTOP-XXXXXXX (حداکثر ۱۵ کاراکتر)</summary>
        public string RandomComputerName()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var sb = new StringBuilder("DESKTOP-");
            for (int i = 0; i < 7; i++)
                sb.Append(chars[RandomNumberGenerator.GetInt32(chars.Length)]);
            return sb.ToString();
        }

        /// <summary>شناسه محصول ویندوز - فرمت XXXXX-OEM-XXXXXXX-XXXXX</summary>
        public string RandomProductId()
        {
            string Part(int n) => PartDigits(n);
            return $"{Part(5)}-OEM-{Part(7)}-{Part(5)}";
        }

        /// <summary>تاریخ نصب تصادفی - Unix timestamp در محدوده معقول (۲-۵ سال پیش)</summary>
        public string RandomInstallDate()
        {
            var now = DateTimeOffset.UtcNow;
            var minDaysAgo = 365 * 2;
            var maxDaysAgo = 365 * 5;
            var daysAgo = RandomNumberGenerator.GetInt32(minDaysAgo, maxDaysAgo);
            var timestamp = now.AddDays(-daysAgo).ToUnixTimeSeconds();
            return timestamp.ToString();
        }

        /// <summary>رشته هگز تصادفی با طول مشخص</summary>
        public string RandomHex(int length)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < length; i++)
                sb.Append(HexChars[RandomNumberGenerator.GetInt32(HexChars.Length)]);
            return sb.ToString();
        }

        /// <summary>رشته الفبایی-عددی تصادفی</summary>
        public string RandomAlnum(int length)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < length; i++)
                sb.Append(AlnumChars[RandomNumberGenerator.GetInt32(AlnumChars.Length)]);
            return sb.ToString();
        }

        /// <summary>اعداد تصادفی با طول مشخص</summary>
        private static string PartDigits(int length)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < length; i++)
                sb.Append(RandomNumberGenerator.GetInt32(10));
            return sb.ToString();
        }
    }
}
