# HWID Spoofer 🛡

ابزار ویندوزی برای تغییر مجازی شناسه‌های سخت‌افزاری (HWID) در سطح رجیستری.

برنامه‌هایی که برای شناسایی دستگاه به شناسه‌هایی مثل `MachineGuid`، `ComputerName`، `ProductId` و `InstallDate` متکی هستند، بعد از اعمال تغییرات این ابزار مقدار جدید را می‌بینند.

> **⚠ سلب مسئولیت**: این ابزار برای مقاصد آزمایشی، حریم خصوصی و توسعه نرم‌افزار طراحی شده است. مسئولیت استفاده نادرست بر عهده کاربر است.

---

## ✨ امکانات

- **تغییر شناسه‌های رجیستری پایه**:
  - `MachineGuid` — شناسه یکتای سیستم (مهم‌ترین شناسه‌ای که اکثر برنامه‌ها می‌خوانند)
  - `ComputerName` — نام کامپیوتر
  - `ProductId` — شناسه محصول ویندوز (HKLM و HKCU)
  - `InstallDate` — تاریخ نصب ویندوز (Unix timestamp)
- **بکاپ خودکار**: قبل از هر تغییر، فایل JSON از مقادیر اصلی ساخته می‌شود
- **بازگردانی یک‌کلیکی**: Restore همه شناسه‌ها به مقادیر اصلی
- **تولید تصادفی قوی**: استفاده از `RNGCryptoServiceProvider` برای مقادیر واقع‌نما
- **رابط فارسی RTL**: تم تیره مدرن با پنل گزارش لحظه‌ای
- **CI/CD**: بیلد خودکار با GitHub Actions روی هر push

## 📋 شناسه‌های پشتیبانی‌شده

| شناسه | مسیر رجیستری | نوع |
|---|---|---|
| MachineGuid | `HKLM\SOFTWARE\Microsoft\Cryptography` | REG_SZ |
| ComputerName | `HKLM\SYSTEM\CurrentControlSet\Control\ComputerName\ComputerName` | REG_SZ |
| ProductId | `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion` | REG_SZ |
| ProductId (User) | `HKCU\SOFTWARE\Microsoft\Windows NT\CurrentVersion` | REG_SZ |
| InstallDate | `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion` | REG_DWORD |

## 🔧 ساخت و اجرا

### پیش‌نیازها
- Windows 10 یا بالاتر
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### بیلد
```bash
git clone https://github.com/faripoorasl/HWID-Spoofer.git
cd HWID-Spoofer
dotnet build HwidSpoofer.sln -c Release
```

### اجرا
فایل خروجی در مسیر زیر ساخته می‌شود — روی آن راست‌کلیک و **Run as administrator**:
```
src\HwidSpoofer\bin\Release\net8.0-windows\HwidSpoofer.exe
```

### انتشار تک‌فایل (Portable)
```bash
dotnet publish src\HwidSpoofer -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -o publish
```

## 🚀 نحوه استفاده

1. برنامه را با دسترسی **Administrator** اجرا کنید (به‌صورت خودکار درخواست UAC نمایش داده می‌شود)
2. لیست شناسه‌ها با مقدار فعلی نمایش داده می‌شود
3. برای تغییر تکی، دکمه **⚡ تغییر** کنار هر آیتم را بزنید؛ برای همه، دکمه **⚡ تغییر همه**
4. برای بازگشت به مقادیر اصلی، دکمه **↩ بازگردانی بکاپ** را بزنید
5. برای اعمال تغییرات روی برخی برنامه‌ها ممکن است **ری‌استارت سیستم** لازم باشد

## 📁 ساختار پروژه

```
HWID-Spoofer/
├── HwidSpoofer.sln
├── src/HwidSpoofer/
│   ├── HwidSpoofer.csproj        # فایل پروژه (.NET 8 WPF)
│   ├── app.manifest              # requireAdministrator
│   ├── App.xaml(.cs)             # نقطه شروع + چک Admin
│   ├── MainWindow.xaml(.cs)      # رابط کاربری اصلی
│   ├── Models/
│   │   └── HwidEntry.cs          # مدل داده + بکاپ DTO
│   └── Services/
│       ├── HwidService.cs        # خواندن/نوشتن رجیستری
│       ├── BackupService.cs      # بکاپ/بازگردانی JSON
│       └── RandomValueGenerator.cs # تولید مقادیر تصادفی
└── .github/workflows/
    └── build.yml                 # CI بیلد خودکار
```

## 🔒 نکات امنیتی

- بکاپ‌ها در پوشه `Backups/` کنار فایل exe ذخیره می‌شوند و در gitignore قرار دارند
- تغییر `ComputerName` تا ری‌استارت بعدی فقط در رجیستری اعمال می‌شود (NetBIOS نیاز به ری‌استارت دارد)
- همیشه قبل از تغییر دستی، از بکاپ خودکار مطمئن شوید

## 📄 لایسنس

MIT — استفاده آزاد با ذکر منبع.
