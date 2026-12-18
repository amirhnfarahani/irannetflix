# IranNetflix

A full-stack movie and TV series streaming platform built with **ASP.NET Core (.NET 10) + Entity Framework Core + SQL Server** on the backend and **Nuxt 3 + Vue 3 + Pinia + Tailwind CSS** on the frontend.

## Getting Started

### 1. Run the Backend (ASP.NET Core + SQL Server)
In the `IranNetflix.Api` folder, verify the `DefaultConnection` connection string in `appsettings.json` matches your local SQL Server instance (defaults to LocalDB), then run:

```bash
cd IranNetflix.Api
dotnet restore
dotnet run
```

On first launch, the `IranNetflixDb` database and its tables are created automatically, and initial users and movies are seeded into the database.
- Interactive API documentation (Scalar): `http://localhost:5257/scalar/v1`

*(Optional) To create and apply official EF Core migrations:*
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 2. Run the Frontend (Nuxt 3)
The `.env` file is pre-configured with `NUXT_PUBLIC_USE_BACKEND=true`. From the project root, run:

```bash
npm install
npm run dev
```

Then open `http://localhost:3000` in your browser.

## Demo Accounts
- **Admin:** `admin@irannetflix.ir` / `admin1234`
- **Standard User:** `user@irannetflix.ir` / `user1234`

## Project Structure
- `IranNetflix.Api/` — ASP.NET Core backend (controllers, models, DTOs, `AppDbContext`, and `DbSeeder`)
- `pages/` — Public pages, user panel (`/panel`), and admin dashboard (`/admin`)
- `components/` — UI components (Plyr/HLS video player, movie cards, download section, and subtitles)
- `stores/` & `composables/useApi.ts` — State management and backend API integration
