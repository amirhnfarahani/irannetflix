# راهنمای راه‌اندازی بک‌اند IranNetflix.Api (ASP.NET Core + SQL Server)

## ۱. تنظیم رشته اتصال SQL Server
در فایل `IranNetflix.Api/appsettings.json` مقدار `ConnectionStrings:DefaultConnection` به‌صورت پیش‌فرض روی SQL Server LocalDB تنظیم شده است. اگر از SQL Server Express یا نسخه کامل استفاده می‌کنید، آن را مطابق سرور خود تغییر دهید:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=IranNetflixDb;Trusted_Connection=True;TrustServerCertificate=True"
```

## ۲. نصب پکیج‌ها و اجرای بک‌اند
در ترمینال داخل پوشه‌ی `IranNetflix.Api` دستورهای زیر را اجرا کنید:
```bash
dotnet restore
dotnet run
```
در اولین اجرا، دیتابیس `IranNetflixDb` و جداول آن به‌صورت خودکار ساخته می‌شوند و حساب مدیر (`admin@irannetflix.ir` / `admin1234`) و فیلم‌های اولیه از `data/movies.json` داخل SQL Server ذخیره می‌شوند.

مستندات تعاملی تمام APIها در آدرس زیر در دسترس است:
- `http://localhost:5257/scalar/v1`

## ۳. (اختیاری) ساخت Migration رسمی EF Core
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## ۴. اتصال فرانت‌اند Nuxt به بک‌اند
در ریشه‌ی پروژه، فایل `.env.example` را به `.env` کپی کنید و مقدار زیر را قرار دهید:
```env
NUXT_PUBLIC_API_BASE=http://localhost:5257/api
NUXT_PUBLIC_USE_BACKEND=true
```
سپس فرانت‌اند را با `npm run dev` اجرا کنید.
