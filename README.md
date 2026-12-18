# ایران‌نتفلیکس (IranNetflix)

پلتفرم نمایش فیلم و سریال با معماری فول‌استک (**ASP.NET Core (.NET 10) + Entity Framework Core + SQL Server** در بک‌اند و **Nuxt 3 + Vue 3 + Pinia + Tailwind CSS** در فرانت‌اند).

## اجرای پروژه

### ۱. اجرای بک‌اند (ASP.NET Core + SQL Server)
در پوشه‌ی `IranNetflix.Api`، رشته اتصال `DefaultConnection` در فایل `appsettings.json` را مطابق SQL Server سیستم خود بررسی کنید (پیش‌فرض روی LocalDB است) و سپس اجرا کنید:

```bash
cd IranNetflix.Api
dotnet restore
dotnet run
```

در اولین اجرا، دیتابیس `IranNetflixDb` و جداول آن ساخته شده و کاربران و فیلم‌های اولیه به‌صورت خودکار وارد دیتابیس می‌شوند.
- مستندات تعاملی API (Scalar): `http://localhost:5257/scalar/v1`

*(اختیاری) برای ایجاد Migration رسمی EF Core:*
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### ۲. اجرای فرانت‌اند (Nuxt 3)
فایل `.env` از قبل روی `NUXT_PUBLIC_USE_BACKEND=true` تنظیم شده است. در ریشه‌ی پروژه اجرا کنید:

```bash
npm install
npm run dev
```

سپس آدرس `http://localhost:3000` را در مرورگر باز کنید.

## حساب‌های آزمایشی
- **مدیر:** `admin@irannetflix.ir` / `admin1234`
- **کاربر عادی:** `user@irannetflix.ir` / `user1234`

## ساختار پروژه
- `IranNetflix.Api/` بک‌اند ASP.NET Core (کنترلرها، مدل‌ها، DTOها، `AppDbContext` و `DbSeeder`)
- `pages/` صفحات عمومی، پنل کاربری (`/panel`) و پنل مدیریت (`/admin`)
- `components/` کامپوننت‌های رابط کاربری (پلیر ویدیو Plyr/HLS، کارت فیلم، دانلود و زیرنویس)
- `stores/` و `composables/useApi.ts` مدیریت وضعیت و ارتباط با API بک‌اند
