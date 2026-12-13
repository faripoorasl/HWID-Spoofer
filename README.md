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
- **رابط حرفه‌ای دوزبانه**: انگلیسی به‌صورت پیش‌فرض + سوییچ یک‌کلیکی به فارسی (RTL) — انتخاب زبان در `settings.json` ذخیره می‌شود
- **بازطراحی مدرن**: title bar سفارشی، کارت‌های hover، آیکون‌های Segoe MDL2، تم تیره سرمه‌ای با گرادیان آبی–فیروزه‌ای
- **آیکون اختصاصی**: آیکون چندسایزه (16 تا 256px) در فایل exe، نصب‌کننده و title bar
- **دو نوع خروجی**: پرتابل (ZIP تک‌فایل) و نصب‌کننده (Setup.exe با Inno Setup)
- **CI/CD کامل**: بیلد + انتشار Release خودکار با GitHub Actions

## ⬇ دانلود خروجی آماده

خروجی‌های آماده در صفحه [Releases](https://github.com/faripoorasl/HWID-Spoofer/releases) موجود است:

| فایل | نوع | روش استفاده |
|---|---|---|
| `HwidSpoofer-Portable-win-x64.zip` | پرتابل | استخراج کنید و `HwidSpoofer.exe` را اجرا کنید |
| `HwidSpoofer-Setup-win-x64.exe` | نصب‌کننده | اجرا کنید و مراحل ویزارد را دنبال کنید |

هر دو نسخه **self-contained** هستند (نیازی به نصب NET. ندارند) و به‌صورت کامل توسط ورک‌فلو گیت‌هاب ساخته می‌شوند.

## 📋 شناسه‌های پشتیبانی‌شده

| شناسه | مسیر رجیستری | نوع |
|---|---|---|
| MachineGuid | `HKLM\SOFTWARE\Microsoft\Cryptography` | REG_SZ |
| ComputerName | `HKLM\SYSTEM\CurrentControlSet\Control\ComputerName\ComputerName` | REG_SZ |
| ProductId | `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion` | REG_SZ |
| ProductId (User) | `HKCU\SOFTWARE\Microsoft\Windows NT\CurrentVersion` | REG_SZ |
| InstallDate | `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion` | REG_DWORD |

## 🔧 ساخت و اجرا (برای توسعه‌دهندگان)

> برای استفاده عادی فقط فایل‌های [Releases](https://github.com/faripoorasl/HWID-Spoofer/releases) را دانلود کنید — نیازی به این بخش نیست.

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

1. **نسخه پرتابل**: فایل ZIP را استخراج کنید و `HwidSpoofer.exe` را اجرا کنید، یا **نصب‌کننده**: `HwidSpoofer-Setup-win-x64.exe` را اجرا کنید
2. برنامه با دسترسی **Administrator** اجرا می‌شود (به‌صورت خودکار درخواست UAC نمایش داده می‌شود)
3. **تغییر زبان**: دکمه بالای پنجره (`فارسی` / `English`) — بدون نیاز به ری‌استارت
4. لیست شناسه‌ها با مقدار فعلی نمایش داده می‌شود
4. برای تغییر تکی، دکمه **⚡ تغییر** کنار هر آیتم را بزنید؛ برای همه، دکمه **⚡ تغییر همه**
5. برای بازگشت به مقادیر اصلی، دکمه **↩ بازگردانی بکاپ** را بزنید
6. برای اعمال تغییرات روی برخی برنامه‌ها ممکن است **ری‌استارت سیستم** لازم باشد

## 📁 ساختار پروژه

```
HWID-Spoofer/
├── HwidSpoofer.sln
├── src/HwidSpoofer/
│   ├── HwidSpoofer.csproj        # فایل پروژه (.NET 8 WPF)
│   ├── app.manifest              # requireAdministrator
│   ├── Assets/icon.ico(.png)     # آیکون اختصاصی چندسایزه
│   ├── App.xaml(.cs)             # نقطه شروع + چک Admin
│   ├── Localization/
│   │   ├── Strings.en.xaml       # رشته‌های انگلیسی (پیش‌فرض)
│   │   └── Strings.fa.xaml       # رشته‌های فارسی
│   ├── Themes/
│   │   └── Styles.xaml           # پالت رنگ و استایل‌های UI
│   ├── MainWindow.xaml(.cs)      # رابط کاربری اصلی + title bar سفارشی
│   ├── Models/
│   │   └── HwidEntry.cs          # مدل داده + بکاپ DTO
│   └── Services/
│       ├── HwidService.cs        # خواندن/نوشتن رجیستری
│       ├── BackupService.cs      # بکاپ/بازگردانی JSON
│       ├── LocalizationService.cs # سوییچ زبان + ذخیره تنظیمات
│       └── RandomValueGenerator.cs # تولید مقادیر تصادفی
├── installer/
│   └── HwidSpoofer.iss          # اسکریپت Inno Setup برای نصب‌کننده
└── .github/workflows/
    └── build.yml                # CI/CD: بیلد + پرتابل + نصب‌کننده + Release
```

## 🤖 ورک‌فلوی گیت‌هاب

ورک‌فلو `Build & Release` در سه حالت اجرا می‌شود:

1. **روی هر push به main**: بیلد کامل + آپلود Artifact در تب Actions
2. **اجرای دستی (workflow_dispatch)**: بیلد کامل + ساخت Release با فایل‌های پرتابل و نصب‌کننده
3. نسخه Release: از ورودی `version` (مثل `v1.0.0`) یا به‌صورت خودکار `v1.0.<run_number>`

مراحل ورک‌فلو: restore → build → publish تک‌فایل self-contained → ساخت ZIP پرتابل → نصب Inno Setup → کامپایل Setup.exe → انتشار Release

## 🔒 نکات امنیتی

- بکاپ‌ها در پوشه `Backups/` کنار فایل exe ذخیره می‌شوند و در gitignore قرار دارند
- تغییر `ComputerName` تا ری‌استارت بعدی فقط در رجیستری اعمال می‌شود (NetBIOS نیاز به ری‌استارت دارد)
- همیشه قبل از تغییر دستی، از بکاپ خودکار مطمئن شوید

## 📄 لایسنس

MIT — استفاده آزاد با ذکر منبع.
