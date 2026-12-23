# HospitalApp — Xəstəxana Qeydiyyat Sistemi

C# WinForms və ADO.NET ilə 4-qatlı (N-Tier) arxitekturada hazırlanmış xəstəxana qeydiyyat proqramı.

## Layihə Strukturu
- **HospitalApp.Entities** — Model sinifləri (`User`, `Department`, `Doctor`, `Patient`, `Appointment`, `DashboardStats`)
- **HospitalApp.DataAccess** — ADO.NET Repository sinifləri və `DbHelper`
- **HospitalApp.Business** — Biznes qaydaları və validasiya servisləri (`SqlException` 2627/2601/547 nəzarəti)
- **HospitalApp.UI** — WinForms interfeysi (`LoginForm`, `MainForm`, `PatientsForm`, `DoctorsForm`, `AppointmentsForm`)

## İşə Salma Qaydası
1. SSMS-də `HospitalDB.sql` skriptini icra edin (`HospitalDB` bazası və test məlumatları yaranacaq).
2. Lazım olarsa, `HospitalApp.UI\App.config` faylındakı `Server=(localdb)\MSSQLLocalDB` hissəsini öz SQL Server ünvanınıza uyğunlaşdırın (məsələn, `.\SQLEXPRESS` və ya `.`).
3. Visual Studio-da `HospitalApp.sln` faylını açıb `HospitalApp.UI` layihəsini **Startup Project** kimi işə salın (`F5`).

## Giriş Məlumatları
- **Admin:** `admin` / `1234`
- **Qeydiyyatçı:** `qeydiyyat` / `1234`
