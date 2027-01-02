# Veterinary Clinic Management System — Team Guide

This guide is for **Member 2 (Frontend)**, **Member 3 (System Developer)**, and **Member 4 (Security & Testing)**.

Member 1 (Database Design & Backend Integration) has already completed the database, backend services, API controllers, login, permissions, and test collection. Your job is to build the **website pages** on top of that work and complete your assigned features.

Read this guide from top to bottom before changing any file.

---

# 1. Quick facts

| Item | Value |
|---|---|
| Project folder | `D:\Projects\veterinary-clinic-management-system\veterinary-clinic-management-system` |
| Framework | ASP.NET Core MVC (.NET 10) |
| Database | PostgreSQL in Docker |
| App URL (local) | `http://localhost:5020` |
| App URL (Docker/nginx) | `http://localhost` |
| Admin login | `Administrator` |
| Admin password | `Admin@12345!` |
| Database host (from Windows) | `localhost` |
| Database port (from Windows) | `5433` |
| Database name | `veterinary_clinic` |
| Database user | `postgres` |
| Database password | `veterinary01012027` |

Important:
- Use port **5433** for PostgreSQL from Windows/DBeaver/dotnet. Port 5432 is another PostgreSQL on this computer.
- The connection string is stored in **user secrets**, not in `appsettings.json`.

---

# 2. First-time setup (Windows + Docker)

## Step 1 — Install requirements

Ask your team/teacher if these are already installed:

1. **Docker Desktop** — must be installed and running.
2. **.NET 10 SDK** — check with:
   ```powershell
   dotnet --version
   ```
3. **Visual Studio 2022/2026** with ASP.NET workload, or VS Code with C# extension.
4. **Postman** for testing APIs.
5. **DBeaver** (optional) for looking at database tables.

## Step 2 — Open the project folder in PowerShell

```powershell
cd D:\Projects\veterinary-clinic-management-system\veterinary-clinic-management-system
```

Make sure Docker Desktop is running before continuing.

## Step 3 — Start Docker containers

```powershell
docker compose up -d
```

Check that containers are running:

```powershell
docker compose ps
```

You should see:

```text
veterinary-postgres   Up ... (healthy)   0.0.0.0:5433->5432/tcp
veterinary-redis      Up ... (healthy)
veterinary-app        Up
veterinary-nginx      Up ...             0.0.0.0:80->80/tcp
```

If Docker says `.env` is missing, create a file named `.env` in the project folder with:

```text
POSTGRES_PASSWORD=veterinary01012027
```

> For local development, you can start only the database and Redis:
> ```powershell
> docker compose up -d postgres redis
> ```
> Then run the ASP.NET Core app from Visual Studio / `dotnet run`.

## Step 4 — Set the connection string (only on a new computer)

On Member 1's computer this is already done. On a different computer, each developer must set their own user secret.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5433;Database=veterinary_clinic;Username=postgres;Password=veterinary01012027"
```

Why? The connection string is kept in user secrets for security; it is not in `appsettings.json`.

## Step 5 — Check the database

On Member 1's computer, the database is already migrated and seeded.

On a **new/empty database**, install the EF tool if needed:

```powershell
dotnet tool install --global dotnet-ef
```

Then apply migrations:

```powershell
dotnet ef database update
```

Start the app once; the seeder automatically creates:
- 61 permissions
- `Administrator` role
- `Administrator` employee
- `Administrator` user with password `Admin@12345!`

## Step 6 — Run the app

```powershell
dotnet build
dotnet run --launch-profile http
```

Open in browser:

```text
http://localhost:5020
```

You will be redirected to:

```text
http://localhost:5020/Account/Login
```

Login with:

```text
Username: Administrator
Password: Admin@12345!
```

> If you see "file is being used by another process" during `dotnet build`, an old app is still running.
> Close the running app / browser dotnet process and build again.

## Step 7 — Stop everything

- Stop the app in terminal: `Ctrl + C`
- Stop Docker containers:
  ```powershell
  docker compose down
  ```
  This **keeps your database data**.

> Do **NOT** use `docker compose down -v` unless you want to delete the database volume and start with an empty database.

---

# 3. What Member 1 already completed (do NOT duplicate)

Already in the project:

- `Models/Entities/` — 15 database entity classes
- `Data/ApplicationDbContext.cs` — EF Core DbContext
- `Data/Configurations/` — 15 entity configurations (tables, columns, constraints, indexes, delete behavior)
- `Migrations/` — applied migrations including raw SQL constraints/trigger
- `Data/DbSeeder.cs` — seeds permissions, Admin role, Admin user
- `Services/` — all business services
- `DTOs/` — request/response classes
- `Security/` — login claims and `[HasPermission]` authorization
- `Controllers/` — API controllers for all 15 modules:
  - `/api/permissions`
  - `/api/role-permissions`
  - `/api/roles`
  - `/api/users`
  - `/api/employees`
  - `/api/owners`
  - `/api/pets`
  - `/api/appointments`
  - `/api/veterinarians`
  - `/api/medicines`
  - `/api/treatment-medicines`
  - `/api/treatments`
  - `/api/invoices`
  - `/api/invoice-items`
  - `/api/payments`
- Auth already implemented:
  - `/Account/Login` (browser form login)
  - `/Account/Logout` (browser form logout)
  - `/api/auth/login` (Postman JSON login)
  - `/api/auth/logout`
  - `/api/auth/me`
- Existing views:
  - `Views/Account/Login.cshtml`
  - `Views/Account/AccessDenied.cshtml`
  - `Views/Home/Index.cshtml` (placeholder home page — Member 2 can replace with dashboard)
- Postman collection:
  - `postman/VeterinaryClinic.postman_collection.json`

## Rules — do NOT do these

1. **Do not create another `ApplicationDbContext`.**
2. **Do not duplicate entity classes** in `Models/Entities`.
3. **Do not edit existing migrations** (`InitialCreate`, `AddUsernameToUsers`).
4. **Do not add/change database columns** without asking Member 1. If a schema change is really needed, Member 1 must create a new migration.
5. **Do not rebuild login/logout/cookie auth** — it already works. Member 4 should review and test it.
6. **Do not create another controller with the same class name as an existing API controller.**

Existing API controller names you must NOT reuse:

```text
PermissionsController, RolePermissionsController, RolesController, UsersController,
EmployeesController, OwnersController, PetsController, AppointmentsController,
VeterinariansController, MedicinesController, TreatmentMedicinesController,
TreatmentsController, InvoicesController, InvoiceItemsController, PaymentsController,
AccountController, AuthController, HomeController
```

For new MVC page controllers, use names like:

```text
PetOwnersController             (instead of OwnersController)
PetManagementController         (instead of PetsController)
VeterinarianManagementController
AppointmentManagementController
TreatmentManagementController
MedicineManagementController
PrescriptionManagementController
UserManagementController
RoleManagementController
PermissionManagementController
RolePermissionManagementController
InvoiceManagementController
PaymentManagementController
```

---

# 4. Project folders explained

```text
Controllers/        API controllers + AccountController + HomeController
Models/
  Entities/         Database table classes (do not edit)
  ViewModels/       Models used by forms/pages (e.g. LoginViewModel)
  ErrorViewModel.cs
Data/
  ApplicationDbContext.cs
  Configurations/   Db table mapping rules
  DbSeeder.cs       Default admin + permissions
DTOs/               Request/response classes used by services and controllers
Services/           Business logic (inject these into your controllers)
Security/           Permission authorization attributes
Views/              Razor pages (Member 2/3/4 create their own folders/files)
wwwroot/            CSS, JS, images, Bootstrap files
Migrations/         Database migrations (do not edit)
postman/            Postman test collection
```

---

# 5. How MVC works (simple explanation)

MVC = **Model — View — Controller**

1. **Model** = data / form fields / DTO
2. **Controller** = receives the request, calls the service, decides what to show
3. **View** = Razor `.cshtml` page that displays HTML

Flow when a user opens a page:

```text
Browser
  → MVC Controller action
    → Service (business logic)
      → ApplicationDbContext
        → PostgreSQL database
      → returns DTO / list
    → returns View(model)
  → Razor View shows HTML table/form
```

Example:

```text
GET /PetOwners
  → PetOwnersController.Index()
    → _ownerService.GetAllAsync()
      → database
    → View(owners)
  → Views/PetOwners/Index.cshtml shows table
```

## API controller vs MVC Page controller

| Type | Returns | Used by |
|---|---|---|
| API Controller (`[ApiController]`) | JSON | Postman / frontend JS |
| MVC Page Controller (`Controller`) | HTML View | Browser user |

Existing controllers in `Controllers/` are mostly **API controllers**. You are building **MVC page controllers + Razor views**.

---

# 6. How to use a controller in a view

This is the part most students need. There are 3 things connected together:

1. Controller sends data to View with `return View(data);`
2. View receives data with `@model ...`
3. View creates links/forms back to Controller with `asp-controller`, `asp-action`, `asp-route-id`

---

## 6.1 Shared layout and navigation setup (Member 2)

Create these 3 files once.

### `Views/_ViewImports.cshtml`

```cshtml
@using VeterinaryClinicManagementSystem
@using VeterinaryClinicManagementSystem.DTOs
@using VeterinaryClinicManagementSystem.Models.ViewModels
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

### `Views/_ViewStart.cshtml`

```cshtml
@{
    Layout = "_Layout";
}
```

### `Views/Shared/_Layout.cshtml`

```cshtml
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] - Veterinary Clinic</title>
    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
</head>
<body>
    <nav class="navbar navbar-expand-lg navbar-dark bg-dark px-3 py-2">
        <a class="navbar-brand" asp-controller="Home" asp-action="Index">Veterinary Clinic</a>

        <div class="navbar-nav me-auto">
            <a class="nav-link text-white" asp-controller="Home" asp-action="Index">Dashboard</a>
            <a class="nav-link text-white" asp-controller="PetOwners" asp-action="Index">Pet Owners</a>
            <a class="nav-link text-white" asp-controller="PetManagement" asp-action="Index">Pets</a>
            <a class="nav-link text-white" asp-controller="VeterinarianManagement" asp-action="Index">Veterinarians</a>
            <a class="nav-link text-white" asp-controller="AppointmentManagement" asp-action="Index">Appointments</a>
            <a class="nav-link text-white" asp-controller="TreatmentManagement" asp-action="Index">Treatments</a>
            <a class="nav-link text-white" asp-controller="MedicineManagement" asp-action="Index">Medicines</a>
            <a class="nav-link text-white" asp-controller="PrescriptionManagement" asp-action="Index">Prescriptions</a>
            <a class="nav-link text-white" asp-controller="InvoiceManagement" asp-action="Index">Invoices</a>
            <a class="nav-link text-white" asp-controller="PaymentManagement" asp-action="Index">Payments</a>
            <a class="nav-link text-white" asp-controller="UserManagement" asp-action="Index">Users</a>
            <a class="nav-link text-white" asp-controller="RoleManagement" asp-action="Index">Roles</a>
            <a class="nav-link text-white" asp-controller="PermissionManagement" asp-action="Index">Permissions</a>
        </div>

        <form asp-controller="Account" asp-action="Logout" method="post" class="d-flex align-items-center gap-2">
            @Html.AntiForgeryToken()
            <span class="text-white">@User.Identity?.Name</span>
            <button type="submit" class="btn btn-sm btn-outline-light">Logout</button>
        </form>
    </nav>

    <main class="container py-4">
        @RenderBody()
    </main>

    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

Note: `Views/Home/Index.cshtml` currently has `Layout = null;`. Member 2 should remove that line when replacing it with the dashboard so it uses the shared layout. `Views/Account/Login.cshtml` and `AccessDenied.cshtml` can stay standalone (`Layout = null`) because no user is logged in there.

---

## 6.2 Complete example: Pet Owners page

This example shows **all CRUD + controller-to-view connection** for Member 2.

### Controller: `Controllers/PetOwnersController.cs`

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Security;
using VeterinaryClinicManagementSystem.Services;

namespace VeterinaryClinicManagementSystem.Controllers;

[Authorize]
public class PetOwnersController : Controller
{
    private readonly IOwnerService _ownerService;

    public PetOwnersController(IOwnerService ownerService)
    {
        _ownerService = ownerService;
    }

    // GET: /PetOwners
    [HasPermission("owners.view")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var owners = await _ownerService.GetAllAsync(ct);
        return View(owners);
    }

    // GET: /PetOwners/Create
    [HasPermission("owners.create")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new OwnerRequest());
    }

    // POST: /PetOwners/Create
    [HasPermission("owners.create")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OwnerRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        try
        {
            await _ownerService.CreateAsync(request, ct);
            TempData["Success"] = "Owner created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (BadRequestException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(request);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Email already exists or the data is invalid.");
            return View(request);
        }
    }

    // GET: /PetOwners/Edit/5
    [HasPermission("owners.update")]
    [HttpGet]
    public async Task<IActionResult> Edit(long id, CancellationToken ct)
    {
        try
        {
            var owner = await _ownerService.GetByIdAsync(id, ct);

            return View(new OwnerRequest
            {
                FullName = owner.FullName,
                Phone = owner.Phone,
                Email = owner.Email,
                Address = owner.Address
            });
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // POST: /PetOwners/Edit/5
    [HasPermission("owners.update")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, OwnerRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        try
        {
            await _ownerService.UpdateAsync(id, request, ct);
            TempData["Success"] = "Owner updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (BadRequestException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(request);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Email already exists or the data is invalid.");
            return View(request);
        }
    }

    // POST: /PetOwners/Delete/5
    [HasPermission("owners.delete")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        try
        {
            await _ownerService.DeleteAsync(id, ct);
            TempData["Success"] = "Owner deleted successfully.";
        }
        catch (NotFoundException)
        {
            TempData["Error"] = "Owner not found.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Cannot delete this owner because the owner has pets.";
        }

        return RedirectToAction(nameof(Index));
    }
}
```

### View: `Views/PetOwners/Index.cshtml`

```cshtml
@model IReadOnlyList<OwnerDto>

@{
    ViewData["Title"] = "Pet Owners";
}

<div class="d-flex justify-content-between align-items-center mb-3">
    <h1>Pet Owners</h1>
    <a class="btn btn-primary" asp-controller="PetOwners" asp-action="Create">
        Add Owner
    </a>
</div>

@if (TempData["Success"] != null)
{
    <div class="alert alert-success">@TempData["Success"]</div>
}

@if (TempData["Error"] != null)
{
    <div class="alert alert-danger">@TempData["Error"]</div>
}

<table class="table table-bordered table-striped">
    <thead class="table-dark">
        <tr>
            <th>ID</th>
            <th>Full Name</th>
            <th>Phone</th>
            <th>Email</th>
            <th>Address</th>
            <th style="width: 180px;">Actions</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var owner in Model)
        {
            <tr>
                <td>@owner.OwnerId</td>
                <td>@owner.FullName</td>
                <td>@owner.Phone</td>
                <td>@owner.Email</td>
                <td>@owner.Address</td>
                <td>
                    <a class="btn btn-sm btn-warning"
                       asp-controller="PetOwners"
                       asp-action="Edit"
                       asp-route-id="@owner.OwnerId">
                        Edit
                    </a>

                    <form asp-controller="PetOwners"
                          asp-action="Delete"
                          asp-route-id="@owner.OwnerId"
                          method="post"
                          style="display:inline;">
                        @Html.AntiForgeryToken()
                        <button type="submit"
                                class="btn btn-sm btn-danger"
                                onclick="return confirm('Delete this owner?');">
                            Delete
                        </button>
                    </form>
                </td>
            </tr>
        }
    </tbody>
</table>
```

### View: `Views/PetOwners/Create.cshtml`

```cshtml
@model OwnerRequest

@{
    ViewData["Title"] = "Add Pet Owner";
}

<h1>Add Pet Owner</h1>

<form asp-controller="PetOwners" asp-action="Create" method="post">
    @Html.AntiForgeryToken()

    <div asp-validation-summary="ModelOnly" class="text-danger"></div>

    <div class="mb-3">
        <label asp-for="FullName" class="form-label"></label>
        <input asp-for="FullName" class="form-control" />
        <span asp-validation-for="FullName" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Phone" class="form-label"></label>
        <input asp-for="Phone" class="form-control" />
        <span asp-validation-for="Phone" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Email" class="form-label"></label>
        <input asp-for="Email" class="form-control" />
        <span asp-validation-for="Email" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Address" class="form-label"></label>
        <textarea asp-for="Address" class="form-control"></textarea>
        <span asp-validation-for="Address" class="text-danger"></span>
    </div>

    <button type="submit" class="btn btn-primary">Save</button>
    <a asp-controller="PetOwners" asp-action="Index" class="btn btn-secondary">Cancel</a>
</form>
```

### View: `Views/PetOwners/Edit.cshtml`

Copy `Create.cshtml` and change the form to:

```cshtml
@model OwnerRequest

@{
    ViewData["Title"] = "Edit Pet Owner";
}

<h1>Edit Pet Owner</h1>

<form asp-controller="PetOwners"
      asp-action="Edit"
      asp-route-id="@ViewContext.RouteData.Values["id"]"
      method="post">
    @Html.AntiForgeryToken()

    <div asp-validation-summary="ModelOnly" class="text-danger"></div>

    <div class="mb-3">
        <label asp-for="FullName" class="form-label"></label>
        <input asp-for="FullName" class="form-control" />
        <span asp-validation-for="FullName" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Phone" class="form-label"></label>
        <input asp-for="Phone" class="form-control" />
        <span asp-validation-for="Phone" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Email" class="form-label"></label>
        <input asp-for="Email" class="form-control" />
        <span asp-validation-for="Email" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Address" class="form-label"></label>
        <textarea asp-for="Address" class="form-control"></textarea>
        <span asp-validation-for="Address" class="text-danger"></span>
    </div>

    <button type="submit" class="btn btn-primary">Update</button>
    <a asp-controller="PetOwners" asp-action="Index" class="btn btn-secondary">Cancel</a>
</form>
```

### How the view calls the controller

| In Razor view | What it does |
|---|---|
| `@model IReadOnlyList<OwnerDto>` | Receives list from `return View(owners);` |
| `asp-controller="PetOwners"` | Selects `PetOwnersController` |
| `asp-action="Create"` | Calls `Create()` action method |
| `asp-route-id="@owner.OwnerId"` | Sends `id` parameter to action |
| `asp-for="FullName"` | Binds input to `OwnerRequest.FullName` |
| `@Html.AntiForgeryToken()` | Security token needed for POST forms |
| `[ValidateAntiForgeryToken]` | Checks token on POST action |

> The controller name is `PetOwnersController`, but in Razor you write `PetOwners` (without `Controller`).

---

# 7. Your tasks — what to build next

## Member 2 – On Dane (Frontend Developer)

Use existing services:

| Page | Controller to create | Services to inject | Permission names |
|---|---|---|---|
| Dashboard | Update `HomeController` + `Views/Home/Index.cshtml` | `ApplicationDbContext` | `[Authorize]` |
| Pet Owners CRUD | `PetOwnersController` | `IOwnerService` | `owners.view/create/update/delete` |
| Pets CRUD | `PetManagementController` | `IPetService`, `IOwnerService` | `pets.view/create/update/delete` |
| Veterinarians CRUD | `VeterinarianManagementController` | `IVeterinarianService`, `IEmployeeService` | `veterinarians.view/create/update/delete` |

### Steps

1. Create `_ViewImports.cshtml`, `_ViewStart.cshtml`, `Views/Shared/_Layout.cshtml` (see section 6).
2. Build navigation menu with links to all modules.
3. Build Dashboard in `HomeController`:
   ```csharp
   [Authorize]
   public class HomeController : Controller
   {
       private readonly ApplicationDbContext _db;
       public HomeController(ApplicationDbContext db) => _db = db;

       public async Task<IActionResult> Index(CancellationToken ct)
       {
           ViewBag.OwnerCount = await _db.Owners.CountAsync(ct);
           ViewBag.PetCount = await _db.Pets.CountAsync(ct);
           ViewBag.AppointmentCount = await _db.Appointments.CountAsync(ct);
           return View();
       }
   }
   ```
   Keep `Privacy` and `Error` actions if they already exist.
4. Build Pet Owners CRUD as shown in section 6.
5. Build Pets CRUD:
   - use `PetDto` list in Index
   - `PetRequest` for Create/Edit
   - owner dropdown: load owners with `IOwnerService.GetAllAsync(ct)` and put them in `ViewBag.Owners` or a custom ViewModel
6. Build Veterinarians CRUD:
   - use `VeterinarianDto` and `VeterinarianRequest`
   - employee dropdown: load employees with `IEmployeeService.GetAllAsync(ct)`
7. Add Bootstrap styling and check page layout.

### Pet request fields reminder

```csharp
public class PetRequest
{
    public long OwnerId { get; set; }
    public string PetName { get; set; }
    public string Species { get; set; }
    public string? Breed { get; set; }
    public string Gender { get; set; }       // Male, Female, Unknown
    public DateOnly? DateOfBirth { get; set; }
    public string? Color { get; set; }
    public decimal? WeightKg { get; set; }
    public string? MedicalNotes { get; set; }
}
```

---

## Member 3 – Rothana Rachana (System Developer)

Build MVC pages for:

| Page | Controller to create | Services to inject | Permission names |
|---|---|---|---|
| Appointments | `AppointmentManagementController` | `IAppointmentService`, `IPetService`, `IVeterinarianService` | `appointments.view/create/update/delete` |
| Treatments | `TreatmentManagementController` | `ITreatmentService`, `IAppointmentService` | `treatments.view/create/update/delete` |
| Medicines | `MedicineManagementController` | `IMedicineService` | `medicines.view/create/update/delete` |
| Prescriptions (Treatment Medicines) | `PrescriptionManagementController` | `ITreatmentMedicineService`, `ITreatmentService`, `IMedicineService` | `treatment_medicines.view/create/update/delete` |

### Business rules / validation to protect

- Appointment end must be after start
- Same veterinarian cannot have overlapping active appointments
  - If service throws `ConflictException` or database conflict `DbUpdateException`, show friendly message:
    `"This veterinarian already has an appointment at this time."`
- Appointment status must be one of:
  `Scheduled`, `Confirmed`, `InProgress`, `Completed`, `Cancelled`, `NoShow`
- Pet gender must be `Male`, `Female`, or `Unknown`
- Medicine unit price >= 0 and stock quantity >= 0
- Treatment medicine duration days > 0 and quantity > 0
- Treatment requires diagnosis and treatment details
- Display validation errors on the form (`ModelState.AddModelError("", message)`)
- Always use `[ValidateAntiForgeryToken]` on POST forms

### Appointment request fields

```csharp
public class AppointmentRequest
{
    public long PetId { get; set; }
    public long VeterinarianId { get; set; }
    public DateTimeOffset AppointmentDate { get; set; }
    public DateTimeOffset AppointmentEnd { get; set; }
    public string? Reason { get; set; }
    public string Status { get; set; }
    public string? Notes { get; set; }
}
```

### Dropdown pattern

```csharp
var pets = await _petService.GetAllAsync(ct);
var vets = await _veterinarianService.GetAllAsync(ct);

ViewBag.Pets = new SelectList(pets, nameof(PetDto.PetId), nameof(PetDto.PetName));
ViewBag.Veterinarians = new SelectList(vets, nameof(VeterinarianDto.VeterinarianId), nameof(VeterinarianDto.LicenseNumber));
```

In view:

```cshtml
<select asp-for="PetId" asp-items="ViewBag.Pets" class="form-select"></select>
```

---

## Member 4 – Bou Seavhor (Security & Testing)

Important: **Login/logout, cookie auth, permission checks, API controllers for users/roles/permissions/invoices/payments already exist.** Do not rebuild them. Your job:

### 1. Review security

Check these existing files:

```text
Controllers/AccountController.cs
Controllers/AuthController.cs
Services/AuthService.cs
Security/HasPermissionAttribute.cs
Security/PermissionPolicyProvider.cs
Security/PermissionAuthorizationHandler.cs
Security/AuthClaims.cs
Program.cs (authentication + authorization section)
Data/DbSeeder.cs
```

Test:
- Login with correct password works
- Wrong password shows error
- Inactive user cannot login (set `isActive = false` in Users API / UI)
- Logout works
- Unauthenticated API returns 401
- User without permission gets 403
- Account with limited role cannot open restricted pages

### 2. Build management pages

| Page | Controller to create | Services to inject | Permissions |
|---|---|---|---|
| Users | `UserManagementController` | `IUserService`, `IRoleService`, `IEmployeeService` | `users.*` |
| Roles | `RoleManagementController` | `IRoleService` | `roles.*` |
| Permissions | `PermissionManagementController` | `IPermissionService` | `permissions.*` |
| Role Permissions | `RolePermissionManagementController` | `IRolePermissionService`, `IRoleService`, `IPermissionService` | `role_permissions.*` |
| Invoices | `InvoiceManagementController` | `IInvoiceService`, `IInvoiceItemService`, `IAppointmentService`, `IMedicineService` | `invoices.*`, `invoice_items.*` |
| Payments | `PaymentManagementController` | `IPaymentService`, `IInvoiceService`, `IUserService` | `payments.*`, `payments.void` |

### Important notes

- Creating/updating a user requires `Username`, `Email`, `Password`, `RoleId`, `EmployeeId`, `IsActive`.
- Password is hashed automatically by `UserService`.
- Payment delete is **blocked** by the database trigger; use **Void** action in the UI:
  - `POST /api/payments/{id}/void`
  - or service `IPaymentService.VoidAsync`
- Invoice totals are recalculated automatically when invoice items change.
- Invoice status values: `Unpaid`, `PartiallyPaid`, `Paid`
- `paidAt` must be null unless status is `Paid`.

### 3. Testing and screenshots

Import and run Postman collection:

```text
postman/VeterinaryClinic.postman_collection.json
```

It tests **94 requests / 96 assertions** across all modules:

- Login/logout
- Permissions, roles, role-permissions, users
- Employees, veterinarians, owners, pets
- Medicines, appointments, treatments, treatment-medicines
- Invoices, invoice-items, payments
- Overlap conflict = 409
- Payment delete = 409 blocked
- Logout then `/api/auth/me` = 401

Take screenshots for your report:
1. Login page
2. Dashboard
3. Each CRUD list page
4. Create/Edit form with validation error
5. 403 Access Denied page
6. Postman test summary (94 requests, 0 failures)
7. DBeaver tables/data (optional)

Change admin password later if required for production; keep `Admin@12345!` during team testing.

---

# 8. Permissions reference

Each module has permissions:

```text
<module>.view
<module>.create
<module>.update
<module>.delete
```

Modules: `permissions`, `role_permissions`, `roles`, `users`, `employees`, `owners`, `pets`, `appointments`, `veterinarians`, `medicines`, `treatment_medicines`, `treatments`, `invoices`, `invoice_items`, `payments`

Extra permission: `payments.void`

Use on MVC actions:

```csharp
[HasPermission("owners.view")]
```

If a page should be accessible to any logged-in user:

```csharp
[Authorize]
```

Permissions are loaded when the user logs in. If you change role permissions, log out and log in again.

---

# 9. Testing with Postman

1. Make sure app is running.
2. Import `postman/VeterinaryClinic.postman_collection.json`.
3. Run collection from top to bottom with Collection Runner.
4. Login request:

```text
POST http://localhost:5020/api/auth/login
Content-Type: application/json
```

```json
{
  "username": "Administrator",
  "password": "Admin@12345!"
}
```

5. Postman stores the cookie `.AspNetCore.Cookies` automatically.
6. Current user info:

```text
GET http://localhost:5020/api/auth/me
```

7. Logout:

```text
POST http://localhost:5020/api/auth/logout
```

---

# 10. Database with DBeaver (optional)

Connection settings:

```text
Host:     localhost
Port:     5433
Database: veterinary_clinic
Username: postgres
Password: veterinary01012027
```

Then expand:

```text
veterinary_clinic → Schemas → public → Tables
```

You should see 15 application tables + `__EFMigrationsHistory`.

---

# 11. Common problems and fixes

| Problem | Fix |
|---|---|
| `password authentication failed` | Use port **5433**, not 5432. Check user secrets connection string. |
| `ConnectionStrings:DefaultConnection` null | Run `dotnet user-secrets set ...` in section 2 Step 4. |
| `The file ... is being used by another process` during build | Stop the running app (close browser app / `Ctrl+C` / end task) then build. |
| `docker` command not found | Open Docker Desktop and make sure it is running. |
| Postgres container not running | `docker compose up -d postgres redis` |
| API returns 401 | You are not logged in. Call `/api/auth/login` first. |
| API returns 403 | Your role does not have that permission. Admin has all permissions. |
| Page redirects to Login | Login first; page uses `[Authorize]` / `[HasPermission]`. |
| `dotnet ef` not found | `dotnet tool install --global dotnet-ef` |
| View shows raw `@model` or tag helpers don't work | Check `Views/_ViewImports.cshtml` exists and has `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` |
| Page shows "View not found" | Check view file path matches controller/action: `Views/<ControllerWithoutController>/<Action>.cshtml` |
| Form POST returns 400 | Check `@Html.AntiForgeryToken()` in form and `[ValidateAntiForgeryToken]` on action. |
| Cannot delete parent record | Database `RESTRICT` rule: delete children first (e.g. delete pet before owner). Show friendly error with `catch (DbUpdateException)`. |
| Payment delete returns 409 | Expected — payments must be voided, not deleted. |

---

# 12. Git / collaboration rules

1. Work on your own feature branch:
   ```powershell
   git checkout -b feature/your-name
   ```
2. Before coding, pull latest changes:
   ```powershell
   git pull
   ```
3. Do not commit or push:
   - `.env`
   - user secrets
   - `bin/`, `obj/`
4. After finishing:
   ```powershell
   dotnet build
   ```
   Fix all errors before pushing.
5. Test login + your pages in browser.
6. Tell Member 1 if you need any new database field/table — do not change migrations yourself.

---

# 13. Definition of done for each member

## Member 2
- [ ] Shared layout + navigation menu
- [ ] Dashboard shows total pets, owners, appointments
- [ ] Pet Owners page: list/create/edit/delete works
- [ ] Pets page: list/create/edit/delete works
- [ ] Veterinarians page: list/create/edit/delete works
- [ ] Pages styled nicely with tables and forms
- [ ] Permission checks on actions

## Member 3
- [ ] Appointment pages CRUD + dropdowns
- [ ] Treatment pages CRUD
- [ ] Medicine pages CRUD
- [ ] Prescription (Treatment Medicine) pages CRUD
- [ ] Validation and friendly error messages
- [ ] Overlap rule handled

## Member 4
- [ ] Login/logout reviewed and tested
- [ ] Users pages CRUD
- [ ] Roles pages CRUD
- [ ] Permissions pages CRUD
- [ ] Role permissions pages assign/remove permissions
- [ ] Invoices pages CRUD + invoice items
- [ ] Payments pages create/list/void
- [ ] Postman collection passes 94 requests / 0 failures
- [ ] Screenshots captured for report
