# Vehicle Tracker — Feature Spec (v1)

**Scope:** Personal use. Each user signs in with Google and manages their own cars and bikes.
**Stack:** Angular (standalone components, signals) · ASP.NET Core Web API (.NET 10 LTS) · EF Core · SQL Server
**Currency/locale:** INR, km, Indian documents (RC, PUC, Insurance)

---

## 1. Features

### Phase 1 — MVP
| # | Feature | Details |
|---|---------|---------|
| 1 | Google sign-in | Sign in with Google; each user only sees their own vehicles |
| 2 | Vehicle profile | Car/Bike, make, model, variant, year, reg. no., VIN, engine no., fuel type, colour, purchase date/price, current odometer, photo |
| 3 | Service log | Date, odometer, type (periodic/repair/accident), workshop, work done, parts, cost, invoice upload, next service due (date and/or km) |
| 4 | Fuel log | Date, odometer, quantity (L / kWh / kg for CNG), price, total, full-tank flag, station. Auto mileage (km/l) & cost/km between full tanks |
| 5 | Documents | RC, Insurance, PUC, Permit, Loan, Other — number, provider, issue/expiry date, file upload |
| 6 | Expenses | Tolls, parking, fines, accessories, washing, other — with category totals |
| 7 | Reminders | Auto-created from document expiry & service due; custom reminders; shown 30/15/7 days before (or 500 km before) |
| 8 | Dashboard | Per vehicle: upcoming renewals, last service, avg mileage, spend this month/year. Home: all vehicles at a glance |

### Phase 2
- Email reminders (daily background job)
- Tyre & battery tracking (fitted date/km, warranty)
- Reports & charts: monthly spend, cost of ownership, fuel trend; export to PDF/Excel
- Share a vehicle with a family member (read/edit access)

### Phase 3
- Trip log, loan/EMI tracking, resale value notes, PWA / offline support

---

## 2. Authentication flow (Google)
1. Angular uses **Google Identity Services** to get a Google **ID token**.
2. Angular sends it to `POST /api/auth/google`.
3. API validates it with `Google.Apis.Auth` (`GoogleJsonWebSignature.ValidateAsync`, audience = our Client ID).
4. API creates/updates the `User` row (keyed on Google `sub`) and issues its **own JWT** (15–60 min) + a **refresh token** in an httpOnly cookie.
5. All other endpoints require `[Authorize]`; every query is filtered by the current `UserId`.

Setup needed: a Google Cloud project with an OAuth 2.0 Web Client ID (authorized origin `http://localhost:4200` for dev).

---

## 3. Data model (SQL Server)

**User** — Id, GoogleSubjectId (unique), Email, Name, PictureUrl, CreatedAt, LastLoginAt

**Vehicle** — Id, UserId → User, VehicleType (Car | Bike), Make, Model, Variant, Year, RegistrationNumber, Vin, EngineNumber, FuelType (Petrol | Diesel | CNG | Electric | Hybrid), Color, PurchaseDate, PurchasePrice, CurrentOdometer, PhotoPath, IsArchived, CreatedAt, UpdatedAt

**ServiceRecord** — Id, VehicleId → Vehicle, ServiceDate, Odometer, ServiceType (Periodic | Repair | Accident | Other), Workshop, Description, LabourCost, TotalCost, NextDueDate, NextDueOdometer, Notes

**ServicePart** — Id, ServiceRecordId → ServiceRecord, Name, Quantity, UnitCost

**FuelLog** — Id, VehicleId, FillDate, Odometer, Quantity, Unit (Litre | kWh | Kg), PricePerUnit, TotalCost, IsFullTank, Station, Notes

**VehicleDocument** — Id, VehicleId, DocumentType (RC | Insurance | PUC | Permit | Loan | Other), DocumentNumber, Provider, IssueDate, ExpiryDate, Amount, Notes

**Expense** — Id, VehicleId, ExpenseDate, Category (Toll | Parking | Fine | Accessory | Wash | Other), Amount, Odometer, Description

**Reminder** — Id, VehicleId, Source (Document | Service | Custom), SourceId, Title, DueDate, DueOdometer, RepeatMonths, RepeatKm, IsCompleted, CompletedAt

**Attachment** — Id, VehicleId, EntityType (Vehicle | Service | Document | Expense | Fuel), EntityId, FileName, ContentType, SizeBytes, StoragePath, UploadedAt
(Files stored on local disk / `wwwroot/uploads` in dev; Azure Blob later.)

Rules:
- Logging fuel/service with a higher odometer updates `Vehicle.CurrentOdometer`.
- Saving a document with ExpiryDate or a service with NextDue* auto-creates/updates its Reminder.
- Deleting a vehicle = archive (soft delete).

---

## 4. API endpoints

| Area | Endpoints |
|------|-----------|
| Auth | `POST /api/auth/google` · `POST /api/auth/refresh` · `POST /api/auth/logout` · `GET /api/auth/me` |
| Vehicles | `GET/POST /api/vehicles` · `GET/PUT/DELETE /api/vehicles/{id}` · `POST /api/vehicles/{id}/photo` |
| Services | `GET/POST /api/vehicles/{id}/services` · `GET/PUT/DELETE /api/vehicles/{id}/services/{serviceId}` |
| Fuel | `GET/POST /api/vehicles/{id}/fuel` · `PUT/DELETE /api/vehicles/{id}/fuel/{fuelId}` · `GET /api/vehicles/{id}/fuel/stats` |
| Documents | `GET/POST /api/vehicles/{id}/documents` · `PUT/DELETE /api/vehicles/{id}/documents/{docId}` |
| Expenses | `GET/POST /api/vehicles/{id}/expenses` · `PUT/DELETE /api/vehicles/{id}/expenses/{expenseId}` |
| Reminders | `GET /api/reminders?upcoming=true` · `GET/POST /api/vehicles/{id}/reminders` · `PUT /api/reminders/{id}/complete` |
| Attachments | `POST /api/attachments` (multipart) · `GET /api/attachments/{id}` · `DELETE /api/attachments/{id}` |
| Dashboard | `GET /api/dashboard` · `GET /api/vehicles/{id}/summary` |

---

## 5. Angular screens
- **Login** — "Sign in with Google" button
- **Home / Garage** — vehicle cards + upcoming reminders strip
- **Add/Edit Vehicle**
- **Vehicle detail** — tabs: Overview · Service · Fuel · Documents · Expenses · Reminders
- **Reminders** — all upcoming across vehicles
- **Profile** — signed-in user, logout

---

## 6. Solution structure
```
Vehicle tracker/
├─ docs/
│  └─ feature-spec.md                    (this file)
├─ backend/
│  ├─ VehicleTracker.sln
│  ├─ src/VehicleTracker.Api/            (controllers, auth, startup)
│  ├─ src/VehicleTracker.Domain/         (entities, enums)
│  ├─ src/VehicleTracker.Infrastructure/ (EF Core DbContext, migrations, file storage)
│  └─ tests/VehicleTracker.Tests/
└─ frontend/
   └─ vehicle-tracker-web/               (Angular app)
```
